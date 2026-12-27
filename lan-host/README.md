# Solstice LAN Host · 局域网房主程序

这是 Solstice UNO 的房主端桌面工具（Windows 单文件 exe，**v1.6.2 · 回梦小依 (BackDream)**），提供 **简体中文 / English / 日本語** 界面。它负责：

1. 导入随游戏提供的 **`Solstice UNO v1.12.1.html`**（也接受旧名 `Solstice UNO.html` 及其他版本号的 `Solstice UNO v….html`），把同一份单文件游戏原样提供给局域网内的浏览器；
2. 提供 HTTP 页面与 WebSocket 中继（`/ws`），让房主浏览器、朋友浏览器之间传递大厅、对局、聊天、踢人、重连令牌与版本信息；
3. 在窗口里显示运行状态、分享地址、房间号和日志；窗口左下角的「更新公告」链接可随时打开内置更新公告。

对局规则仍由房主浏览器里同一套游戏引擎计算，房主浏览器是权威端；中继只转发 JSON，不连接互联网。**内部传输为 HTTP（页面）+ WebSocket（房间消息）· TCP**。窗口以白 / 浅蓝卡片式界面展示这些信息；程序使用自绘的多尺寸图标（`assets/solstice-icon.ico`，由 `tools/IconGen.cs` 以 System.Drawing 绘制后编译嵌入）。

## v1.6.2：联机接入重制（直连、局域网与转发地址自适应）

- **自动识别外部入口**：`LanServer` 读取请求的 `Host` / `X-Forwarded-Host`、`X-Forwarded-Proto` 以及 `Forwarded` 的 proto；仅把公网域名或公网 IP 记作公开地址，忽略回环、私网、CGNAT 与 `.local`。`/api/config` 新增 `publicUrl`、`requestUrl`、`wsUrl`，`lanUrl` 与 `/api/health` 的 `shareUrl` / `wsUrl` 都使用当前最佳分享入口。通过 TCP 隧道、HTTP 隧道或反向代理到达时，邀请链接、复制网页地址、复制 WS 地址和地址清单都不再固定为局域网 IP。
- **预先指定地址**：`--public-url http(s)://host[:port]/` 或环境变量 `SOLSTICE_PUBLIC_URL` 可提前指定对外根地址（不能带路径 / 查询 / 片段）；未指定时零配置自动识别。
- **窗口自动刷新**：运行中每 800ms 检查分享地址签名，识别到新的转发地址后自动更新主地址、WS 地址与下方可复制清单，并提示「已自动切换到新的分享地址」；`打开房主页面` 在已有公开地址时直接打开公开地址。
- **验证**：最终 v1.6.2 headless 起真实 HTTP + WebSocket 中继，使用本地反向代理模拟转发入口，验证配置与健康检查、邀请链接、代理下的 WS，以及房主页面和从 file:// 打开的客人（粘贴 `http://127.0.0.1:18784/` 由游戏自动转为 `ws://127.0.0.1:18784/ws`）完整联机流程。另有原始 `Host` / `X-Forwarded-Host` / `X-Forwarded-Proto` 请求核对自动识别。
- **构建**：`--public-url` 使用 `normalize` 后注入；测试中实际核对了 `http://` / `https://`、带端口的转发入口与私网忽略逻辑。此版未改游戏规则或 WS 消息协议，继续兼容旧版 HTML（旧页面可连接，但不会获得新游戏端的地址转换与直链下载）。

## 往期兼容说明（v1.12.0）

v1.12.0「Skylight」是浏览器端游戏 HTML 的视觉重制与自动更新 / 修复版本；当时房主程序仍为 v1.6.1。自动更新由游戏在浏览器内完成，联机仍使用同一套 HTTP + WebSocket 中继。

## 往期兼容说明（v1.11.0）

v1.11.0 的特色功能、规则书扩展与导航 / 选色修复全部在浏览器端游戏 HTML 中实现；房主程序仍为 v1.6.1，无需更新。v1.6.1 的通用 WebSocket 中继会原样转发新增的质疑 / 接受 / 7 换牌目标与对局状态消息；已用 v1.6.1 headless 与两个客户端验证等待房间同步及对局动作。

## v1.6.1 修复：更新检查回退

