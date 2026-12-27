# Solstice UNO · 至日优诺

以晴空蓝、玻璃白与暖阳黄为主色的 UNO 游戏。**单文件、零外部依赖、可离线游玩**：**Skylight 视觉重制**、完整规则、1–3 位 AI 对手、热座同屏（2–4 人共用一台设备）、完整手柄支持、三语界面、**8 页图解规则书**、三项可选的「特色功能」（+2/+4 叠加、0-7 换牌、+4 质疑）、自动存档、可局域网或经隧道 / 反向代理联机的多人模式（等待房间、聊天、掉线重连等待、访问地址自适应）、打开时自动检查一次更新的公告（「立即更新」直达附件下载）与两首内嵌循环播放的背景音乐。

作者 / 发布者：**回梦小依 (BackDream)**  
当前版本：游戏 **v1.12.1** · 房主程序 **v1.6.2**（2026-12-27；重制联机接入与直接下载的小更新，需同时更新游戏与房主）

仓库地址：**https://github.com/Okbackv/Solstice-UNO** · [Releases](https://github.com/Okbackv/Solstice-UNO/releases)

![Solstice UNO Skylight 大厅](previews/lobby.png)

## 立即开始

- **单机 / AI 对战**：下载或克隆本仓库后，用现代浏览器（Edge / Chrome / Firefox / Safari）直接打开 `Solstice UNO v1.12.1.html` 即可；无需安装、无需联网，也可以把这一份 HTML 单独发给朋友离线玩。
- **热座同屏**：同一台设备上 2–4 人轮流玩，在大厅把「对战模式」切到「热座同屏」并选人数；每回合会先盖上传机隐私遮罩，由当前玩家确认后查看自己的手牌。
- **联机多人（Windows 房主）**：运行 `lan-host/SolsticeLanHost v1.6.2.exe`（主窗口可切换 中文 / EN / 日本語）→ 点「导入游戏文件…」选择 `Solstice UNO v1.12.1.html` → 启动联机服务（默认端口 8765，HTTP 与 WebSocket 共用）→ 本机 / 同一 Wi-Fi 打开窗口显示的地址，或经 TCP 隧道 / 反向代理打开分配给你的公网网页地址，即可创建房间并自动分享当前入口；详见下方「联机 / 穿透玩法速览」。
- **GitHub Release（推荐发布方式）**：在 [Releases](https://github.com/Okbackv/Solstice-UNO/releases) 中下载 v1.12.1 附件。GitHub 会把附件名里的空格规范为点号，所以 Release 里实际文件名是 `Solstice.UNO.v1.12.1.html` 与 `SolsticeLanHost.v1.6.2.exe`（仓库内路径仍为带空格的 `Solstice UNO v1.12.1.html` / `lan-host/SolsticeLanHost v1.6.2.exe`，内容相同）。
- 当前发布文件的完整校验值见 [`version.json`](version.json) 与 [`CHANGELOG.md`](CHANGELOG.md)。

| 游戏文件 | 大小 | SHA-256 |
| --- | --- | --- |
| `Solstice UNO v1.12.1.html` | 7,073,601 字节 | `7517381e3ef8ebbe9cd8117196c4f6b4657c1c2c4bce1bf28240d497e0106bf2` |
| `lan-host/SolsticeLanHost v1.6.2.exe` | 838,656 字节 | `e590e26847500150a029a269df45f712add2869fd37c82c89eaf5b4fccb46678` |

> 房主 exe 是用 Windows 自带 .NET Framework 4.x 的 `csc.exe` 本地编译的小工具，没有购买商业代码签名证书，SmartScreen 可能提示未知发布者；可用源码与 `lan-host/build.ps1` 自行重编译。

## v1.12.1：重制联机方式、手动地址兼容与「立即更新」直达下载

- **重制联机方式（房主程序 v1.6.2）**：房主程序会从请求的 `Host` / `X-Forwarded-Host`、`X-Forwarded-Proto` 与 `Forwarded` 自动识别浏览器实际访问使用的域名、http/https 与端口；回环、私网、CGNAT、`.local` 不会被误认成公开地址。`/api/config` 新增 `publicUrl` / `requestUrl` / `wsUrl`，`lanUrl` 与 `/api/health` 的 `shareUrl` 自动切到最佳分享入口。房主窗口的「复制网页地址」「复制 WS 地址」、下方清单与「打开房主页面」都会跟随公开入口自动刷新，不再只给出局域网 IP。新增可选启动参数 `--public-url http(s)://host[:port]/` 与环境变量 `SOLSTICE_PUBLIC_URL` 预填根地址；不填则零配置，从任何经隧道 / 反向代理到达的 HTTP 或 WebSocket 请求中自动学习。
- **游戏 v1.12.1 邀请与手动加入**：邀请链接优先使用 `config.publicUrl`，否则非回环页面使用当前页面 origin，回环页面回退 `config.lanUrl`；房主停在等待房间时，只要中转入口进入过一次，每 2.5 秒的配置轮询会自动刷新邀请链接。朋友即使打开的是本地 HTML，也能在「连接地址」直接粘贴 `http://` / `https://` 房主网页链接、`ws://` / `wss://` 地址或省略协议的主机名；游戏自动转换协议、保留路径并补齐 `/ws` 入口，占位符、错误提示与说明三语更新。
- **「立即更新」直达 Release 附件下载**：按钮从「前往下载」改为「立即更新」（Update now / 今すぐ更新）。检查到新版后，Releases API 成功时取 `assets` 中游戏 HTML 的 `browser_download_url`；无有效资产时按标签拼出 `https://github.com/Okbackv/Solstice-UNO/releases/download/vX.Y.Z/Solstice.UNO.vX.Y.Z.html`；镜像清单回退使用 `game.releaseAsset`。只接受官方 `/releases/download/` 链接，点击后浏览器直接发起附件下载，不再先到 Release 页面或 GitHub 仓库。房主程序 v1.6.2 的「检查更新」也改为直接打开对应 `SolsticeLanHost.vX.Y.Z.exe` 附件链接。仍必须在玩家点击后才打开下载，不会自动下载或执行文件。
- **公告**：游戏公告仍只保留当前版本 v1.12.1（三语各 5 条）。房主程序 v1.6.2 的内置「更新公告」也改为只显示当前版本三语说明。公告只称「重制联机方式」，不提任何内网穿透品牌。Skylight 原稿、Aurora 尝试稿未改；Skylight 界面、规则、特色功能、热座、手柄、聊天、重连全部保留。
- **验证摘要**：jsdom 专项与 720 局模糊测试 6 / 6、邀请地址刷新 2 / 2、自动更新与直链下载 12 / 12；最终 v1.6.2 headless + 本地 HTTP / WebSocket 反向代理端到端通过（`--public-url` 配置、邀请链接、从 `file://` 页面粘贴 `http://` 页面链接自动转换为 ws 加入、开关同步、客人只读、手牌隐藏、HTTP 字节一致）。直接 `Host` / `X-Forwarded-Host` / `X-Forwarded-Proto` 自动识别测试通过；房主更新下载链接构造器经反射测试显式资产、缺省回退与非法资产名回退。**限制**：未在真实第三方穿透服务或真实浏览器 GUI 中实机测试；本轮没有重拍预览。

## 往期（v1.12.0「Skylight」）：晴空视觉重制、仅当前版本公告、自动检查更新

- **Skylight 晴空新装**：大厅、牌桌、手牌、设置、规则书与各类弹窗全面换装——晴空蓝 / 玻璃白 / 暖阳黄配色、云朵纸飞机主视觉、新的品牌徽记、玻璃胶囊顶栏、BGM / AUTHOR 署名固定区、重新绘制的卡面、牌背与功能图标，并针对手机、窄屏和高手牌数量重新整理了布局。美术原稿来自用户提供的 `Solstice UNO - Skylight.html`；正式版副本只做版本号、单版本公告与自动更新接入，**原稿保持逐字节不变**。
- **公告只显示当前版本**：`NEWS_ITEMS` 精简为唯一一条 v1.12.0 公告（三语各 6 条：Skylight 视觉、署名布局、处罚张数修复、手牌溢出修复、联机延迟 / 调试存档修复、自动更新），v1.8.0–v1.11.0 的旧公告条目全部移除，不再在更新公告窗口中展示。
- **自动检查更新**：游戏每次打开后约 0.65 秒在后台检查一次最新版本，仍先请求 GitHub Releases latest，失败则依次回退 jsDelivr 与 raw 上的官方 `version.json`。发现比当前更新的版本时，自动弹出更新公告窗口，顶部版本更新栏显示「发现新版本 v…」和「前往下载」；不会自动下载、安装或执行任何文件。已是最新、离线或检查失败时保持安静，不打扰开局；如果当时在游戏中或已有弹窗，则延后到回到大厅 / 关闭弹窗后再弹出。公告内手动「检查更新」仍保留，返回状态会刷新。
- **来自 Skylight 的修复**：抽牌堆 / 弃牌堆不足时，+2 / +4、叠加惩罚、质疑成功 / 失败与漏喊 UNO 都按实际抽到的张数记录与显示（不再写死 2 / 4 / 6，也不会在完全没抽到时谎称抽了牌）；三语日志与 toast 动态更新。手牌间距按可用宽度收紧并在必要时启用密集排列，受罚后大量手牌不再溢出屏幕。非联机与 AI 座位不再显示延迟徽标。调试快速模式不写 / 删玩家存档、不改本地战绩。BGM / AUTHOR 不再悬浮遮挡界面，对局菜单底部也保有署名。
- **保留**：三项特色功能、8 页图解规则书与手柄示例、热座同屏、完整手柄支持、三语、联机 / 重连 / 聊天、BGM/AUTHOR 全部保留。房主程序仍是 v1.6.1（未改源码，无需更新）。
- **验证摘要**：jsdom 回归 17 / 17（含 720 局 8 种特色组合模糊测试）、自动更新 9 / 9、UI / 手柄 / 规则书 / 热座 6 / 6；v1.6.1 headless 真实中继双客户端通过，HTTP 返回 7,066,765 字节且与源文件逐字节一致。**未做真实浏览器截图 / 实机手柄测试**：新的 lobby / game 预览依据用户提供的 Skylight 截图，仅缩放为 1600px 宽并将版本徽标从原稿的 v1.11.0 改为 v1.12.0；其余预览仍是历史版本，自动更新弹窗未截图。

## 往期大更新（v1.11.0）：特色功能、规则书手柄示例与导航 / 选色修复

- **三项「特色功能」**：大厅、设置与联机等待房间新增三枚独立开关，**默认全部关闭，可同时开启多个**；界面与规则书都提示「特色功能可能破坏游戏体验与平衡」。单人 / 热座自行调整；联机由房主在等待房间修改并实时同步，客人只读。
  1. **+2 / +4 叠加**：+2 可叠 +2；+4 可叠 +2 或 +4；+2 不能叠 +4。无法或不愿续叠者摸走累计张数并被跳过；最后一张 +2 / +4 出完立即获胜，下一位仍先摸走累计张数，不能续叠或质疑。
  2. **0-7 换牌**：7 → 出牌者自选任意另一名玩家交换全部手牌；0 → 所有人按当前出牌方向把整手牌交给下家；最后一张 0 / 7 打出立即获胜、不换牌；因换牌只剩 1 张牌的玩家也要喊 UNO。
  3. **+4 质疑**：开启后手里有同色牌也能出 +4。直接打出的 +4（前面无叠加）可由下一位质疑：质疑成功，出 +4 者摸 4 张，质疑方不摸并正常出牌；失败，质疑方摸 6 张并被跳过；不质疑则摸 4 张并被跳过。叠加中的 +4 不可质疑；同时开启叠加时可用 +4 反叠加。+4 作为最后一张牌时直接获胜，不进入质疑。
- **规则书扩充为 8 页**：第 07 页「快捷键与牌桌诀窍」补全 9 行手柄示例（方向键 / 左摇杆、A / B / X / Y、LB / RB、LT / RT、View / Start）与键盘 K / Tab；新增第 08 页三语特色功能规则、使用范围与风险提示图；第 03 / 04 页基础规则标明默认限制及对应的特色规则页。
- **方向键与手柄修复**：修复大厅键盘方向键不生效；键盘与手柄共用空间焦点导航并显示清楚的蓝色焦点高亮；可选主按钮优先（大厅落在「开始游戏」）。修复手柄在游戏内选色界面仍显示键盘「1 2 3 4」的问题：手柄模式改为方向键 / 左摇杆选择颜色、A 确认、LB / RB 切换，并显示对应手柄提示。
- **联机与隐私**：+4 质疑与 7 换牌选择有 30 秒限时（超时按不质疑 / 自动选择处理）；客人视图不包含出牌者是否还有旧颜色牌的机密字段，只在权威端结算后公布结果。
- **版本与验证**：游戏 v1.11.0，房主仍为 v1.6.1（无需更新）。规则引擎断言 27 / 27、UI / DOM 断言 9 / 9、整局模糊测试 720 局（8 种组合 × 2/3/4 人 × 30 种子）通过；真实 v1.6.1 headless 中继双客户端验证房主开关同步、客人只读、不质疑 / 质疑成功、7 换牌目标同步与视图脱敏。**限制**：本轮 UI 测试使用 jsdom + 模拟布局（非真实浏览器截图），未做实机手柄兼容性确认；previews 保留旧版截图，新界面请直接运行游戏查看。

## 往期修复（v1.10.1 / v1.6.1）：更新检查不再被 GitHub 匿名额度卡死

- **原因**：两处检查更新都优先访问 GitHub 匿名 REST API；共享出口 IP 的匿名额度只有 60 次/小时，额度用尽后两个接口都会返回 HTTP 403，因此同时显示无法检查更新。不是版本地址改变，也不是版本号或附件名写错。
- **游戏 v1.10.1**：Releases API 受限、超时、非 2xx 或格式异常时，自动回退读取 jsDelivr CDN 与 `raw.githubusercontent.com` 上官方 `version.json` 的 `releaseTag`，仍然只在点击「检查更新」时联网，不自动下载或执行文件。
- **房主 v1.6.1**：Contents API 失败后自动回退 jsDelivr CDN 与 raw.githubusercontent.com 上的 `version.json`。`SOLSTICE_UPDATE_MANIFEST_URL` 仍可覆盖首选清单；新增可选 `SOLSTICE_UPDATE_MANIFEST_FALLBACKS`（`;` 或空白分隔的 HTTP(S) 地址）覆盖回退列表。三语公告新增 v1.6.1 修复说明，其余功能与协议未改。

## 功能亮点

- **UNO 规则**：数字牌、+2 / +4、跳过、反转、变色牌，UNO 喊牌与待回应、复核惩罚；思考限时（联机真人：出牌 / 补牌选择 30 秒，选色 12 秒；+4 质疑与 7 换牌选择也是 30 秒）。
- **特色功能（v1.11.0，默认全部关闭）**：+2 / +4 叠加、0-7 换牌、+4 质疑；每项独立开关、可同时开启多项。单人 / 热座在大厅或设置中调整；联机仅房主可在等待房间修改并实时同步。界面与规则书均提示：可能破坏游戏体验与平衡。
- **单机多人桌**：1–3 位 AI（宽容的 / 正常的 / 犀利的），速战或俱乐部积分赛；自动存档、连胜与最佳连胜统计。
- **热座同屏（Hotseat）**：2–4 位真人玩家轮流用同一台设备。每回合先显示传机遮罩；确认后才显示当前玩家的手牌，换人后旧手牌立即从画面、DOM 与辅助技术树移除。摸到可出的牌、打出变色牌或等待喊 UNO 时仍由同一位玩家操作；不写入单机存档、不计入单机战绩。
- **完整手柄支持**：标准映射（Xbox / DualSense / Switch Pro 等）。方向键 / 左摇杆导航所有菜单与弹窗，并显示蓝色焦点高亮；A 确认、B 返回、Start 菜单 / 设置、View 规则书、LB/RB 翻规则页或切换选色；游戏内方向键选牌、A 选中 / 打出、B / LT 摸牌、Y / RT 喊 UNO、X 保留所摸牌、LB/RB 切换手牌；设置滑块以左右键调整。游戏内选色弹窗按提示模式显示手柄操作或键盘 1–4，不再混用。连接 / 断开时显示提示与顶栏徽标。
- **可见按键提示**：大厅、牌桌中央、变色 / 结算 / 规则书等弹窗与热座传机遮罩均显示 keycap 按键徽标；摸牌堆、UNO!、保留按钮与传机按钮也带键帽。在 设置 → 操作方式 中切换「按键提示：键盘 / 手柄」；只切换提示显示，鼠标、触控、键盘与手柄始终可用。键盘新增 `K` 保留所摸牌。
- **三语界面**：游戏与房主程序都支持简体中文 / English / 日本語。游戏可在设置中切换；房主程序点标题旁「中文 · EN · 日本語」即时切换，并记住偏好。
- **联机（直连与转发地址）**：房主浏览器为权威端，房主 exe 原样发送 HTML 并中继 WebSocket 消息；除同机 / 同一 Wi-Fi 外，也支持经 TCP 隧道或反向代理访问。房主自动识别转发入口并刷新分享地址，游戏邀请链接随公网域名 / 端口 / https 变化；手动加入接受网页链接或 ws 地址并自动补全 /ws。最多 4 人桌，空位 AI 补齐；等待房间与局内聊天；房主可踢出等待中的客人。
- **掉线重连等待**：房主可选 5（默认）/ 10 / 15 / 20 秒。客人短暂断线时保留座位、手牌与重连令牌，自动带令牌重连；局内等待时轮次、选色、UNO 待回应与 AI 行动计时暂停，重连成功后从剩余时间继续；超过等待时间才由 AI 接管。该保护针对客人端短暂断网；房主关闭 / 离开仍会结束房间。
- **结算后回等待房间**：多人对局结束后点「回到等待房间」，保留房间、座位与聊天，直接准备下一局；也可用「离开房间」回大厅。单机结算仍为「回到大厅」。
- **背景音乐与署名**：左下角显示两行彩色渐变字——`BGM: 至日与轻摇` / `AUTHOR: 回梦小依`（牌桌为 `BGM: 轻跃至日之上`）；两首 MP3 完整内嵌，不依赖外部文件或网络。
- **更新公告与自动检查更新**：顶栏扩音器按钮，三语公告弹窗（只显示当前版本公告），当前版本未读小红点。**每次打开游戏都会在后台自动检查一次最新版本**：发现新版本时自动弹出更新公告窗口，点击「立即更新」直接打开对应 Release 附件的下载链接，由浏览器发起下载，不经过 GitHub Release 页面；不自动下载或执行文件。已是最新、离线或失败时静默，游戏内或已有弹窗时会延后。公告底部仍可手动再次检查。GitHub 匿名 API 被限流或失败时自动回退到 jsDelivr / raw 上的官方 `version.json`，并按 `game.releaseAsset` 构造同一附件直链。房主 exe v1.6.2 的「检查更新」仍是手动，但同样直接打开发布包中对应版本的房主程序附件链接。
- **界面与无障碍**：桌面 / 手机适配、键盘与手柄操作、读屏标签、减弱动画偏好、自绘 SVG 图标。

## 问卷调查

更新公告弹窗底部常驻一份**问卷调查**链接（房主 exe 的公告弹窗底部也有同一份）：

**https://v.wjx.cn/vm/YYHQQ9v.aspx**

- 入口在游戏内「更新公告」列表下方与房主程序公告窗口底部，始终可见。
- 只有点击链接时才在新窗口 / 默认浏览器打开问卷；游戏与 exe 本身不会自动加载该网址或上传任何游戏数据。
- 欢迎反馈玩法、界面、联机体验或任何建议。

## 界面预览

| 热座同屏 · 传机隐私遮罩（v1.10.0） | 热座同屏 · 确认后查看自己的手牌（v1.10.0） |
| --- | --- |
| ![热座传机遮罩](previews/hotseat-pass.png) | ![热座揭示手牌](previews/hotseat-reveal.png) |

| 手柄提示模式（设置中切换；牌桌显示 D-Pad / A / B / Y 与摸牌堆 B 键帽） |
| --- |
| ![手柄按键提示](previews/gamepad-hints.png) |

| 牌桌（v1.12.0 Skylight；预览来自用户 Skylight 截图） | 规则书（历史预览） |
| --- | --- |
| ![牌桌](previews/game.png) | ![规则书](previews/rulebook.png) |
| 独立设置界面 | 结算 |
| ![设置](previews/settings.png) | ![结算](previews/result.png) |

| 局域网等待房间（掉线重连等待 5 / 10 / 15 / 20 秒、房间聊天） | 房主主窗口中文界面（v1.6.0，IP 已脱敏） |
| --- | --- |
| ![局域网等待房间](previews/lan.png) | ![Solstice LAN Host](previews/lan-host.png) |

| 房主主窗口 English（v1.6.0） | 房主主窗口 日本語（v1.6.0） |
| --- | --- |
| ![Solstice LAN Host English](previews/lan-host-en.png) | ![Solstice LAN Host 日本語](previews/lan-host-ja.png) |

| 更新公告（v1.10.0 热座与手柄） | 等待掉线重连（计时暂停示例） |
| --- | --- |
| ![更新公告](previews/news.png) | ![重连等待](previews/reconnect.png) |

| 房主程序「更新公告」弹窗（右上角检查更新） | 牌桌聊天 |
| --- | --- |
| ![房主公告弹窗](previews/lan-host-news.png) | ![牌桌聊天](previews/chat.png) |

| 手机大厅（390×844 视口） | 手机牌桌（390×844 视口） |
| --- | --- |
| <img src="previews/mobile-lobby.png" width="250" alt="手机大厅"> | <img src="previews/mobile-game.png" width="250" alt="手机牌桌"> |

> 预览说明（v1.12.1）：顶部大厅与牌桌仍是用户提供的 Skylight v1.12.0 预览（徽标显示 v1.12.0），本轮 v1.12.1 未重拍；其余规则书、设置、结算、重连、房主窗口、聊天与手机端图片仍是 v1.10 / v1.11 / v1.6 历史预览。房主程序 v1.6.2 的自动地址刷新、联机手动填写的网页链接提示、立即更新直链下载均未截图，请以实际运行结果为准；联机预览中的玩家名、聊天与地址为演示样本。

## 联机 / 穿透玩法速览

1. 在房主电脑运行 `lan-host/SolsticeLanHost v1.6.2.exe`（Windows .NET Framework 4.x；主窗口可切换 中文 / EN / 日本語），导入当前 `Solstice UNO v1.12.1.html`，点「启动联机服务」，保持默认端口 8765 或你选定的其他端口。
2. **本机 / 同一 Wi-Fi**：房主点「打开房主页面」或在浏览器打开窗口显示的地址 →「局域网联机」→ 填昵称 →「创建房间（我是房主）」。朋友打开同一地址 →「加入房间」。
3. **跨网络（TCP 隧道 / 反向代理）**：用你选用的穿透工具新建到本机 `127.0.0.1:8765` 的 TCP 隧道（HTTP 页面与 WebSocket 共用此端口），然后在浏览器打开它分配给你的 **公网网页入口**（`http://分配域名:远程端口/`，经 HTTPS 反代则用对应 `https://`）；或在启动房主程序时加上 `--public-url http://分配域名:远程端口/`。房主程序会自动识别公网域名、协议与端口，把「复制网页地址 / 复制 WS 地址」和清单切换为这个入口；等待房间的邀请链接也会自动更新。
4. 房主把页面显示的邀请地址和 4 位房间号发给朋友；朋友打开该网页加入即可。朋友若打开的是本地 HTML：在「连接地址」可直接粘贴 `http://分配域名:远程端口/`（或 `https://`、`ws://…/ws`、`wss://…/ws`、省略协议的主机名），游戏会自动转为正确的 ws / wss 地址并补上 `/ws`；再填房间号。若你们直接用 ws 地址，房主窗口「复制 WS 地址」会给出对应的 `ws(s)://公网入口/ws`。
5. 等待房间可设 2–4 人桌、掉线重连等待（5 / 10 / 15 / 20 秒）、聊天、房主踢人；准备好后「开始对局」，空位由 AI 补齐。结算后可「回到等待房间」开下一局；房主离开 / 结束联机时房间关闭。尽量使用同一个版本的 `v1.12.1` 页面，否则会提示版本不一致。
6. 更详细的房主程序说明、命令行、版本校验与排错见 [`lan-host/README.md`](lan-host/README.md)。

## 检查更新

- **游戏 v1.12.1（自动 + 手动）**：每次打开后在后台自动检查一次 → 请求 GitHub Releases API 的 `releases/latest`，用 `tag_name` 与 `APP_VERSION` 按数字段比较；API 受限 / 失败时回退 jsDelivr → raw 的官方 `version.json`。有新版本时自动弹出更新公告窗口，版本更新栏显示「发现新版本 v…」与**「立即更新」**：点击后直接打开该版本 Release 游戏 HTML 附件的下载链接（`https://github.com/Okbackv/Solstice-UNO/releases/download/vX.Y.Z/Solstice.UNO.vX.Y.Z.html`），由浏览器直接发起下载，不再访问 Release 页面或仓库。已是最新、离线或失败时保持安静；游戏内或已有弹窗时会延后到大厅 / 弹窗关闭后再弹；公告底部「检查更新」可手动再次检查。**不会自动点击下载或执行文件**。
- **房主程序 v1.6.2（手动）**：在「更新公告」右上角点「检查更新」→ 通过 GitHub Contents API 读取 `main` 分支的 `version.json`（失败自动回退 jsDelivr → raw）→ 比较 `host.version`。已是最新 / 发现新版 / 暂时无法检查都会弹窗提示；发现新版时直接打开对应 `SolsticeLanHost.vX.Y.Z.exe` 附件下载链接（不经过 Release 页面），不自动执行下载的文件。
- 房主程序支持环境变量 `SOLSTICE_UPDATE_MANIFEST_URL` 指向自定义清单 URL（镜像 / 测试；支持 GitHub Contents API 结构或直接 manifest JSON），以及 `SOLSTICE_UPDATE_MANIFEST_FALLBACKS` 覆盖回退列表。
- 机器可读清单为 [`version.json`](version.json)（版本、文件名、大小、SHA-256、发布标签、`releaseAsset`、仓库与更新接口地址），各版本记录见 [`CHANGELOG.md`](CHANGELOG.md)，发布与更新检查约定见 [`docs/GITHUB_UPDATES.md`](docs/GITHUB_UPDATES.md)。
- 更新接口：`https://api.github.com/repos/Okbackv/Solstice-UNO/releases/latest`（游戏）；`https://api.github.com/repos/Okbackv/Solstice-UNO/contents/version.json?ref=main`（房主）。附件名以 `version.json` 的 `releaseAsset` 为准。

## 项目结构

```text
.
├─ Solstice UNO v1.12.1.html      单文件游戏（v1.12.1；联机接入与立即更新直达下载；Skylight 界面；内联 CSS / JS / SVG / Web Audio / 两首 MP3）
├─ BGM/                            两首背景音乐源 MP3（回梦小依）
├─ lan-host/
│  ├─ SolsticeLanHost v1.6.2.exe   房主程序（Windows，.NET Framework 4.x；中文 / EN / 日本語；转发地址自适应）
│  ├─ README.md                   使用、版本校验与排错
│  ├─ build.ps1                   用系统 csc.exe 重编译
│  ├─ assets/solstice-icon.ico    自绘图标
│  ├─ tools/IconGen.cs            图标生成器
│  └─ src/
│     ├─ LanServer.cs             HTTP / WebSocket / 房间中继 / resumeToken 透传
│     ├─ HostLoc.cs               房主程序三语界面与日志翻译
│     └─ Program.cs               WinForms 界面、语言切换、文件名检测、更新公告 / 检查更新窗口、命令行
├─ previews/                      预览截图
├─ docs/GITHUB_UPDATES.md         发布流程与更新检查接口
├─ version.json                   最新版本清单
├─ CHANGELOG.md                   更新记录
├─ LICENSE                        MIT License
└─ README.md                      本文件
```

## 从源码重编译房主程序

HTML 本身无需构建。房主程序在装有 Windows 自带 .NET Framework 4.x 的机器上运行（`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`），不需要 NuGet、Visual Studio 或联网：

```powershell
powershell -ExecutionPolicy Bypass -File .\lan-host\build.ps1
```

产物是 `lan-host/SolsticeLanHost v1.6.2.exe`（v1.12.0 未改房主源码；v1.12.1 更新为 v1.6.2）。详细说明见 [`lan-host/README.md`](lan-host/README.md)。

## 验证摘要

- **v1.12.1 HTML 专项（jsdom 调试桥）6 / 6 通过**：`<meta name="version">` 与 `APP_VERSION` 均为 1.12.1；三语各 523 个叶子键且对齐；规则书各 8 页；`NEWS_ITEMS` 仅 1 条 v1.12.1、三语各 5 条、无内网穿透品牌；版本徽标 v1.12.1；`lanManualServerToWs` 18 个地址样例（http/https/ws/wss/裸主机/带路径与 index.html/非法地址）；邀请地址在非回环页面、publicUrl 与缓存间的优先级；720 局 8 种特色组合模糊测试（108 张牌守恒，0 失败），快速模式不改玩家存档 / 战绩。
- **v1.12.1 邀请地址自动刷新 2 / 2 通过**：回环页面依次尝试 `config.publicUrl` → `config.lanUrl`；房主等待房间在轮询得到的配置出现 `publicUrl` 后自动将邀请链接从局域网地址切到公开地址并重绘。
- **v1.12.1 自动更新与「立即更新」直链 12 / 12 通过（jsdom，模拟 fetch）**：Releases API 返回真实资产列表时链接等于游戏 HTML 的 `browser_download_url`；标签页 / 仓库 URL 不再使用；API 无有效资产或只有站外资产时按标准名构造官方 `/releases/download/` 链接；API 403 时 CDN 清单用 `game.releaseAsset` 构造；CDN 失败时 raw 清单无资产字段也能按标准名构造；最新版静默且隐藏按钮；离线无弹窗；关闭不重开、不重复检查；设置弹窗中延后弹出；手动复查仍指向直链。三语按钮标签静态核对为 立即更新 / Update now / 今すぐ更新。
- **v1.12.1 房主 v1.6.2 真实构建与转发测试**：`build.ps1` 编译成功，exe 838,656 字节，SHA-256 `e590e26847500150a029a269df45f712add2869fd37c82c89eaf5b4fccb46678`，FileVersion 1.6.2.0 / ProductVersion 1.6.2 · 回梦小依 (BackDream)。v1.6.2 headless 起真实服务；原始 HTTP 请求验证：回环与私网 Host 不写入 publicUrl，公网 `Host: demo-tunnel.example:45678` → publicUrl/lanUrl `http://demo-tunnel.example:45678/`、wsUrl `ws://…:45678/ws`；`Host: uno.example.com` + `X-Forwarded-Proto: https` → https / wss；`X-Forwarded-Host: game.example.net:9443` + 多值 https proto → https://game.example.net:9443/。`--public-url http://127.0.0.1:18784/` 与真实 HTTP/WS 反向代理：/api/config 与 /api/health 版本 1.6.2、shareUrl 为该入口、代理下 GET / 返回 7,073,601 字节且与最终源文件逐字节一致（SHA-256 7517381e3ef8ebbe9cd8117196c4f6b4657c1c2c4bce1bf28240d497e0106bf2 短值 `7517381e…e0106bf2`）。两个 jsdom 客户端——房主经代理打开，客人从 `file://` 打开本地 HTML 并粘贴 `http://127.0.0.1:18784/`——成功经代理 WebSocket 建房 / 加入；客人 `wsUrl` / `manualServer` 归一为 `ws://127.0.0.1:18784/ws`、座位 1、无自动 config；等待房间房主开关可点、客人 disabled 且 setFeature 返回 false，房主开启 +4 质疑即时同步；开局双方 features 一致、客人视图隐藏房主手牌。房主更新链接构造器经反射核对：显式资产名 / 缺失标签与资产名回退 / 非法资产名回退 / 标签与资产版本不同仍按给出的合法名直链。**限制**：未接入真实第三方穿透服务（本地反向代理 + 原始 Host/转发头模拟），未做真实浏览器 GUI 更新弹窗点击、实机手柄或新截图；游戏内直链下载由真实发布后附件回下载验证。
- **v1.12.0 回归（jsdom 调试桥）17 / 17 通过**：版本 / 三语键集合 / 单版本公告；处罚与实际抽牌张数（普通 +2 / +4、叠加、质疑成功 / 失败、UNO 超时；牌堆不足时 1 张与 0 张均如实显示）；调试快速模式不改存档与战绩；720 局 8 种特色组合 × 2/3/4 人模糊测试无异常、无卡死、108 张牌守恒；叠加 / 质疑 / 0-7 语义回归；罚牌后密集手牌布局；延迟徽标只在真实联机真人座位显示；菜单与顶栏 BGM/AUTHOR；Skylight 样式、主视觉与图标节点。
- **v1.12.0 自动更新 9 / 9 通过（jsdom，模拟 fetch）**：有新版时一次后台检查后自动弹出更新公告窗口并显示版本号与前往下载链接；关闭后不重开、不重复请求；手动再次检查可用；最新版静默且只请求一次；API 403 时经 jsDelivr 回退发现新版并弹窗；全部离线 / 失败时无弹窗且游戏可用（API + 两镜像）；已有设置弹窗或游戏内时延后，关闭回到大厅后再弹。真实发版后的最新版本检查另见帖子发布记录；自动检查不会下载或执行文件。
- **v1.12.0 UI / 兼容 6 / 6 通过**：手柄选色提示与方向键 / A 确认、键盘 1–4 仍保留、大厅方向键焦点、三特色开关默认关与设置风险提示、规则书 07 / 08、热座遮罩揭示。
- **v1.12.0 真实中继**：v1.6.1 headless 加载 Solstice UNO v1.12.0.html：`GET /` 返回 7,066,765 字节且 SHA-256 `89ae41cc…6e103c88`，`/api/config` 与 `/api/health` 的 `htmlName=Solstice UNO v1.12.0.html`、`htmlBytes=7066765`、`version=1.6.1`。两个 jsdom 客户端连接真实 `/ws`：房主等待室开关可编辑、客人 disabled 且修改 API 返回 false；房主开关实时同步；开局继承房主选择；客人手牌隐藏且无 `attackerHadMatch` / `hadMatch`；客人接受 +4 质疑 → 摸 4 跳过并同步给房主。
- **v1.12.0 静态**：内联脚本语法检查通过；`<meta name="version">` 与 `APP_VERSION` 均为 1.12.0；三语各 523 个叶子 i18n 键且键集合对齐；规则书各 8 页；`NEWS_ITEMS` 仅 1 条 v1.12.0（三语各 6 条）；Solstice UNO v1.12.0.html **7,066,765 字节**，SHA-256 `89ae41cc3d2e863a324218cf4c3aeb3f4fd9fa9ccc848b62067746da6e103c88`。原始 `Solstice UNO - Skylight.html` 未修改（SHA-256 `e8acad5ca7e7509ed7a2f73fffe0832801d30488b0e66d0e440a911b682deb35`）。**预览限制**：大厅 / 牌桌预览由用户截图缩放在版本徽标上改为 v1.12.0；其余预览是历史截图；没有重拍自动更新弹窗，也没有实机手柄测试。
- **v1.11.0 规则引擎断言（jsdom 调试桥）27 / 27 通过**：三项默认关闭、独立开关与下一局继承；叠加链 / 累计惩罚 / 最后一张 +2 或 +4；质疑成功（出牌者摸 4、质疑方正常出牌）、失败（质疑方摸 6 跳过）、不质疑（摸 4 跳过）、叠加中不可质疑、反叠加、与 UNO 的先后；客户端视图无 `attackerHadMatch` / `hadMatch`；7 自选对手、两人自动换、0 按方向轮转、最后一张 0/7 无换牌获胜、换到单张也喊 UNO；新阶段存档有效。
- **v1.11.0 UI / DOM 断言 9 / 9 通过（jsdom + 模拟布局，非真实浏览器截图）**：手柄选色弹窗无数字键帽、正确手柄提示、方向键切换、A 选色；键盘模式仍显示 1–4；挑战 / 换牌弹窗的按钮、默认焦点与点击结果；设置三开关、风险提示与联机锁定；规则书 07 / 08 在三语下各 9 条手柄行、8 页；方向键焦点移动与高亮。
- **v1.11.0 整局模糊测试 720 / 720 通过**：8 种组合 × 2/3/4 人 × 30 种子；无异常、无卡死，并统计到叠加 927、累计惩罚 811、0 换牌 337、7 换牌 806、质疑失败 288、质疑成功 99。
- **v1.11.0 真实中继双客户端 QA（v1.6.1 headless exe；两个 jsdom 页面）通过**：等待房间房主三枚开关可编辑、客人 disabled；房主点击开关后客人 `ui.lan.features` 实时同步，客人调用 `Lan.setFeature` 返回 false；开局继承房主选择；客人视图隐藏房主手牌且无 `attackerHadMatch` / `hadMatch`；客人点击「不质疑」→ 摸 4 跳过，点击「质疑」且出牌者确有旧颜色 → 出牌者摸 4、质疑方正常出牌；7 换牌弹窗选择目标后双方手牌与下一回合同步。**未做实机手柄 / 真实浏览器渲染测试**，本轮预览图未重拍。
- **v1.11.0 静态**：提取内联脚本 `node --check` 通过；`<meta name="version">` 与 `APP_VERSION` 均为 1.11.0；三语各 524 键且对齐，各 8 页规则书；`Solstice UNO v1.11.0.html` 7,061,156 字节，SHA-256 `89cf8dad…a42b33c3`。房主 exe 未改（v1.6.1，833,536 字节）。 最终 v1.6.1 headless 加载最终 v1.11.0 HTML：`GET /` 返回 7,061,156 字节、与源文件逐字节相同且 SHA-256 一致；`/api/config` 与 `/api/health` 的 `version=1.6.1`、`htmlName=Solstice UNO v1.11.0.html`、`htmlBytes=7061156`。
- **v1.10.0 热座 QA（Edge，16 / 16 通过）**：通过真实大厅按钮开启 3 人热座并开局；验证传机遮罩锁定、手牌 DOM 清空与 `inert`、当前玩家揭示、出牌后换人自动重新盖住、摸牌 / 保留牌、UNO 待回应保持同一玩家、完整一局结束、热座胜利文案、再来一局与回大厅；单机战绩未变化。
- **v1.10.0 手柄 QA（Edge，20 / 20 通过；标准映射虚拟手柄驱动轮询）**：验证连接徽标、方向键移动焦点、A 触发焦点按钮、B 关闭弹窗、View 打开规则书、LB/RB 翻页、Start 打开设置 / 游戏菜单、左右键调节音量滑块，以及热座下 A 确认传机、方向键选牌、A 出牌、B 摸牌、X 保留所摸牌与断开后的徽标隐藏。真实实体手柄（Xbox / DualSense / Switch Pro 等）不在本次测试机上，未做实机兼容性确认。
- **v1.10.0 按键提示 QA（Edge，12 / 12 通过）**：键盘 / 手柄提示切换、设置弹窗立即刷新、大厅与牌桌上下文提示栏、抽牌堆 / 保留 / 传机按钮键帽、`drawnChoice` 保留键帽、切回键盘后 `K` 保留所摸牌与换人、传机遮罩 `Enter` 提示、变色弹窗 `1–4` 键帽。也验证切换提示不会关闭原有键盘 / 手柄 / 鼠标 / 触控输入。
- **v1.10.0 静态与回归**：HTML `<meta name="version">` 与 `APP_VERSION` 为 1.10.0；`node --check` 通过；三语 i18n 各 **464** 键且对齐；单人 AI、联机、聊天、掉线重连与更新检查路径保留，原有 21 / 21 真实中继 QA 结论作为历史回归参考。
- **v1.6.0 房主三语**：实际启动主窗口并切换到 English / 日本語，核对主窗口、状态标签、按钮、运行日志、公告窗口；通过 `SOLSTICE_UI_LANG_FILE` 使用可写偏好文件验证首次直接以日本語启动（日志也为日语）。本机沙箱禁止写入 `%APPDATA%`，因此默认偏好写入路径未在本机实际落盘验证；正常桌面环境使用 `%APPDATA%\SolsticeLanHost\ui-language.txt`，无写入权限时静默保持当前会话语言。新版本检查沿用 v1.5.1 逻辑，未改网络接口。
- **v1.10.1 更新回退 QA（Edge，4 / 4 通过）**：确认当时 API 匿名额度 `remaining=0`；模拟 Releases API 返回 HTTP 403 时，游戏真实读取 jsDelivr 的 `version.json` 并得到 `latest` 状态（未报错）；所有来源均失败时回到友好错误；主 Releases API 正常时仍优先采用其 `html_url`。全部只在点击时联网，游戏 v1.10.1 其余热座 / 手柄 / 提示逻辑未改。
- **发布后真实复查（v1.10.1，2 / 2 通过）**：发布后 API 匿名额度仍为 `remaining=0`；待 jsDelivr 分支缓存刷新后，真实检查更新显示「已是最新版本（v1.10.1）」，再强制 Releases API 返回 403 时也经 jsDelivr 得到 v1.10.1。发布流程建议调用 `https://purge.jsdelivr.net/gh/Okbackv/Solstice-UNO@main/version.json` 立即刷新分支缓存（本次已调用）。
- **v1.6.1 房主更新回退实测**：以 `SOLSTICE_UPDATE_MANIFEST_URL=http://127.0.0.1:8777/forbidden` 返回 403、`SOLSTICE_UPDATE_MANIFEST_FALLBACKS=http://127.0.0.1:8777/manifest.json` 返回临时的 `host.version=1.6.2` 启动最终 v1.6.1 GUI，点击「检查更新」后弹出「发现新版本 Solstice LAN Host v1.6.2！」——证明首个清单失败后会继续使用回退来源。未设置覆盖时，程序依次尝试 GitHub Contents API、jsDelivr CDN、raw.githubusercontent.com；在当前构建机 .NET Framework 链路上三条 HTTPS 均因本机 Schannel/网络限制失败（真实点击显示「已取消一个任务」），未能在本沙箱验证真实公网回退；该限制与 v1.5.1 以来记录的构建机 TLS 现象一致。
- **v1.6.1 构建**：`build.ps1` 重新编译成功；exe **833,536 字节**，SHA-256 `a468b85a4997a0cd96723c9ba9b32789c19e50501eb8279d0bc75ca74b2b0ba4`，FileVersion 1.6.1.0、ProductVersion `1.6.1 · 回梦小依 (BackDream)`。
- **v1.10.1 / v1.6.1 headless**：最终 v1.6.1 exe 以 `--headless` 加载最终 v1.10.1 HTML；`/` 返回 6,978,719 字节且 SHA-256 与源文件一致，`/api/config` 与 `/api/health` 的 `version` 为 1.6.1、`htmlBytes` 为 6,978,719、`htmlName` 为 `Solstice UNO v1.11.0.html`。
- **构建机说明**：本机 .NET Framework 的 OS Schannel 对 `api.github.com` 返回 `SEC_E_NO_CREDENTIALS`（同机 curl/git 亦受影响，Node / Edge 正常），房主程序的默认 HTTPS 更新检查在本机不可用；沿用受支持的环境变量 `SOLSTICE_UPDATE_MANIFEST_URL` 以本地 HTTP 清单验证更新检查的约定。正常 Windows 上默认仍走 GitHub API。
- 最终文件校验值与 [`version.json`](version.json) 一致；房主 exe 与 HTML 文件哈希见上表。

## 署名、许可与声明

- **作者 / 发布者**：回梦小依 (BackDream)。代码、文案、界面、自绘图标与背景音乐均由作者提供 / 制作；背景音乐《至日与轻摇》《轻跃至日之上》作者为回梦小依。
- **许可证**：仓库根目录的 [`LICENSE`](LICENSE) 为 **MIT License**，Copyright (c) 2026 回梦小依 (BackDream)。作者已确认：MIT 许可覆盖本仓库内的全部内容，**包括 `BGM/` 中的源 MP3、`previews/` 中的截图与由它们嵌入生成的单文件游戏**。
- 本项目是原创的非官方同人实现，与 Mattel / UNO 品牌方无关联；UNO 为其权利人的商标。
- 单机数据与设置只保存在当前浏览器本地存储；联机对局、聊天、踢人与重连令牌只在当前房间内存与房主电脑的 exe 间经局域网 TCP 中继，不落盘、不经过外部服务器；问卷链接仅在你主动点击时打开。
- 没有调用生图模型：游戏内视觉元素全部由内联 CSS、SVG、DOM 绘制；音效由 Web Audio 实时合成；背景音乐为作者提供的两首 MP3。
