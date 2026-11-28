# nuget.org 受信任发布：策略怎么填

> 适用于 <https://www.nuget.org/account/trusted-publishing> 的「添加新策略」页面。
> 文档：<https://learn.microsoft.com/zh-cn/nuget/nuget-org/trusted-publishing>

## 1. 三个身份字段

| 字段 | 本项目填什么 | 说明 |
| --- | --- | --- |
| 存储库所有者（Repository Owner） | `nullpoint333` | GitHub 用户名或组织名，大小写不敏感 |
| 存储库（Repository） | `nptuikit` | 只填仓库名，不要 `https://github.com/`，不要 `.git` |
| 工作流文件（Workflow File） | `publish-nuget.yml` | **只填文件名**，不要 `.github/workflows/` 前缀 |
| 环境（Environment，可选） | 留空 | 工作流里没有 `environment:` 就必须留空，否则永远匹配不上 |

## 2. 「Glob Patterns and Packages」怎么填

这个框决定**这条策略允许发布哪些包 ID**。要求：

- **一行一个**模式，不要逗号 / 分号 / 空格分隔
- 不要加引号，不要写版本号（`Npt.UiKit@0.1.0` 是错的）
- 至少填一行，否则报错：
  > At least one valid glob pattern or package must be specified.

### 本项目推荐填

```
Npt.*
```

一条就够了：`Npt.UiKit` 以及以后可能加的 `Npt.UiKit.Controls`、`Npt.Core` 等都会被这条策略覆盖。

### 语法

| 通配符 | 含义 |
| --- | --- |
| `*` | 任意长度的任意字符（包括点号） |
| `?` | 恰好一个字符 |

匹配对象是**包 ID**（不含版本），大小写不敏感。

### 常见写法对照

| 想达到的效果 | 写法 |
| --- | --- |
| 只允许 `Npt.UiKit` 这一个包 | `Npt.UiKit` |
| 允许所有以 `Npt.` 开头的包（推荐） | `Npt.*` |
| 允许 `Npt.UiKit` 和 `Npt.Chart` 两个包 | `Npt.UiKit`<br>`Npt.Chart`（两行） |
| 允许一切（不安全，别用） | `*` |
| ❌ 会报错 | `Npt.UiKit, Npt.Chart`（逗号） |
| ❌ 会报错 | `"Npt.*"`（带引号） |
| ❌ 会报错 | `Npt.UiKit 0.1.0`（带版本） |
| ❌ 会报错 | 空着不填 |

## 3. 范围（Scope）勾选项

同一页下面的复选：

- ✅ **Push new packages** —— 发布一个全新的包（第一次发 `Npt.UiKit` 必须有）
- ✅ **Push new package versions** —— 给已有的包发新版本（往后每个版本都要）

两个都勾上最省事。

## 4. 策略建好之后

1. GitHub 仓库 → Settings → Secrets and variables → Actions → **New repository secret**
   - Name：`NUGET_USER`
   - Secret：你在 nuget.org 的**用户名**（Profile name，不是邮箱）
2. 打标签发版：

   ```bash
   git tag v0.1.0
   git push github v0.1.0
   ```

   也可以在 Actions 页面手动 Run workflow 并填版本号。

## 5. 为什么本地 Gitea 发不了

受信任发布靠 CI 平台签发的 OIDC 令牌来证明「这次发布确实来自这个仓库的这个工作流」。
nuget.org 目前只支持 **GitHub Actions** 和 **GitLab CI**；Gitea Actions 不在支持列表里，
没有对应的 OIDC 签发方，所以打开发包这一步必须在 GitHub 上做。

内网 / 离线场景仍然可以用本地包源（`pack.ps1` 投递到 `..\nuget-local`）或 Gitea 的 NuGet 源（`pack.ps1 -Push`）。