- **原因**：v1.6.0 及以前只访问 GitHub 匿名 Contents API；匿名额度 60 次/小时/IP 用尽后返回 HTTP 403，界面就显示「暂时无法检查更新」。不是发布地址或 `version.json` 失效。
- **回退顺序**：仍先请求 GitHub Contents API；如果它返回 403 / 429 / 其他非 2xx、TLS / 网络错误、超时或 JSON 解析失败，自动依次读取 jsDelivr CDN（`https://cdn.jsdelivr.net/gh/Okbackv/Solstice-UNO@main/version.json?t=<ticks>`）与 raw.githubusercontent.com（`https://raw.githubusercontent.com/Okbackv/Solstice-UNO/main/version.json?t=<ticks>`）上的直接 manifest JSON。每个源最多 12 秒；全部失败才显示友好错误。
- **覆盖变量**：`SOLSTICE_UPDATE_MANIFEST_URL` 仍作为首选清单覆盖（设置后默认不访问公网回退，保持确定性）；新增可选 `SOLSTICE_UPDATE_MANIFEST_FALLBACKS`（用 `;` 或空白分隔的 HTTP(S) 地址列表）指定首选失败后的回退序列，便于本地镜像与自动化测试。
- **版本同步**：`SolsticeLanHost v1.6.1.exe`（**833,536 字节**，SHA-256 `a468b85a4997a0cd96723c9ba9b32789c19e50501eb8279d0bc75ca74b2b0ba4`，FileVersion `1.6.1.0`，ProductVersion `1.6.1 · 回梦小依 (BackDream)`）；页眉 / 页脚 / 公告副标题 / Assembly / `/api/config` / `/api/health` 均为 **1.6.1**；默认示例文件名更新为 `Solstice UNO v1.10.1.html`。三语内置公告顶部新增 v1.6.1 说明，v1.6.0 往期记录保留。
- **配套游戏 v1.10.1**：只改「检查更新」逻辑与版本号，热座、手柄、按键提示、联机协议均未改；Releases API 受阻时读取同一个 jsDelivr / raw 清单的 `releaseTag`。部署时请使用新的 `Solstice UNO v1.10.1.html` 与 host v1.6.1。
- **验证**：使用 `SOLSTICE_UPDATE_MANIFEST_URL=http://127.0.0.1:8777/forbidden`（403）与 `SOLSTICE_UPDATE_MANIFEST_FALLBACKS=http://127.0.0.1:8777/manifest.json`（`host.version=1.6.2`）启动最终 GUI 并点击检查更新，实际弹出「发现新版本 Solstice LAN Host v1.6.2！」。本机 .NET Framework 的 HTTPS 在当前沙箱对 GitHub 与 jsDelivr 均连接失败，故公网回退未能在本机实测；正常 Windows 环境会自动使用 CDN 回退。

## v1.6.0 更新记录：English / 日本語 界面

- **即时切换三语**：主窗口标题旁新增 `中文 · EN · 日本語` 链接；点击后重建界面并保存语言。运行服务时切换会保留正在运行的中继、房间号、HTTP / WS 地址与已有日志，并在日志末尾追加一条「界面语言已切换。」。首次启动若没有偏好文件，则按系统 UI 语言选择：中文系统 → 中文，日文系统 → 日文，其他 → English。
- **三语覆盖范围**：主窗口标题、副标题、步骤标题与说明、占位文字、按钮、状态 / 房间 / 复制提示、页脚、文件选择器标题与筛选器、导入 / 端口 / 浏览器等消息框、运行日志（含 `LanServer` 启动、连接、加入、离开等日志）、更新公告窗口的标题 / 标签 / 按钮、检查更新结果以及内置公告正文与往期记录。
- **语言偏好存储**：默认 `%APPDATA%\SolsticeLanHost\ui-language.txt`（内容为 `zh` / `en` / `ja`）。若该目录不可写，切换只在当前运行期间生效（静默忽略写入错误）；也可设置环境变量 `SOLSTICE_UI_LANG_FILE` 指向自定义可写路径（便携 / 测试用途）。旧的 `settings.txt`（游戏路径）与 `last-run.log` 不受影响。
- **版本同步**：`SolsticeLanHost v1.6.0.exe`（**829,440 字节**，SHA-256 `eccf5644626656396c37c3eb4a61cf0c70b94d13122e6b6316cd219beabfaf02`，FileVersion `1.6.0.0`，ProductVersion `1.6.0 · 回梦小依 (BackDream)`）；页眉 v1.6.0、页脚 `Solstice LAN Host 1.6.0`、公告副标题 v1.6.0、`/api/config` 与 `/api/health` 的 `version` 均为 **`1.6.0`**；默认示例文件名更新为 `Solstice UNO v1.10.0.html`。
- **配套游戏 v1.10.0**（`Solstice UNO v1.10.0.html`，6,974,879 字节，SHA-256 `ddb70948…f7f7ab6`）：新增热座同屏（2–4 人共用一台设备，逐回合传机隐私遮罩）与完整手柄支持（标准映射导航菜单、出牌、摸牌、UNO、规则书与设置）。房间协议与中继字段未改；游戏版本一致性检查与 v1.5.1 的更新检查、v1.5.0 的 `resumeToken` 全部保留。
- **源码**：新增 `src/HostLoc.cs`（三语字典、界面控件翻译遍历、语言偏好读写）；`src/Program.cs` 增加语言链接、`SwitchLanguage` 与三语公告正文；`src/LanServer.cs` 日志改走 `HostLoc`。`build.ps1` 的 `$version` 升为 `1.6.0` 并把 `HostLoc.cs` 纳入编译。
- **验证限制**：当前构建机的 DSH 沙箱拒绝写入 `%APPDATA%`，因此默认 `ui-language.txt` 的落盘未能实测；改用 `SOLSTICE_UI_LANG_FILE=.work-v17\ui-language.txt` 验证了首次直接以日文启动、界面与运行日志均为日文，以及在运行中切换 English 后服务保持运行。真实桌面环境写入 AppData 的路径正常可用。

