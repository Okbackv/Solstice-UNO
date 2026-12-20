# 更新检查与发布说明

本目录（`Github开源/`）是 GitHub 仓库 **https://github.com/Okbackv/Solstice-UNO** 的根目录内容（默认分支 `main`）。本文记录当前已接入的更新检查、清单格式和后续发版步骤。

## 1. 仓库与清单

| 项 | 值 |
| --- | --- |
| 仓库 | `Okbackv/Solstice-UNO`（公开） |
| 地址 | https://github.com/Okbackv/Solstice-UNO |
| 默认分支 | `main` |
| 游戏版本 | `1.10.0`（`APP_VERSION`） |
| 房主程序版本 | `1.6.0`（exe 版本；界面支持中文 / EN / 日本語） |
| 许可证 | MIT，覆盖仓库全部内容（含 `BGM/` 源 MP3 与 `previews/` 截图） |
| 常驻问卷 | https://v.wjx.cn/vm/YYHQQ9v.aspx |

[`version.json`](../version.json) 是机器可读清单，包含 `releaseTag`、`game` / `host` 的版本、仓库内文件名 `file`、Release 附件名 `releaseAsset`、字节数与 SHA-256，以及：

- Releases API：`https://api.github.com/repos/Okbackv/Solstice-UNO/releases/latest`
- 清单地址（raw）：`https://raw.githubusercontent.com/Okbackv/Solstice-UNO/main/version.json`（部分网络可能不可达，程序改用 Contents API）
- 清单地址（GitHub Contents API）：`https://api.github.com/repos/Okbackv/Solstice-UNO/contents/version.json?ref=main`
- Release 附件基础地址：`https://github.com/Okbackv/Solstice-UNO/releases/download/`

**附件名注意**：GitHub Release 会把上传文件名里的空格规范为点号，仓库内仍保留带空格的原始名称。`version.json` 中 `file` 是仓库路径，`releaseAsset` 是 Releases 里的实际附件名。

| 组件 | 仓库内文件 `file` | Release 附件 `releaseAsset` | 大小 / SHA-256 |
| --- | --- | --- | --- |
| 游戏 v1.10.0 | `Solstice UNO v1.10.0.html` | `Solstice.UNO.v1.10.0.html` | 6,974,879 字节 / `ddb7094822c69a6261e56f4c88b6f57ef9f5da1b30166a3338bf655abf7f7ab6` |
| 房主 v1.6.0 | `lan-host/SolsticeLanHost v1.6.0.exe` | `SolsticeLanHost.v1.6.0.exe` | 829,440 字节 / `eccf5644626656396c37c3eb4a61cf0c70b94d13122e6b6316cd219beabfaf02` |

## 2. 已实现的更新检查

### 游戏（`Solstice UNO v1.10.0.html`）

- 入口：「更新公告」弹窗底部的「检查更新」栏（三语：检查更新 / Check for updates / アップデートを確認）。
- 用户点击后：`fetch("https://api.github.com/repos/Okbackv/Solstice-UNO/releases/latest", { headers: { Accept: "application/vnd.github+json" }, cache: "no-store" })`，12 秒超时。
- 读取 `tag_name`，去掉前缀 `v` 后与 `APP_VERSION` 按数字段逐段比较：
  - 远程较新 → 状态「发现新版本 v…」并显示「前往下载」按钮，`target="_blank"` 打开 GitHub Release 页面（只接受 `https://github.com/Okbackv/Solstice-UNO/releases…`）。
  - 远程相同或较旧 → 「已是最新版本（v…）」。
  - 离线 / 超时 / 非 2xx / 返回格式异常 → 「暂时无法检查更新，请稍后再试。」，内置公告照常可看。
- 只有点击时联网；不自动检查、不自动下载、不自动安装或执行任何文件；不加载外部脚本、样式、字体或图片。唯一常驻外链仍是公告底部的问卷 `<a href>`。

### 房主程序（`SolsticeLanHost v1.6.0.exe`）

- 入口：「更新公告」窗口右上角的「检查更新」链接。
- 用户点击后：`HttpClient`（15 秒超时，UA `SolsticeLanHost/1.6.0`，`Accept: application/vnd.github+json`）请求 `https://api.github.com/repos/Okbackv/Solstice-UNO/contents/version.json?ref=main`；解码返回的 base64 `content`，解析 `host.version` 并与当前程序版本（常量 `CurrentHostVersion = "1.6.0"`）按数字段比较。
- 远程较新 → 弹窗告知 `Solstice LAN Host vX.Y.Z`，询问是否打开该 `releaseTag` 的 GitHub Releases 页面（默认浏览器）；选择「否」不会做任何事。
- 同一或较旧 → 中文「当前已是最新版本（Solstice LAN Host v1.6.0）。」/ 英文 / 日文对应提示；失败 → 本地化的「暂时无法检查更新，请稍后再试」及简短错误原因。
- 不自动下载、不覆盖 exe、不执行下载的文件；公告正文与问卷入口仍内置，离线可读。
- **镜像 / 测试覆盖**：可设环境变量 `SOLSTICE_UPDATE_MANIFEST_URL` 为自定义 HTTP(S) 地址；该地址可返回 GitHub Contents API 的 `{content: base64}` 结构，或直接返回 manifest JSON。设置后只影响房主程序的检查更新请求。未设置时默认请求上面的 GitHub API。
- **界面语言存储**：默认 `%APPDATA%\SolsticeLanHost\ui-language.txt`（`zh` / `en` / `ja`）；缺少该文件时按系统 UI 语言选择（中文系统中文，日文系统日文，其余英文）。可用环境变量 `SOLSTICE_UI_LANG_FILE` 指向另一个可写文件（测试或便携使用）。运行时切换语言会重建控件并保留服务状态、地址与当前日志。
- 构建机测试提示：本机 .NET Framework 的 OS TLS 调用 GitHub 出现 `SEC_E_NO_CREDENTIALS`，因此房主程序的功能测试使用本地 HTTP 清单验证了「已是最新」「发现新版本」「请求失败」三条路径；正常 Windows 环境未设置覆盖变量时走默认 GitHub API。

