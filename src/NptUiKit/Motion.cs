using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Styling;

namespace Npt.UiKit;

/// <summary>
/// 动效约定 + 一次性进入动画。
///
/// 样式里的过渡（Transitions）负责"状态之间"的变化——悬停、按下、选中、展开；
/// 这里负责"内容出现"这类一次性动画，比如切换页面、插入一行。
///
///   await Motion.SlideFadeInAsync(content);              // 8px 上浮 + 淡入
///   await Motion.FadeInAsync(content, Motion.Fast);      // 只淡入
///
/// 时长取自 WinUI 3 的动画建议：快 120ms（状态变化）/ 常规 180ms（内容进入）/ 慢 240ms（整页切换）。
/// 曲线统一 CubicEaseOut：起步快、收尾稳，桌面端最不容易察觉"卡"。
///
/// 并发：同一个控件被连续触发时，只有最后一次负责收尾（恢复透明度/变换），
/// 否则第二次的"原值"会取到第一次动画中途的值，内容会停在半透明。
/// 动画只是修饰：任何异常都会被吞掉并恢复原状。
/// </summary>
public static class Motion
{
    /// <summary>状态变化：悬停、按下、选中。</summary>
    public static TimeSpan Fast { get; } = TimeSpan.FromMilliseconds(120);

    /// <summary>内容进入：单页、单条、单个提示。</summary>
    public static TimeSpan Normal { get; } = TimeSpan.FromMilliseconds(180);

    /// <summary>整块切换：换页、换视图。</summary>
    public static TimeSpan Slow { get; } = TimeSpan.FromMilliseconds(240);

    private static readonly ConditionalWeakTable<Visual, RunState> Runs = new();

    /// <summary>淡入。</summary>
    public static async Task FadeInAsync(Visual visual, TimeSpan? duration = null)
    {
        var (state, generation) = Begin(visual);

        try
        {
            visual.Opacity = 0;
            await CreateAnimation(Visual.OpacityProperty, 0d, state.Opacity, duration).RunAsync(visual);
        }
        catch (Exception)
        {
            // 动画不是功能，失败就当没做
        }
        finally
        {
            End(visual, state, generation);
        }
    }

    /// <summary>淡出（停在透明，由调用方决定随后隐藏还是移除）。</summary>
    public static async Task FadeOutAsync(Visual visual, TimeSpan? duration = null)
    {
        var (state, generation) = Begin(visual);

        try
        {
            await CreateAnimation(Visual.OpacityProperty, visual.Opacity, 0d, duration).RunAsync(visual);
        }
        catch (Exception)
        {
        }
        finally
        {
            End(visual, state, generation);
        }
    }

    /// <summary>
    /// 上浮 + 淡入（内容进入的默认动效）。
    /// 用 RenderTransform 的 TransformOperations 过渡实现：只改属性值，
    /// 由 Avalonia 的过渡系统插值，不触碰布局。
    /// </summary>
    public static async Task SlideFadeInAsync(Visual visual, double offsetY = 8, TimeSpan? duration = null)
    {
        var length = duration ?? Normal;
        var (state, generation) = Begin(visual);

        try
        {
            // 起始状态：下移 offsetY、完全透明（此时还没挂过渡，所以是瞬移）
            visual.RenderTransform = TransformOperations.Parse($"translateY({offsetY}px)");
            visual.Opacity = 0;

            visual.Transitions = new Transitions
            {
                new TransformOperationsTransition
                {
                    Property = Visual.RenderTransformProperty,
                    Duration = length,
                    Easing = new CubicEaseOut()
                },
                new DoubleTransition
                {
                    Property = Visual.OpacityProperty,
                    Duration = length,
                    Easing = new CubicEaseOut()
                }
            };

            // 目标状态：过渡系统从这里开始插值
            visual.RenderTransform = TransformOperations.Parse("translateY(0px)");
            visual.Opacity = state.Opacity;

            await Task.Delay(length + TimeSpan.FromMilliseconds(24));
        }
        catch (Exception)
        {
            // 动效失败不影响显示
        }
        finally
        {
            End(visual, state, generation);
        }
    }

    /// <summary>记下第一次触发时的原状，并领取本次的序号。</summary>
    private static (RunState State, int Generation) Begin(Visual visual)
    {
        var state = Runs.GetOrCreateValue(visual);
        var generation = ++state.Generation;

        if (generation == 1)
        {
            state.Opacity = visual.Opacity;
            state.Transform = visual.RenderTransform;
            state.Transitions = visual.Transitions;
        }

        return (state, generation);
    }

    /// <summary>只有最后触发的那一次负责恢复，避免连续触发把原值记成半透明状态。</summary>
    private static void End(Visual visual, RunState state, int generation)
    {
        if (generation != state.Generation)
            return;

        state.Generation = 0;
        visual.Transitions = state.Transitions;
        visual.RenderTransform = state.Transform;
        visual.Opacity = state.Opacity;
    }

    private static Animation CreateAnimation(AvaloniaProperty property, double from, double to, TimeSpan? duration)
        => new()
        {
            Duration = duration ?? Normal,
            Easing = new CubicEaseOut(),
            FillMode = FillMode.None,
            Children =
            {
                new KeyFrame { Cue = new Cue(0d), Setters = { new Setter(property, from) } },
                new KeyFrame { Cue = new Cue(1d), Setters = { new Setter(property, to) } }
            }
        };

    private sealed class RunState
    {
        public int Generation;
        public double Opacity = 1;
        public ITransform? Transform;
        public Transitions? Transitions;
    }
}