## v1.5.1 更新：「检查更新」

- **更新公告窗口新增「检查更新」**：公告窗口右上角新增链接（标题栏右侧，已修正与标题控件不重叠）；点击后变为「检查中…」并临时禁用，随后通过 `HttpClient`（15 秒超时，UA `SolsticeLanHost/1.5.1`，TLS 1.2）读取 `https://api.github.com/repos/Okbackv/Solstice-UNO/contents/version.json?ref=main`，解码 base64 `content`，把 `host.version` 与本程序版本（`CurrentHostVersion = "1.5.1"`）按数字段比较。
- **结果提示**：已是最新 → 「当前已是最新版本（Solstice LAN Host v1.5.1）。」；发现新版 → 「发现新版本 Solstice LAN Host vX.Y.Z！」询问是否用默认浏览器打开该 `releaseTag` 的 GitHub Releases 页面（选「否」不做任何事）；网络 / 解析 / 非 2xx 失败 → 「暂时无法检查更新，请稍后再试。」与简短原因。只在你点击时联网，不自动下载、不覆盖 exe、不执行下载的文件；公告与问卷仍内置可离线阅读。
- **镜像 / 测试覆盖**：设置环境变量 `SOLSTICE_UPDATE_MANIFEST_URL` 为自定义 HTTP(S) 地址时，检查更新改读该地址（支持 GitHub Contents API `{content: base64}` 结构或直接 manifest JSON）。未设置时默认读取上面的 GitHub API。
- **当时版本为 1.5.1**：`SolsticeLanHost v1.5.1.exe`（807,424 字节，SHA-256 `ede7e4ab…7d165`，FileVersion `1.5.1.0`，ProductVersion `1.5.1 · 回梦小依 (BackDream)`，页眉 v1.5.1、页脚 `Solstice LAN Host 1.5.1`）；`/api/config` 与 `/api/health` 的 `version` 均为 `1.5.1`；默认示例文件名在当时更新为 `Solstice UNO v1.9.1.html`。公告窗口副标题、正文新增 v1.5.1 检查更新说明与 v1.5.0 往期记录。
- 当时配套游戏为 **v1.9.1**（`Solstice UNO v1.9.1.html`，6,928,058 字节，SHA-256 `866f30e6…67a01c`）：更新公告底部也新增了检查更新；之前的 BGM / AUTHOR 双行彩色署名、顶栏更新公告、5 / 10 / 15 / 20 秒掉线重连等待（默认 5 秒，等待期间牌局计时暂停）、多人结算回等待房间全部保留。
- 仍保留 v1.4.1 的文件名兼容规则：游戏 HTML 文件名可带任意合法版本号（或使用旧名 `Solstice UNO.html`），不合规名字（如 `index.html`、带额外备注 / `(1)` 的名字）仍拒绝；12 MB 与 HTML 内容校验不变。GUI 未显式指定 `--html` 时会选同目录版本号最高的合法 `Solstice UNO*.html`。
- 构建机测试提示：本机 .NET Framework 的 OS TLS 对 GitHub 返回 `SEC_E_NO_CREDENTIALS`，因此本机用 `SOLSTICE_UPDATE_MANIFEST_URL` 指向本地 HTTP 清单完成功能验证；普通 Windows 默认访问 GitHub API。详细记录见仓库 `docs/GITHUB_UPDATES.md`。

