using System.Windows.Input;

namespace Npt.UiKit;

/// <summary>最小的 ICommand 实现，供控件内部使用（不引入 MVVM 框架依赖）。</summary>
internal sealed class DelegateCommand(Action execute) : ICommand
{
    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter) => execute();
}
