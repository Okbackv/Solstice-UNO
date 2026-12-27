# 更新检查与发布说明

本目录（`Github开源/`）是 GitHub 仓库 **https://github.com/Okbackv/Solstice-UNO** 的根目录内容（默认分支 `main`）。本文记录当前已接入的更新检查、清单格式和后续发版步骤。

## 1. 仓库与清单

| 项 | 值 |
| --- | --- |
| 仓库 | `Okbackv/Solstice-UNO`（公开） |
| 地址 | https://github.com/Okbackv/Solstice-UNO |
| 默认分支 | `main` |
| 游戏版本 | `1.12.1`（`APP_VERSION`；联机接入与直接下载小更新） |
| 房主程序版本 | `1.6.2`（exe 版本；联机接入自适应转发地址；界面支持中文 / EN / 日本語） |
| 许可证 | MIT，覆盖仓库全部内容（含 `BGM/` 源 MP3 与 `previews/` 截图） |
| 常驻问卷 | https://v.wjx.cn/vm/YYHQQ9v.aspx |

[`version.json`](../version.json) 是机器可读清单，包含 `releaseTag`、`game` / `host` 的版本、仓库内文件名 `file`、Release 附件名 `releaseAsset`、字节数与 SHA-256，以及：

- Releases API：`https://api.github.com/repos/Okbackv/Solstice-UNO/releases/latest`
- 清单地址（raw）：`https://raw.githubusercontent.com/Okbackv/Solstice-UNO/main/version.json`（部分网络可能不可达，作为回退源之一）
- 清单地址（jsDelivr CDN 回退）：`https://cdn.jsdelivr.net/gh/Okbackv/Solstice-UNO@main/version.json`（`Access-Control-Allow-Origin: *`，游戏与房主在 API 受限时优先使用）
- 清单地址（GitHub Contents API）：`https://api.github.com/repos/Okbackv/Solstice-UNO/contents/version.json?ref=main`
- Release 附件基础地址：`https://github.com/Okbackv/Solstice-UNO/releases/download/`

**附件名注意**：GitHub Release 会把上传文件名里的空格规范为点号，仓库内仍保留带空格的原始名称。`version.json` 中 `file` 是仓库路径，`releaseAsset` 是 Releases 里的实际附件名。

| 组件 | 仓库内文件 `file` | Release 附件 `releaseAsset` | 大小 / SHA-256 |
| --- | --- | --- | --- |
| 游戏 v1.12.1 | `Solstice UNO v1.12.1.html` | `Solstice.UNO.v1.12.1.html` | 7,073,601 字节 / `7517381e3ef8ebbe9cd8117196c4f6b4657c1c2c4bce1bf28240d497e0106bf2` |
| 房主 v1.6.2 | `lan-host/SolsticeLanHost v1.6.2.exe` | `SolsticeLanHost.v1.6.2.exe` | 838,656 字节 / `e590e26847500150a029a269df45f712add2869fd37c82c89eaf5b4fccb46678` |

## 2. 已实现的更新检查

### 游戏（`Solstice UNO v1.12.1.html`）

- **v1.12.0 自动检查（v1.12.1 沿用）**：每次打开游戏约 650ms 后在后台调用一次 `checkSolsticeUpdates({automatic:true})`，每个页面会话仅一次；仍先请求下面的 Releases API，失败再走镜像。发现比 `APP_VERSION` 新的版本时自动打开「更新公告」弹窗（顶部显示发现新版本与「立即更新」），关闭后不重复弹、不重复请求；在游戏中或已有弹窗时排队到空闲后弹。已是最新 / 离线 / 全部失败时静默。公告底部的「检查更新」按钮仍可手动再次检查（三语：检查更新 / Check for updates / アップデートを確認）。
- **v1.12.1 直达附件下载**：Releases API 成功时优先读取 `assets` 中游戏 HTML 资产的 `browser_download_url`（要求 `https://github.com/Okbackv/Solstice-UNO/releases/download/…/….html`）；无有效资产时按标签与标准名拼出 `…/releases/download/vX.Y.Z/Solstice.UNO.vX.Y.Z.html`。回退清单有 `game.releaseAsset` 时使用该标准附件名，否则用同样规则。`newsUpdateState.downloadUrl` 只接受官方 `/releases/download/` 链接，「立即更新」直接打开该下载请求，不再打开 Release 标签页；仍需玩家点击，不自动下载或执行。
- 自动触发（v1.12.0 每次打开一次）或用户手动点击后：先 `fetch("https://api.github.com/repos/Okbackv/Solstice-UNO/releases/latest", { headers: { Accept: "application/vnd.github+json" }, cache: "no-store" })`，12 秒超时。
- **v1.10.1 回退（v1.12.1 沿用并延伸）**：API 返回 HTTP 403（匿名额度耗尽，60 次/小时/IP）、超时、非 2xx 或格式异常时，依次读取 jsDelivr CDN 与 raw.githubusercontent.com 上的官方 `version.json`（每个最多 9 秒，带时间戳），取其中的 `releaseTag`（缺省用 `game.version`）参与同样的版本比较，并用 `game.releaseAsset` 构造直接下载链接。三条路径都失败才显示友好错误。
- 读取 `tag_name`，去掉前缀 `v` 后与 `APP_VERSION` 按数字段逐段比较：
  - 远程较新 → 状态「发现新版本 v…」并显示「立即更新」按钮，`target="_blank"` 打开官方 `/releases/download/` 附件直链，由浏览器直接发起下载（不再打开 `/releases/tag/` 页面）。
  - 远程相同或较旧 → 「已是最新版本（v…）」。
  - 离线 / 超时 / 非 2xx / 返回格式异常 → 「暂时无法检查更新，请稍后再试。」，内置公告照常可看。