## v1.5.0 更新记录：重连令牌透传与「更新公告」

- 主窗口左下角新增「更新公告」链接，打开内置公告窗口；弹窗底部常驻问卷链接「问卷调查：https://v.wjx.cn/vm/YYHQQ9v.aspx」（点击用默认浏览器打开）。
- 掉线重连令牌透传：客人重新加入时可在 `join` 消息里携带 `resumeToken`；`HandleJoin` 先用 `CleanToken` 清洗（只保留 `A-Z a-z 0-9 _ -`，最多 96 位），非空时仅在转发给房主浏览器的 `peer-joined` 中增加 `resumeToken` 字段。是否接受该令牌、把客人接回哪个座位由房主浏览器判断；其他加入者不携带令牌，行为与原来完全相同。没有新增端口、HTTP 端点或帧类型，`relay` 的转发逻辑未改动。
- 当时 exe 版本为 1.5.0、`/api/config` 与 `/api/health` 的 `version` 为 `1.5.0`，配套游戏为 v1.9.0。

## v1.4.1 更新记录：文件名带版本号，导入时忽略版本号

- 游戏 HTML 当时改名为 `Solstice UNO v1.8.0.html`（现已被 v1.10.0 文件名取代），当前名称为 **`Solstice UNO v1.10.1.html`**；房主程序当时升到 v1.4.1（795,648 字节、`cc8c2203…7783f47f`），现已被 v1.6.0 取代。
- **文件名兼容规则**：不要求精确等于 `Solstice UNO.html`，只要文件名是「`Solstice UNO` + 可选版本号 + `.html`」即可，大小写不敏感，版本号前可用空格 / `-` / `_` / `.` 分隔，`v` 可省略。当前名 `Solstice UNO v1.10.1.html`、旧名 `Solstice UNO.html`，以及 `Solstice UNO 1.8.0.html`、`Solstice UNO-v2.3.1-beta.html`、`Solstice UNO_1.8.0.1.html`、`solstice uno V2.0.html` 等都能导入。只是放宽自己文件名的版本号，仍会拒绝 `index.html`、`Solstice Uno Helper v1.8.0.html`、`Solstice UNO v1.8.0 (1).html`、`Solstice UNO notes.html`、`.htm` / `.exe` / 备份后缀等不相关名字。
- 文件名通过后仍执行原有内容校验：不超过 12 MB、前 2 KB 必须含 `<html` 或 `<!doctype html`，整份字节原样提供给浏览器。GUI 的导入对话框筛选为 `Solstice UNO*.html`，拖拽、`--html`、`--headless` 与命令行位置参数全部走同一规则；headless 遇到不合规名字仍以退出码 `4` 结束并写日志。游戏 HTML 的 `/`、`/index.html` 路由不变。
- **自动选择同目录最新版**：设置文件仍是 `%APPDATA%\SolsticeLanHost\settings.txt`，升级 exe 不丢设置。GUI 启动且未显式传 `--html` 时，会查看上次记住文件所在目录，若旧名 / 旧版本路径已失效，则从同目录合法的 `Solstice UNO*.html` 中自动挑选版本号最高者（旧名 `Solstice UNO.html` 视为无版本号；同版本优先记住的那个、其次较新的修改时间），并在日志写明实际导入路径。通过 `--html`、拖入或浏览选中的文件直接按所选路径校验，不自动改选。
- 内部兼容性：命名空间 `SolsticeLanHost`、设置目录、临时错误日志名、内嵌图标资源名与 HTTP 路由均保持原样；`/api/config` 与 `/api/health` 的 `htmlName` 返回实际导入的带版本文件名（例如 `Solstice UNO v1.10.1.html`），只供显示与诊断，不影响游戏。旧的 `SolsticeLanHost.exe` 与无版本 HTML 副本已从工程和分发目录移除。

## 配套游戏 v1.10.0：热座同屏、完整手柄与三语房主

