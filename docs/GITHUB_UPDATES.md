# 发布与 GitHub 更新检查约定

本目录（`Github开源/`）是 GitHub 仓库 **https://github.com/Okbackv/Solstice-UNO** 的根目录内容（默认分支 `main`）。本文记录首次发布、后续版本发布，以及之后游戏 / 房主程序接入 GitHub 更新检查时的约定。

> 当前构建（v1.9.0 / v1.5.0）的「更新公告」是内置在 HTML / exe 里的静态说明，**尚未内置自动检查更新**。下面是为下一阶段接入更新检查准备的文件和约定。

## 0. 已确定的仓库信息

| 项 | 值 |
| --- | --- |
| 仓库 | `Okbackv/Solstice-UNO` |
| 地址 | https://github.com/Okbackv/Solstice-UNO |
| 默认分支 | `main` |
| 仓库状态 | 公开仓库，默认分支 `main`；首个 Release `v1.9.0` 已发布，main 已推送 |
| 作者 | 回梦小依 (BackDream) / GitHub 用户名 `Okbackv` |
| 许可证 | MIT，覆盖仓库全部内容（含 `BGM/` 源 MP3 与 `previews/` 截图） |
| 当前发布标签 | `v1.9.0` |
| 常驻问卷 | https://v.wjx.cn/vm/YYHQQ9v.aspx |

`version.json` 已写入仓库地址与下面这些接口：

- Releases API：`https://api.github.com/repos/Okbackv/Solstice-UNO/releases/latest`
- 当前清单（raw）：`https://raw.githubusercontent.com/Okbackv/Solstice-UNO/main/version.json`（本机网络对 `raw.githubusercontent.com` 可能不可达，可改用 GitHub Contents API 读取）
- Release 附件基础地址：`https://github.com/Okbackv/Solstice-UNO/releases/download/`
- **附件名注意**：GitHub Release 会把上传文件名中的空格规范成点号；仓库里仍保留带空格的原始文件名。`version.json` 用 `file` 表示仓库路径，用 `releaseAsset` 表示 Release 附件实际名称。

| 组件 | 仓库内文件 `file` | Release 附件 `releaseAsset` | 大小 / SHA-256 |
| --- | --- | --- | --- |
| 游戏 v1.9.0 | `Solstice UNO v1.9.0.html` | `Solstice.UNO.v1.9.0.html` | 6,919,423 字节 / `13135d5e…27a1a7` |
| 房主 v1.5.0 | `lan-host/SolsticeLanHost v1.5.0.exe` | `SolsticeLanHost.v1.5.0.exe` | 799,744 字节 / `23c9aa28…1df995` |

v1.9.0 附件实际地址：

- 游戏：`https://github.com/Okbackv/Solstice-UNO/releases/download/v1.9.0/Solstice.UNO.v1.9.0.html`
- 房主：`https://github.com/Okbackv/Solstice-UNO/releases/download/v1.9.0/SolsticeLanHost.v1.5.0.exe`

## 1. 首次提交与发布

1. 仓库根目录内容已推送到 `main`，标签 `v1.9.0` 与 Release `v1.9.0` 已创建，两个附件已上传（状态 `uploaded`）。
2. 下次发版时，在 GitHub 新建 Release（标签如 `v1.10.0`），上传 `Solstice.UNO.v1.10.0.html` / `SolsticeLanHost.v1.6.0.exe` 这类用点号代替空格的名字（或上传带空格名称后读取 GitHub 返回的实际 `name`，在 `version.json` 的 `releaseAsset` 中记录）；Release 附件名不必与仓库文件名相同。
3. Release 正文可直接取 `CHANGELOG.md` 中对应版本一节。
4. 仓库里的 `version.json` 必须与 Release 附件和文件实际内容保持一致；当前值：
   - 游戏仓库文件 `Solstice UNO v1.9.0.html` / Release `Solstice.UNO.v1.9.0.html`：6,919,423 字节，SHA-256 `13135d5e8d3edea9146a2477b5db1dea0cca668446029f8d8434829eca27a1a7`
   - 房主仓库文件 `lan-host/SolsticeLanHost v1.5.0.exe` / Release `SolsticeLanHost.v1.5.0.exe`：799,744 字节，SHA-256 `23c9aa28a5a1a38a89f98b979542e083f6cdea47ce20e15a2380508cab1df995`