- 游戏每次打开自动联网检查一次（之后仅在玩家手动点击「检查更新」时联网）；「立即更新」打开附件链接也需要玩家点击，不自动点击、不自动安装或执行任何文件；不加载外部脚本、样式、字体或图片。唯一常驻超链接仍是公告底部的问卷 `<a href>`。房主只在点击检查更新时联网。

### 房主程序（`SolsticeLanHost v1.6.2.exe`）

- 入口：「更新公告」窗口右上角的「检查更新」链接。
- 用户点击后：`HttpClient`（每个源 12 秒超时，UA `SolsticeLanHost/1.6.2`，`Accept: application/vnd.github+json` 与 `application/json`）请求 `https://api.github.com/repos/Okbackv/Solstice-UNO/contents/version.json?ref=main`；解码返回的 base64 `content`，解析 `host.version` 并与当前程序版本（常量 `CurrentHostVersion = "1.6.2"`）按数字段比较。
- **v1.6.1 回退**：未设置覆盖时，首个源失败（HTTP 403 匿名限额、TLS / 网络错误、超时、格式错误）后依次尝试 `https://cdn.jsdelivr.net/gh/Okbackv/Solstice-UNO@main/version.json?t=<ticks>` 与 `https://raw.githubusercontent.com/Okbackv/Solstice-UNO/main/version.json?t=<ticks>`，两者均为直接 manifest JSON；全部失败才弹出本地化错误。
- **v1.6.2 直链下载**：远程较新时读取 `host.releaseAsset` 与 `releaseTag`，拼出 `https://github.com/Okbackv/Solstice-UNO/releases/download/<tag>/<releaseAsset>`（缺省 / 非法值回退为 `v<latestHost>` 与 `SolsticeLanHost.v<latestHost>.exe`），弹窗询问是否立即打开下载链接，选择「是」用默认浏览器直接发起附件下载；选择「否」不会做任何事。
- 同一或较旧 → 中文「当前已是最新版本（Solstice LAN Host v1.6.2）。」/ 英文 / 日文对应提示；失败 → 本地化的「暂时无法检查更新，请稍后再试」及简短错误原因。
- 不自动下载、不覆盖 exe、不执行下载的文件；「立即更新」仅打开对应附件链接。公告正文改为仅当前版本（三语内置，离线可读），问卷入口仍内置。
- **v1.6.2 联机接入**：`LanServer` 解析 `Host` / `X-Forwarded-Host`、`X-Forwarded-Proto` / `X-Forwarded-Ssl` / `Forwarded`；识别到公网域名时更新运行期 `PublicUrl`，`/api/config` 与 `/api/health` 新增 `publicUrl` / `requestUrl` / `wsUrl` / `shareUrl` 等字段，主分享地址、复制按钮与地址清单自动切换；支持 `--public-url` 与 `SOLSTICE_PUBLIC_URL` 指定根地址。原有 `/`、`/api/config`、`/api/health`、`/ws` 路由与消息协议保持兼容。
- **镜像 / 测试覆盖**：`SOLSTICE_UPDATE_MANIFEST_URL` 可设为自定义首选 HTTP(S) 地址（可返回 GitHub Contents API 的 `{content: base64}` 结构，或直接返回 manifest JSON）；设置后默认不再请求 GitHub API 或内置回退源，保持测试 / 私有镜像的确定性。新增可选 `SOLSTICE_UPDATE_MANIFEST_FALLBACKS`：用 `;` 或空白分隔的 HTTP(S) 地址列表，作为首选源之后的回退序列；未设置时只有在未覆盖首选清单的情况下才使用内置 jsDelivr → raw 两个回退。两者只影响房主程序的检查更新请求。
- **界面语言存储**：默认 `%APPDATA%\SolsticeLanHost\ui-language.txt`（`zh` / `en` / `ja`）；缺少该文件时按系统 UI 语言选择（中文系统中文，日文系统日文，其余英文）。可用环境变量 `SOLSTICE_UI_LANG_FILE` 指向另一个可写文件（测试或便携使用）。运行时切换语言会重建控件并保留服务状态、地址与当前日志。
- 构建机测试提示：本机 .NET Framework 的 OS TLS 调用 GitHub 出现 `SEC_E_NO_CREDENTIALS`，且对 jsDelivr 的 HTTPS 也失败；因此房主程序的更新回退使用本地 HTTP 首选 403 + 本地 HTTP 回退清单验证（见验证记录）。正常 Windows 环境未设置覆盖变量时走默认 GitHub API → jsDelivr → raw。