- **热座同屏**：游戏大厅 / 设置可选「热座同屏」与 2–4 位本地玩家；每回合先显示传机遮罩，确认后才显示当前玩家手牌，换人后旧手牌立即从 DOM / 辅助技术树移除。热座不写单机存档、不计单机战绩。房主程序无需任何改动即可原样提供新 HTML。
- **完整手柄支持**：支持标准映射的手柄；方向键 / 左摇杆浏览所有菜单与弹窗，A 确认、B 返回、Start 菜单 / 设置、View 规则书、LB / RB 翻规则页；游戏中方向键选牌、A 出牌、B / LT 摸牌、Y / RT 喊 UNO、X 保留所摸牌、LB / RB 切换手牌。连接 / 断开显示顶栏徽标与提示（本次用虚拟标准手柄验证，未做实体手柄实测）。
- **三语房主**：本版 v1.6.0 新增中文 / English / 日本語，标题旁即时切换；公告、日志、按钮、对话框与公告正文均三语。
- **检查更新与公告**：游戏 v1.12.0 每次打开会在后台自动检查一次最新版本（GitHub Releases API 的 latest，与 `tag_name` 比较；失败回退 jsDelivr / raw 的 `version.json`），发现新版自动弹出更新公告窗口；公告底部的「检查更新」栏仍可手动再次检查。房主程序 v1.6.1 未改，公告窗口右上角仍是手动点击检查 `version.json` 的 `host.version`。两者都不会自动下载 / 安装 / 执行文件；游戏与房主的公告、问卷均内置可离线查看。
- **往期保留功能**：联机掉线重连等待（5 / 10 / 15 / 20 秒，等待期局内计时暂停、超时 AI 接管）、结算后回等待房间、BGM / AUTHOR 彩色双行署名、等待房间 / 牌桌聊天、房主踢人与 `resumeToken` 透传。
- 版本一致性检查：房主与客人必须使用同一份 v1.10.0 HTML，旧于 v1.10.0 的客户端会被拒绝。若更新后仍看到旧版界面，请重新导入 `Solstice UNO v1.10.1.html` 并重启服务，让朋友们从房主地址刷新页面。

## v1.4 更新记录：加入对局的 WS 地址也可复制

- 「分享给朋友」卡片新增独立的 **复制 WS 地址** 按钮：复制 `ws://<当前局域网 IP>:<端口>/ws`（无可用局域网 IP 时回退 `ws://127.0.0.1:<端口>/ws`）；原「复制地址」更名为「复制网页地址」。两个按钮复制成功后分别在右上角显示提示，日志也会记录。
- 下方可复制清单同时列出 HTTP 与 WS 地址，按同一主机成对排列（当前局域网 IP 在前，随后 `127.0.0.1`）。支持选中后 `Ctrl+C`，或双击任意一行复制。
- 本次（v1.4）仅改房主程序界面与地址清单，不改联机协议或游戏 HTML；当时 exe 版本为 `1.4.0.0`、`/api/config` 与 `/api/health` 的 `version` 为 `1.4.0`。当前版本为 **1.6.1**。

## 使用方法（推荐流程）

1. 房主和朋友们在同一 Wi-Fi / 局域网时，关闭路由器的“AP 隔离 / 客户端隔离”（如果有）；需要跨网络时，用任意 TCP 隧道 / 反向代理工具把分配到的端口转发到本机监听的端口（默认 8765，HTTP 与 WebSocket 共用这一个 TCP 端口）。
2. 在房主电脑双击 **`SolsticeLanHost v1.6.2.exe`**。
3. 点「导入游戏文件…」（或把文件拖进窗口）。选择随游戏提供的 `Solstice UNO v1.12.1.html`；旧名 `Solstice UNO.html` 与其他合法版本号名字也可导入。第一张卡片显示路径、文件名与大小。
4. 端口保持默认 `8765`（被占用时换成 18765 等），在「启动联机服务」卡片点主按钮。若 Windows 防火墙询问，请勾选「专用网络」并允许访问；状态徽标变为「● 运行中」。
5. 直连：点「打开房主页面」，在房主浏览器的游戏大厅进入「局域网联机」→ 填昵称 →「创建房间（我是房主）」。经穿透 / 反代：**把隧道分配给你的公网入口 `http://对方域名:远程端口/` 在浏览器打开**（或在启动 exe 时加 `--public-url http://对方域名:远程端口/` 预填）；游戏页面加载后会自动使用该公网地址作为邀请链接，房主窗口也会自动把分享地址切到公网入口。
6. 在「分享给朋友」卡片点「复制网页地址」并把房间号发给朋友，让朋友用浏览器打开该地址 →「局域网联机」→ 填昵称 →「加入房间」。通过穿透访问后，复制的地址与下方清单会自动切到对外的域名与远程端口。
7. 朋友若打开的是本地 HTML：在「连接地址」可直接粘贴 `http://对方域名:远程端口/`（也可以粘贴 `ws://…/ws`、`wss://…/ws` 或省略协议的主机名），游戏会自动转换协议、补全 `/ws` 并连接；房间号填房主页面显示的 4 位。被识别为公开地址后，房主窗口可复制清单自动刷新。
8. 房主在房间面板选本桌人数（2–4 人）、按需选「掉线重连等待」（5 / 10 / 15 / 20 秒，默认 5 秒），等朋友入座；等待阶段可踢人、右侧可聊天。准备好后点「开始对局」；空局由 AI 补齐。一局结束后可「回到等待房间」继续下一局。