## 3. 后续发版步骤

1. 修改游戏：`APP_VERSION`、`<meta name="version">`、`NEWS_ITEMS` 顶部新增本版公告、`README.md` / `CHANGELOG.md`；同步改 `version.json` 的 `releaseTag` / `game` 字段（`version`、`file`、`releaseAsset`、`size`、`sha256`）。
2. 修改房主程序（如需要）：`build.ps1` 的 `$version`（同时确认它编译 `src/HostLoc.cs`）；`Program.cs` 的 Assembly 版本 / 页眉页脚 / `NewsForm` 副标题 / `HostNewsText()` / `CurrentHostVersion` / `GameHtmlExampleFileName`；`HostLoc.cs` 新增或调整界面 / 日志文案的三语字典；`LanServer.cs` 的 `/api/config` 与 `/api/health` 的 `version` 及默认 `_htmlName`；`lan-host/README.md`；同步改 `version.json` 的 `host`。
3. 重新编译 exe，重命名游戏 HTML（版本号比较按数字段）；把最终文件与相关预览放入仓库；提交并推送到 `main`。
4. 打新 tag（如 `v1.10.1`）并创建 Release，上传两个附件。上传时可以用 `Solstice.UNO.v1.10.1.html` / `SolsticeLanHost.v1.6.1.exe` 这类用点号代替空格的名字；上传后核对 API 返回的实际 `name`、`size`、`state: uploaded`，再写入 `version.json` 的 `releaseAsset`。
5. Release 正文取 `CHANGELOG.md` 对应一节；发布后可从 API 下载附件并核对 SHA-256。

> 注意：游戏的「检查更新」读取 Release 的 `tag_name`（版本标签应与 `APP_VERSION` 一致，如 `v1.10.0`）；房主程序读取 `version.json` 的 `host.version`（不应与游戏版本混用）。若只更新游戏而房主程序版本没变，可把新的游戏 HTML 作为 Release 附件上传，房主程序仍会正确判断自己已是最新。

## 4. 开发验证记录

- 游戏（Edge，预览副本）：真实请求 `api.github.com` 的 Releases latest 返回 `v1.9.0`；测试副本 `APP_VERSION=1.8.0` 显示「发现新版本 v1.9.0」与「前往下载」；当前版 `1.9.1` 显示「已是最新版本（v1.9.0）」；用拒绝的 `fetch` 模拟离线，显示「暂时无法检查更新，请稍后再试。」且公告正常可见。
- 房主程序 v1.5.1：通过本地 HTTP 清单（`SOLSTICE_UPDATE_MANIFEST_URL`）验证 `host.version=1.5.1` → 「当前已是最新版本（Solstice LAN Host v1.5.1）。」；`host.version=1.5.2` / `releaseTag=v1.9.2` → 「发现新版本 Solstice LAN Host v1.5.2！」询问打开 Releases；本机默认 HTTPS 受 OS TLS 限制时的失败处理路径亦经实际点击验证。界面截图见 [`previews/lan-host-news.png`](../previews/lan-host-news.png)。
- v1.10.0 游戏：在 Edge 中重新验证热座流程（16 / 16）、标准映射虚拟手柄（20 / 20）与键盘 / 手柄按键提示切换（12 / 12）；三语 i18n 各 464 键；`node --check` 通过。公告窗口版本为 v1.10.0。最终 HTML（6,974,879 字节，SHA-256 `ddb70948…f7f7ab6`）经 v1.6.0 headless 加载：`/` 返回字节与源文件一致，`version=1.6.0`、`htmlName=Solstice UNO v1.10.0.html`、`htmlBytes=6974879`。
- v1.6.0 房主：实际启动并验证中文 / English / 日本語主窗口、公告窗口与语言切换；用 `SOLSTICE_UI_LANG_FILE=.work-v17\ui-language.txt` 以初始 `ja` 启动，确认运行日志与界面均为日文。更新检查逻辑与网络协议沿用 v1.5.1；默认 GitHub HTTPS 在当前构建机仍受 OS TLS 限制，使用 `SOLSTICE_UPDATE_MANIFEST_URL` 本地清单测试。语言偏好默认路径写入因当前沙箱拒绝写 `%APPDATA%`，未在该路径上实写验证。

## 5. 许可证

仓库根目录的 `LICENSE` 为 MIT 文本，版权人为 **回梦小依 (BackDream)**，年份 2026。作者已确认：MIT 许可覆盖本仓库内的全部内容，**包括 `BGM/` 中的源 MP3、`previews/` 中的截图与嵌入生成的游戏 HTML**。