## 3. 后续发版步骤

1. 修改游戏：`APP_VERSION`、`<meta name="version">`、`NEWS_ITEMS` 顶部新增本版公告、`README.md` / `CHANGELOG.md`；同步改 `version.json` 的 `releaseTag` / `game` 字段（`version`、`file`、`releaseAsset`、`size`、`sha256`）。
2. 修改房主程序（如需要）：`build.ps1` 的 `$version`（同时确认它编译 `src/HostLoc.cs`）；`Program.cs` 的 Assembly 版本 / 页眉页脚 / `NewsForm` 副标题 / `HostNewsText()` / `CurrentHostVersion` / `GameHtmlExampleFileName`；`HostLoc.cs` 新增或调整界面 / 日志文案的三语字典；`LanServer.cs` 的 `/api/config` 与 `/api/health` 的 `version` 及默认 `_htmlName`；`lan-host/README.md`；同步改 `version.json` 的 `host`。
3. 重新编译 exe，重命名游戏 HTML（版本号比较按数字段）；把最终文件与相关预览放入仓库；提交并推送到 `main`。
4. 打新 tag（如 `v1.10.2`）并创建 Release，上传两个附件。上传时可以用 `Solstice.UNO.v1.10.2.html` / `SolsticeLanHost.v1.6.2.exe` 这类用点号代替空格的名字；上传后核对 API 返回的实际 `name`、`size`、`state: uploaded`，再写入 `version.json` 的 `releaseAsset`。建议随后请求 `https://purge.jsdelivr.net/gh/Okbackv/Solstice-UNO@main/version.json` 刷新 CDN 分支缓存，避免回退源在刚发布后短暂读到上一条 `version.json`（本次发布后已调用并确认返回 v1.10.1）。
5. Release 正文取 `CHANGELOG.md` 对应一节；发布后可从 API 下载附件并核对 SHA-256。

> 注意：游戏的「检查更新」读取 Release 的 `tag_name`（版本标签应与 `APP_VERSION` 一致，如 `v1.10.1`），回退时读取 `version.json` 的 `releaseTag`；房主程序读取 `version.json` 的 `host.version`（不应与游戏版本混用）。若只更新游戏而房主程序版本没变，可把新的游戏 HTML 作为 Release 附件上传，房主程序仍会正确判断自己已是最新。

## 4. 开发验证记录