> 只导入一个 `Solstice UNO v….html` 就够：exe 会把它完整发给每个访问者，不需要另外部署资源目录。现在版本号写在文件名里；更新游戏时把新的 HTML 放进同一目录即可，旧版本文件即使还在也无需删除——房主程序启动时会自动挑选同目录版本号最高的合法文件。旧的 `index.html` 设置若指向的目录里有合法 `Solstice UNO*.html`，也会自动切过去。窗口左下角的「更新公告」可随时打开查看本程序更新说明。

## 版本一致性校验

- 当前游戏版本为 **1.12.1**（HTML 内 `APP_VERSION = "1.12.1"`，并在界面顶栏、大厅页脚与菜单显示）。房主程序当前为 **1.6.2**（新增通道 / 转发地址识别与直链更新；继续兼容原有联机协议）。房主 exe 版本不参与游戏版本比较，比较的是游戏 HTML 的 `APP_VERSION`；房主与所有客人必须使用同一版本的 HTML，旧版客户端会被拒绝。
- 房主浏览器创建房间、客人浏览器加入房间时都会发送 `version`。中继把房主版本放进给客人的 `joined.hostVersion`，把客人版本放进给房主的 `peer-joined.version`。
- 房主浏览器与客人浏览器分别比较对方版本与自己的 `APP_VERSION`，**必须完全一致才能加入**。不一致时房主回传 `lan-reject`（`reason: "versionMismatch"`），客人关闭连接并停在联机面板，显示：
  - 中文：`错误！与房主的版本号不一致！`
  - English：`Error! Your version number does not match the host's!`
  - 日本語：`エラー！ホストのバージョン番号と一致しません！`
- 因此请让朋友们直接从房主分享的页面打开当前版本；如果加入时看到版本不一致，刷新页面或改用房主提供的当前 HTML 即可。

## 联机怎么玩

- 最多 4 人同桌（1 位房主 + 3 位朋友）；空座位自动由 AI 补上（吉田 / 艾米莉 / 刘安瑞）。AI 风格选项为宽容的 / 正常的 / 犀利的。
- 每位玩家只收到自己的手牌；别人的手牌只有数量，牌堆内容不会下发给客户端。
- 出牌、摸牌、保留、喊 UNO、指定变色牌颜色都由客户端发给房主浏览器校验后广播。等待阶段房主可通过界面「踢出」真人客人；联机聊天（等待与局内）由房主浏览器校验并广播，均经本 exe 的现有中继。
- **思考限时**：联机中的真人回合，出牌 / 补牌选择限 **30 秒**，指定颜色限 **12 秒**；牌桌中央显示倒计时胶囊（最后 10 秒提醒），超时由房主浏览器自动出牌、摸牌、保留或选色，并写入日志。AI 与单机不受影响；UNO 待回应期间时钟暂停。房主面板与等待面板均写明该规则。
- **掉线重连**：客人意外掉线后，等待时限内 (默认 5 秒，可由房主在等待房间设为 10 / 15 / 20 秒) 会自动重连回原座位；等待期间座位保留、局内所有轮次 / UNO / AI 计时暂停，重连成功后计时从剩余时间继续。若客人自己点「离开房间」或浏览器被关闭且不再重连，仍按原逻辑由 AI 接手（等待房间内则移除座位）；房主端离开仍会关闭房间，不支持房主重连。
- 中途有人离开或关掉页面时，他/她的位置由 AI 接手，对局继续；房主离开或关闭房间时，所有朋友回到大厅。
- 对局不写入单机存档，也不计入单机战绩；联机结算后可回到等待房间直接开下一局，也可回大厅结束联机。
- 房主想结束联机：在牌桌菜单点「结束联机并回到大厅」，或在等待房间点「离开房间」。