## 2. 后续发版步骤

1. 修改游戏：`APP_VERSION`、`<meta name="version">`、`NEWS_ITEMS` 顶部新增本版公告、`CHANGELOG.md`；同步改 `version.json` 的 `releaseTag` / `game.version` / 文件名 / 大小 / SHA-256。
2. 修改房主程序（如需要）：`build.ps1` 的 `$version`、`Program.cs` 的 Assembly 版本 / 页眉页脚 / `NewsForm` 公告正文、`LanServer.cs` 的 `/api/config` 与 `/api/health` 的 `version`、`lan-host/README.md`，同步改 `version.json` 的 `host` 字段。
3. 重新编译 exe，重命名 HTML（例如 `Solstice UNO v1.10.0.html`，版本号比较按数字段而非字符串）；把最终文件与预览放入仓库；提交并打新 tag（如 `v1.10.0`），在 Release 上传同名的两个附件。
4. 房主程序的文件名兼容规则会忽略 `v<版本>` 后缀，因此导入新 HTML 不需要修改 exe；游戏端的版本一致性检查仍要求房主与客人使用同一份 HTML。

## 3. 更新检查器的两种读取方式（待接入）

### 方案 A：GitHub Releases API（推荐，无需额外分支文件）

```http
GET https://api.github.com/repos/Okbackv/Solstice-UNO/releases/latest
Accept: application/vnd.github+json
```

- 用 `tag_name`（去掉前缀 `v`）与本地版本比较（语义化版本逐段比较）。
- Release 的 `assets[]` 中按 `version.json` 的 `releaseAsset`（或 `browser_download_url`）找到对应附件，使用 `browser_download_url`；建议同时比对 `version.json` 给出的 SHA-256。
- 未认证请求每小时每 IP 约 60 次上限，客户端应在用户主动点击或低频（如每天一次）时检查，不要把失败当成游戏错误。
- 只提示用户并打开 Releases 页面或经用户确认后下载到临时位置；不要静默覆盖正在运行的游戏 / exe，也不要自动执行下载的文件。

### 方案 B：直接读取仓库中的 `version.json`

```text
https://raw.githubusercontent.com/Okbackv/Solstice-UNO/main/version.json
```

- 适合省去 API 限流的只读检查；拿到 `releaseTag` / `game.version` 后，用 `releaseAsset` 拼出 Release 附件地址：
  `https://github.com/Okbackv/Solstice-UNO/releases/download/v<version>/<releaseAsset>`
- 也可以启用 GitHub Pages，把 `version.json` 作为更新清单地址。
- 更新速度以 `main` 分支的提交时间为准；务必先更新 `version.json` 再发布 Release，或把两者放在同一批发布操作里。

## 4. 游戏与 exe 未来接入位置

- HTML：`const APP_VERSION = "1.9.0"` 与 `NEWS_ITEMS` 在同一份单文件中；可在「更新公告」弹窗里增加「检查更新」按钮（不改变离线可用性）。更新检查应当是可选的网络请求，失败时回退到内置公告。
- 房主 exe：`Program.cs` 的 `NewsForm` / `HostNewsText()` 或主窗口菜单可加入「检查更新」；可用 `Process.Start(new ProcessStartInfo(url) { UseShellExecute = true })` 打开浏览器，不推荐后台无提示下载 exe。
- 两份发布的版本号不同步：游戏是 `APP_VERSION`（当前 1.9.0），房主程序是 exe 版本（当前 1.5.0）；`version.json` 分别记录。
- 仓库地址与默认分支已确定：`Okbackv/Solstice-UNO`、`main`；接入更新检查时无需再猜地址。

## 5. 许可证

仓库根目录的 `LICENSE` 为 MIT 文本，版权人为 **回梦小依 (BackDream)**，年份 2026。作者已确认：MIT 许可覆盖本仓库内的全部内容，**包括 `BGM/` 中的源 MP3、`previews/` 中的截图与嵌入生成的游戏 HTML**。