- **v1.12.1 / v1.6.2**：重制联机接入（转发头识别、`--public-url` / 环境变量、Invite 地址刷新、手动粘贴网页地址自动转 ws 并补 /ws）与「立即更新」附件直链。jsdom 测试 6 / 6 + 邀请刷新 2 / 2 + 自动更新直链 12 / 12（含 720 局模糊测试）；真实 Host / 转发头、最终 v1.6.2 headless + 本地 HTTP/WS 反向代理端到端通过（直链页面、代理 publicUrl 邀请、file:// 页面粘贴 http 页面链接加入、开关同步、客人只读、隐藏手牌、HTTP 字节一致）。最终 HTML 7,073,601 字节 / SHA-256 `7517381e…e0106bf2`，房主 exe 838,656 字节 / SHA-256 `e590e268…ccb46678`（FileVersion 1.6.2.0）。宿主更新下载 URL 构造器通过反射验证（显式资产 / 缺省回退 / 非法资产名回退）；未在真实 GUI 中弹出更新提示或实机测试穿透服务商。
- **v1.12.0「Skylight」**：用户提供的 Skylight 原稿不改，复制为正式版并更新版本 / 单版本三语公告 / 自动更新 / 文档。jsdom 回归 17 / 17（含 720 局模糊测试）、自动更新 9 / 9、UI 兼容 6 / 6、v1.6.1 headless 真实中继与 HTTP 字节校验通过；最终 HTML 7,066,765 字节，SHA-256 `89ae41cc3d2e863a324218cf4c3aeb3f4fd9fa9ccc848b62067746da6e103c88`；房主仍为 v1.6.1。预览仅 lobby / game 由用户截图重制，其余为历史截图；未实机测试手柄。
- **v1.11.0**：游戏新增三项特色功能、8 页三语规则书、方向键焦点与手柄选色修复；房主 v1.6.1 未改。引擎断言 27 / 27、UI / DOM 断言 9 / 9（jsdom + 模拟布局）、模糊测试 720 局、真实 v1.6.1 headless 中继双客户端验证（开关同步、客人只读、质疑 / 不质疑、7 换牌目标与视图脱敏）均通过。最终 HTML 7,061,156 字节，SHA-256 `89cf8dad3d10b4b33ee3e1d385dcf424f835ccc8cb18b03f7fdcc411a42b33c3`；未做实机手柄 / 真实浏览器渲染截图。检查更新逻辑沿用 v1.10.1 / v1.6.1 的回退方案。
- 游戏（Edge，预览副本）：真实请求 `api.github.com` 的 Releases latest 返回 `v1.9.0`；测试副本 `APP_VERSION=1.8.0` 显示「发现新版本 v1.9.0」与「前往下载」；当前版 `1.9.1` 显示「已是最新版本（v1.9.0）」；用拒绝的 `fetch` 模拟离线，显示「暂时无法检查更新，请稍后再试。」且公告正常可见。
- 房主程序 v1.5.1：通过本地 HTTP 清单（`SOLSTICE_UPDATE_MANIFEST_URL`）验证 `host.version=1.5.1` → 「当前已是最新版本（Solstice LAN Host v1.5.1）。」；`host.version=1.5.2` / `releaseTag=v1.9.2` → 「发现新版本 Solstice LAN Host v1.5.2！」询问打开 Releases；本机默认 HTTPS 受 OS TLS 限制时的失败处理路径亦经实际点击验证。界面截图见 [`previews/lan-host-news.png`](../previews/lan-host-news.png)。
- v1.10.0 游戏（历史）：在 Edge 中重新验证热座流程（16 / 16）、标准映射虚拟手柄（20 / 20）与键盘 / 手柄按键提示切换（12 / 12）；三语 i18n 各 464 键；`node --check` 通过。当时 HTML 6,974,879 字节、SHA-256 `ddb70948…f7f7ab6`。
- v1.6.0 房主（历史）：实际启动并验证中文 / English / 日本語主窗口、公告窗口与语言切换；用 `SOLSTICE_UI_LANG_FILE=.work-v17\ui-language.txt` 以初始 `ja` 启动，确认运行日志与界面均为日文。语言偏好默认路径写入因当前沙箱拒绝写 `%APPDATA%`，未在该路径上实写验证。
- **v1.10.1 更新回退 QA（Edge，4 / 4）**：当时 `api.github.com/rate_limit` 显示匿名核心额度 `remaining=0`；模拟 Releases API 403 时，游戏真实请求 jsDelivr 的 `version.json` 并得到 `latest` 状态（latest 为当时远端 1.10.0）；所有更新源失败仍为友好错误；模拟主 API 返回 9.9.9 时仍优先采用其 `html_url`。最终 v1.10.1 HTML（6,978,719 字节，SHA-256 `7b674629…1e55030`）i18n 各 464 键且对齐、`node --check` 通过；经最终 v1.6.1 host headless 加载：`/` 返回字节与源文件一致，`version=1.6.1`、`htmlName=Solstice UNO v1.10.1.html`、`htmlBytes=6978719`。
- **v1.6.1 房主回退实测**：`SOLSTICE_UPDATE_MANIFEST_URL=http://127.0.0.1:8777/forbidden`（返回 403）+ `SOLSTICE_UPDATE_MANIFEST_FALLBACKS=http://127.0.0.1:8777/manifest.json`（临时 `host.version=1.6.2`）启动最终 v1.6.1 GUI，点击检查更新后弹出「发现新版本 Solstice LAN Host v1.6.2！」。未设置覆盖变量的真实默认请求因本构建机 .NET Framework 对 GitHub 与 jsDelivr 的 HTTPS 均失败（最后回退源超时显示「已取消一个任务」），公网 jsDelivr 回退未能在本沙箱实机验证；正常 Windows 环境走默认 API → jsDelivr → raw 的顺序。
- **发布后真实复查（v1.10.1 游戏）**：发布后 API 匿名额度仍为 `remaining=0`；等待 jsDelivr 分支缓存更新后，v1.10.1 游戏真实点击/调用检查更新得到「已是最新版本（v1.10.1）」；再模拟 Releases API 403 时也由 jsDelivr 得到 v1.10.1（2 / 2）。说明 CDN 更新刚发布可能有短暂传播时间，发版后应调用 purge 接口。

## 5. 许可证

仓库根目录的 `LICENSE` 为 MIT 文本，版权人为 **回梦小依 (BackDream)**，年份 2026。作者已确认：MIT 许可覆盖本仓库内的全部内容，**包括 `BGM/` 中的源 MP3、`previews/` 中的截图与嵌入生成的游戏 HTML**。