## 朋友没有从 exe 地址打开页面？

优先让朋友直接用浏览器打开房主分享的 HTTP 地址。如果朋友打开的是本地 HTML，在「局域网联机」面板填昵称，并在「连接地址」粘贴以下任一形式（房间号填房主页面显示的 4 位）：

```text
http://房主的公网域名:远程端口/
https://房主的公网域名:远程端口/
ws://房主的IP或域名:端口/ws
wss://房主的IP或域名:端口/ws
```

游戏会把页面链接自动转换为同主机的 ws / wss 地址并补上 /ws；不支持或填错时会在面板上提示。若房主还没创建房间，加入方会看到「房间不存在，或房主尚未创建房间」。若朋友手里的 HTML 是别的版本，会看到版本不一致错误；请让朋友改用房主提供的当前版本（v1.12.1）。

## 命令行（可选）

```text
SolsticeLanHost v1.6.2.exe
    --html <Solstice UNO v1.12.1.html（或旧名 Solstice UNO.html）的路径>
    --port <1024-65535，默认 8765>
    --room <3-8 位字母数字，可省略自动生成>
    --public-url <http(s)://对外域名[:端口]/，可选；不能带路径、查询或片段>
    --start          启动后直接开启联机服务（GUI 模式）
    --open           服务启动后自动打开房主页面（已知公开地址时优先公开地址）
    --no-open        不自动打开浏览器
    --headless       不显示窗口（配合 --html / --port / --log）
    --log <文件>     日志追加写入文件
```

环境变量 `SOLSTICE_PUBLIC_URL` 等价于 `--public-url`（命令行参数优先）；未指定时从转发请求自动识别。
`--headless` 用于脚本化验证或服务器式运行：进程会一直阻塞到被结束，不弹窗。无论 GUI 还是 headless，都会检查导入文件名必须符合「`Solstice UNO` + 可选版本号 + `.html`」（旧名 `Solstice UNO.html` 也通过，大小写不敏感）；headless 遇到其他文件名会直接以退出码 `4` 结束，并把原因写入 `--log`。命令行显式传入的 `--html` 不参与 GUI 的同目录自动升级。

## 常见问题

- **提示文件名必须是 Solstice UNO v… .html**：请选择随游戏提供的 `Solstice UNO v1.12.1.html` 或旧名 `Solstice UNO.html`，不要重命名为 `index.html` 或其他与游戏无关的名字。只有 `Solstice UNO` 后面的版本号可以自由变化；`Solstice UNO v1.9.1 (copy).html`、`Solstice UNO notes.html` 这类带额外备注的名字仍会被拒绝。名称合规但内容不是游戏 HTML 时，会显示「这不是可用的 Solstice UNO 游戏文件（找不到 HTML 文档标记）。」
- **同目录有多个版本，导入哪一个**：GUI 自动载入（未显式传 `--html`）会挑版本号最高的合法 `Solstice UNO*.html`，例如 v1.10.0 会正确高于 v1.9.1；如果启动参数显式给了 `--html`，或你自己拖入 / 浏览选了某个版本，则使用你指定的那个，方便回退测试。
- **朋友打不开地址**：同一 Wi-Fi 下确认使用窗口里的本机局域网 IP 地址（不是 `127.0.0.1`）、防火墙允许专用网络且路由器没有开启 AP 隔离。经隧道 / 反向代理时，确认隧道指向本机实际监听端口（默认 8765）、使用分配的公网入口（http 对应 ws，https 对应 wss），并已至少打开一次公网页面或在 exe 启动时用 `--public-url` 指定入口；程序识别后会显示「已识别转发地址」。
- **端口被占用**：停止占用程序，或在窗口里换一个端口重新启动。朋友们需改用新地址。
- **版本不一致错误**：这表示对方浏览器里的游戏版本与房主不同。让朋友刷新或从房主 exe 显示的地址打开；房主也可以重新导入当前 `Solstice UNO v1.12.1.html` 并重启服务后让朋友刷新。不要手动混用新旧 HTML。
- **掉线了怎么办**：让客人的页面保持打开并检查 Wi-Fi；浏览器会自动重连，房主与其余玩家会看到「等待 xxx 重新连接…」并暂停计时。超时后该客人由 AI 接管；客人页面会提示「重连超时」并返回大厅。要改变等待时长，请房主在开局前的等待房间改「掉线重连等待」。
- **更新公告 / 检查更新在哪里**：游戏内点顶栏扩音器图标，公告底部有「检查更新」栏；房主程序主窗口左下角点「更新公告」，弹窗右上角有「检查更新」链接。公告正文与问卷均内置；常驻问卷链接 `https://v.wjx.cn/vm/YYHQQ9v.aspx` 只有点击时才打开。游戏每次打开会在后台自动联网检查一次（访问 GitHub Releases latest，失败回退 jsDelivr / raw 清单），也可在公告底部手动再次检查；房主程序仍是手动点击时才联网读取 `version.json`。游戏发现新版后的「立即更新」会直接打开对应 Release 附件（游戏 HTML）的下载链接，房主检查更新也直接打开对应房主 EXE 附件链接；都需点击才由浏览器下载，不会自动下载、安装或执行文件。游戏内点顶栏扩音器图标仍可查看仅含当前版本的公告。
- **检查更新失败**：离线、超时、请求太频繁（GitHub 匿名 API 每小时约 60 次）或网络受限时，会提示稍后再试；内置公告仍可正常查看。房主程序可用环境变量 `SOLSTICE_UPDATE_MANIFEST_URL` 指向镜像 / 本地清单测试（支持 GitHub Contents API `{content: base64}` 结构或直接 manifest JSON）。本机若出现 OS TLS 凭据错误，请检查系统 TLS 与网络环境。
- **Windows 提示未知发布者 / SmartScreen**：这是本地自行编译、未做商业代码签名的 exe；文件属性里的「公司 / 版权 / 产品 / 版本」及图标是作者元数据与署名，不等于受信任的发布者证书。可点「更多信息 → 仍要运行」；源码在本目录 `src/` 中，可用 `build.ps1` 重编译。
- **关闭窗口后连接断开**：房间与中继是 exe 进程内的内存状态，关闭窗口即停止服务，这是预期行为。
- **只支持 Windows**：exe 使用 Windows 自带的 .NET Framework 4.x / WinForms，适用于 Windows 10 与 Windows 11。
- **计时器与协议怎么看**：服务运行时牌桌中央会显示倒计时；exe 页眉徽标与步骤 02 说明写 `HTTP + WebSocket · TCP`，运行日志输出对应语言版本的传输协议说明；`/api/config` 与 `/api/health` 返回 `version: "1.6.1"`、`transport: "HTTP + WebSocket over TCP"`、`htmlName: "Solstice UNO v1.10.1.html"`（实际导入哪个版本就返回哪个名字）。切换界面语言时这些地址与版本不变。

## 重新编译

在 Windows PowerShell 中运行：

```powershell
powershell -ExecutionPolicy Bypass -File .\lan-host\build.ps1
```

需要系统自带的 `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`（.NET Framework 4.x）并引用 `System.Net.Http.dll`（由 `build.ps1` 自动加上，无需 NuGet、Visual Studio 或联网）。源码为 `src/HostLoc.cs`（三语字典、控件遍历翻译、语言偏好读写）、`src/LanServer.cs`（HTTP / WebSocket / 版本字段转发 / 房间中继 / `resumeToken` 透传 / 三语日志）与 `src/Program.cs`（WinForms 界面、语言切换、文件名检测、更新公告与检查更新窗口、命令行入口）；`build.ps1` 会把 `assets/solstice-icon.ico` 同时作为 `/win32icon` 与嵌入资源编入 exe。图标由 `tools/IconGen.cs` 生成，如需重画可执行：

```powershell
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:exe /r:System.Drawing.dll /out:IconGen.exe .\lan-host\tools\IconGen.cs
.\IconGen.exe .\lan-host\assets\solstice-icon.ico
```

`build.ps1` 顶部的 `$version = "1.6.1"` 决定输出文件名 `SolsticeLanHost v1.6.1.exe`；重新编译后生成的是这个带版本号的文件，不会再生成旧名 `SolsticeLanHost.exe`。如需升版，请同时修改 `$version`、`src/Program.cs` 里的三个 Assembly 版本属性、页眉 / 页脚 / 公告窗口标题与 `HostNewsText()` 中的版本、`src/HostLoc.cs` 的三语字典，以及 `src/LanServer.cs` 中 `/api/config`、`/api/health` 的 `version`。编译后的 exe 文件版本为 `1.6.1.0`，产品版本 `1.6.1 · 回梦小依 (BackDream)`，产品名为 `Solstice UNO · 至日优诺`。
