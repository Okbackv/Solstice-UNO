# Solstice UNO · 至日优诺

白色与浅蓝为主色的 UNO 游戏。**单文件、零外部依赖、可离线游玩**：完整规则、1–3 位 AI 对手、热座同屏（2–4 人共用一台设备）、完整手柄支持、三语界面、7 页图解规则书、自动存档、可局域网联机的多人模式（等待房间、聊天、掉线重连等待）、内置更新公告与两首内嵌循环播放的背景音乐。

作者 / 发布者：**回梦小依 (BackDream)**  
当前版本：游戏 **v1.10.1** · 房主程序 **v1.6.1**（2026-12-20）

仓库地址：**https://github.com/Okbackv/Solstice-UNO** · [Releases](https://github.com/Okbackv/Solstice-UNO/releases)

![Solstice UNO 大厅](previews/lobby.png)

## 立即开始

- **单机 / AI 对战**：下载或克隆本仓库后，用现代浏览器（Edge / Chrome / Firefox / Safari）直接打开 `Solstice UNO v1.10.1.html` 即可；无需安装、无需联网，也可以把这一份 HTML 单独发给朋友离线玩。
- **热座同屏**：同一台设备上 2–4 人轮流玩，在大厅把「对战模式」切到「热座同屏」并选人数；每回合会先盖上传机隐私遮罩，由当前玩家确认后查看自己的手牌。
- **局域网多人（Windows）**：运行 `lan-host/SolsticeLanHost v1.6.1.exe`（主窗口可切换 中文 / EN / 日本語）→ 点「导入游戏文件…」选择 `Solstice UNO v1.10.1.html` → 启动服务（默认端口 8765）→ 打开房主页面；朋友们用浏览器打开窗口显示的局域网地址并加入房间。
- **GitHub Release（推荐发布方式）**：在 [Releases](https://github.com/Okbackv/Solstice-UNO/releases) 中下载 v1.10.1 附件。GitHub 会把附件名里的空格规范为点号，所以 Release 里实际文件名是 `Solstice.UNO.v1.10.1.html` 与 `SolsticeLanHost.v1.6.1.exe`（仓库内路径仍为带空格的 `Solstice UNO v1.10.1.html` / `lan-host/SolsticeLanHost v1.6.1.exe`，内容相同）。
- 当前发布文件的完整校验值见 [`version.json`](version.json) 与 [`CHANGELOG.md`](CHANGELOG.md)。

| 游戏文件 | 大小 | SHA-256 |
| --- | --- | --- |
| `Solstice UNO v1.10.1.html` | 6,978,719 字节 | `7b674629092c5e3b39354d9c051e2a73a269218ef21de9395e8c3a8051e55030` |
| `lan-host/SolsticeLanHost v1.6.1.exe` | 833,536 字节 | `a468b85a4997a0cd96723c9ba9b32789c19e50501eb8279d0bc75ca74b2b0ba4` |

> 房主 exe 是用 Windows 自带 .NET Framework 4.x 的 `csc.exe` 本地编译的小工具，没有购买商业代码签名证书，SmartScreen 可能提示未知发布者；可用源码与 `lan-host/build.ps1` 自行重编译。

## v1.10.1 / v1.6.1 修复：更新检查不再被 GitHub 匿名额度卡死

- **原因**：两处检查更新都优先访问 GitHub 匿名 REST API；共享出口 IP 的匿名额度只有 60 次/小时，额度用尽后两个接口都会返回 HTTP 403，因此同时显示无法检查更新。不是版本地址改变，也不是版本号或附件名写错。
- **游戏 v1.10.1**：Releases API 受限、超时、非 2xx 或格式异常时，自动回退读取 jsDelivr CDN 与 `raw.githubusercontent.com` 上官方 `version.json` 的 `releaseTag`，仍然只在点击「检查更新」时联网，不自动下载或执行文件。
- **房主 v1.6.1**：Contents API 失败后自动回退 jsDelivr CDN 与 raw.githubusercontent.com 上的 `version.json`。`SOLSTICE_UPDATE_MANIFEST_URL` 仍可覆盖首选清单；新增可选 `SOLSTICE_UPDATE_MANIFEST_FALLBACKS`（`;` 或空白分隔的 HTTP(S) 地址）覆盖回退列表。三语公告新增 v1.6.1 修复说明，其余功能与协议未改。

## 功能亮点

- **UNO 规则**：数字牌、+2 / +4、跳过、反转、变色牌，UNO 喊牌与待回应、复核惩罚；思考限时（联机真人：出牌 / 补牌选择 30 秒，选色 12 秒）。
- **单机多人桌**：1–3 位 AI（宽容的 / 正常的 / 犀利的），速战或俱乐部积分赛；自动存档、连胜与最佳连胜统计。
- **热座同屏（Hotseat）**：2–4 位真人玩家轮流用同一台设备。每回合先显示传机遮罩；确认后才显示当前玩家的手牌，换人后旧手牌立即从画面、DOM 与辅助技术树移除。摸到可出的牌、打出变色牌或等待喊 UNO 时仍由同一位玩家操作；不写入单机存档、不计入单机战绩。
- **完整手柄支持**：标准映射（Xbox / DualSense / Switch Pro 等）。方向键 / 左摇杆导航所有菜单与弹窗；A 确认、B 返回、Start 菜单 / 设置、View 规则书、LB/RB 翻规则页；游戏内方向键选牌、A 选中 / 打出、B / LT 摸牌、Y / RT 喊 UNO、X 保留所摸牌、LB/RB 切换手牌；设置滑块以左右键调整。连接 / 断开时显示提示与顶栏徽标。
- **可见按键提示**：大厅、牌桌中央、变色 / 结算 / 规则书等弹窗与热座传机遮罩均显示 keycap 按键徽标；摸牌堆、UNO!、保留按钮与传机按钮也带键帽。在 设置 → 操作方式 中切换「按键提示：键盘 / 手柄」；只切换提示显示，鼠标、触控、键盘与手柄始终可用。键盘新增 `K` 保留所摸牌。
- **三语界面**：游戏与房主程序都支持简体中文 / English / 日本語。游戏可在设置中切换；房主程序点标题旁「中文 · EN · 日本語」即时切换，并记住偏好。
- **局域网联机**：房主浏览器为权威端，房主 exe 原样发送 HTML 并中继 WebSocket 消息；最多 4 人桌，空位 AI 补齐；等待房间与局内聊天；房主可踢出等待中的客人。
- **掉线重连等待**：房主可选 5（默认）/ 10 / 15 / 20 秒。客人短暂断线时保留座位、手牌与重连令牌，自动带令牌重连；局内等待时轮次、选色、UNO 待回应与 AI 行动计时暂停，重连成功后从剩余时间继续；超过等待时间才由 AI 接管。该保护针对客人端短暂断网；房主关闭 / 离开仍会结束房间。
- **结算后回等待房间**：多人对局结束后点「回到等待房间」，保留房间、座位与聊天，直接准备下一局；也可用「离开房间」回大厅。单机结算仍为「回到大厅」。
- **背景音乐与署名**：左下角显示两行彩色渐变字——`BGM: 至日与轻摇` / `AUTHOR: 回梦小依`（牌桌为 `BGM: 轻跃至日之上`）；两首 MP3 完整内嵌，不依赖外部文件或网络。
- **更新公告与检查更新**：顶栏扩音器按钮，三语公告弹窗，当前版本未读小红点；公告底部可手动「检查更新」，有新版本时显示「前往下载」。房主 exe 主窗口左下角也有「更新公告」窗口，右上角可手动「检查更新」。v1.10.1 / v1.6.1 起，GitHub 匿名 API 被限流或失败时会自动回退到 jsDelivr / raw 上的官方 `version.json`；仍只在点击时联网，不自动下载或执行文件。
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

| 牌桌（v1.10.0 热座对局，顶栏显示手柄已连接） | 规则书 |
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

> 预览说明：大厅、热座传机遮罩、热座揭示手牌、手柄提示模式、牌桌、设置与更新公告预览由最终 v1.10.0 游戏生成（热座 / 牌桌预览中的手柄徽标来自测试用标准映射虚拟手柄，不是实体手柄拍摄；`gamepad-hints.png` 是在设置中切到手柄提示后用同一虚拟手柄的按键状态配合截取的提示模式示意，未按下手柄按键）；房主主窗口中 / EN / 日本語预览由最终 v1.6.0 exe 生成。规则书、结算、等待房间、聊天、重连与手机端预览沿用 v1.9.0 版式（这些路径在 v1.10.0 中保留），其中版本徽标可能为旧版。联机预览里的玩家名、聊天与地址是演示样本；房主窗口截图中的 IP 为演示用回环地址，真实局域网地址以实际运行为准。

## 局域网玩法速览

1. 同一 Wi-Fi / 局域网内的房主电脑运行 `lan-host/SolsticeLanHost v1.6.1.exe` 并导入当前 HTML；可在窗口左下角打开「更新公告」，并在标题旁切换 中文 / EN / 日本語。
2. 房主打开自己的局域网页面并「创建房间（我是房主）」；把窗口显示的网页地址给朋友；朋友打开后「加入房间」。
3. 等待房间可设本桌人数（2–4 人）、掉线重连等待（5 / 10 / 15 / 20 秒）、聊天、房主踢人；准备好后「开始对局」，空位由 AI 补齐。
4. 结算后可「回到等待房间」开下一局；房主离开 / 结束联机时房间关闭。
5. 连接地址占位示例为 `ws://127.0.0.1:8080/ws`（只是回环示例；实际连接请直接打开房主窗口里的网页地址，或粘贴房主窗口「复制 WS 地址」给出的地址）。

更详细的房主程序说明、命令行、版本校验与排错见 [`lan-host/README.md`](lan-host/README.md)。

## 检查更新

v1.10.0 游戏与 v1.6.0 房主程序都已内置**手动检查更新**：

- **游戏**：在「更新公告」底部点「检查更新」→ 请求 GitHub Releases API 的 `releases/latest` → 用 `tag_name` 与本地 `APP_VERSION` 按数字段比较。已是最新会显示「已是最新版本（v…）」；有新版本会显示「发现新版本 v…」与「前往下载」按钮，点击在新窗口打开 GitHub Releases 页面。只在你点击时联网；离线或请求失败时提示稍后再试，内置公告照常可看。
- **房主程序**：在「更新公告」右上角点「检查更新」→ 通过 GitHub Contents API 读取仓库 `main` 分支的 `version.json`（自动解码 base64）→ 比较 `host.version` 与程序版本。已是最新 / 发现新版 / 暂时无法检查都会弹窗提示；发现新版可选择打开 Releases 页面。不自动下载、安装或执行任何文件。
- 房主程序支持环境变量 `SOLSTICE_UPDATE_MANIFEST_URL` 指向自定义清单 URL（镜像 / 测试；支持 GitHub Contents API 结构或直接 manifest JSON）。
- 机器可读清单为 [`version.json`](version.json)（版本、文件名、大小、SHA-256、发布标签、仓库与更新接口地址），各版本记录见 [`CHANGELOG.md`](CHANGELOG.md)，发布与更新检查约定见 [`docs/GITHUB_UPDATES.md`](docs/GITHUB_UPDATES.md)。
- 更新接口：`https://api.github.com/repos/Okbackv/Solstice-UNO/releases/latest`（游戏）；`https://api.github.com/repos/Okbackv/Solstice-UNO/contents/version.json?ref=main`（房主）。附件名以 `version.json` 的 `releaseAsset` 为准。

## 项目结构

```text
.
├─ Solstice UNO v1.10.1.html      单文件游戏（v1.10.0；内联 CSS / JS / SVG / Web Audio / 两首 MP3）
├─ BGM/                            两首背景音乐源 MP3（回梦小依）
├─ lan-host/
│  ├─ SolsticeLanHost v1.6.1.exe   房主程序（Windows，.NET Framework 4.x；中文 / EN / 日本語）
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

产物是 `lan-host/SolsticeLanHost v1.6.1.exe`。详细说明见 [`lan-host/README.md`](lan-host/README.md)。

## 验证摘要

- **v1.10.0 热座 QA（Edge，16 / 16 通过）**：通过真实大厅按钮开启 3 人热座并开局；验证传机遮罩锁定、手牌 DOM 清空与 `inert`、当前玩家揭示、出牌后换人自动重新盖住、摸牌 / 保留牌、UNO 待回应保持同一玩家、完整一局结束、热座胜利文案、再来一局与回大厅；单机战绩未变化。
- **v1.10.0 手柄 QA（Edge，20 / 20 通过；标准映射虚拟手柄驱动轮询）**：验证连接徽标、方向键移动焦点、A 触发焦点按钮、B 关闭弹窗、View 打开规则书、LB/RB 翻页、Start 打开设置 / 游戏菜单、左右键调节音量滑块，以及热座下 A 确认传机、方向键选牌、A 出牌、B 摸牌、X 保留所摸牌与断开后的徽标隐藏。真实实体手柄（Xbox / DualSense / Switch Pro 等）不在本次测试机上，未做实机兼容性确认。
- **v1.10.0 按键提示 QA（Edge，12 / 12 通过）**：键盘 / 手柄提示切换、设置弹窗立即刷新、大厅与牌桌上下文提示栏、抽牌堆 / 保留 / 传机按钮键帽、`drawnChoice` 保留键帽、切回键盘后 `K` 保留所摸牌与换人、传机遮罩 `Enter` 提示、变色弹窗 `1–4` 键帽。也验证切换提示不会关闭原有键盘 / 手柄 / 鼠标 / 触控输入。
- **v1.10.0 静态与回归**：HTML `<meta name="version">` 与 `APP_VERSION` 为 1.10.0；`node --check` 通过；三语 i18n 各 **464** 键且对齐；单人 AI、联机、聊天、掉线重连与更新检查路径保留，原有 21 / 21 真实中继 QA 结论作为历史回归参考。
- **v1.6.0 房主三语**：实际启动主窗口并切换到 English / 日本語，核对主窗口、状态标签、按钮、运行日志、公告窗口；通过 `SOLSTICE_UI_LANG_FILE` 使用可写偏好文件验证首次直接以日本語启动（日志也为日语）。本机沙箱禁止写入 `%APPDATA%`，因此默认偏好写入路径未在本机实际落盘验证；正常桌面环境使用 `%APPDATA%\SolsticeLanHost\ui-language.txt`，无写入权限时静默保持当前会话语言。新版本检查沿用 v1.5.1 逻辑，未改网络接口。
- **v1.10.1 更新回退 QA（Edge，4 / 4 通过）**：确认当时 API 匿名额度 `remaining=0`；模拟 Releases API 返回 HTTP 403 时，游戏真实读取 jsDelivr 的 `version.json` 并得到 `latest` 状态（未报错）；所有来源均失败时回到友好错误；主 Releases API 正常时仍优先采用其 `html_url`。全部只在点击时联网，游戏 v1.10.1 其余热座 / 手柄 / 提示逻辑未改。
- **发布后真实复查（v1.10.1，2 / 2 通过）**：发布后 API 匿名额度仍为 `remaining=0`；待 jsDelivr 分支缓存刷新后，真实检查更新显示「已是最新版本（v1.10.1）」，再强制 Releases API 返回 403 时也经 jsDelivr 得到 v1.10.1。发布流程建议调用 `https://purge.jsdelivr.net/gh/Okbackv/Solstice-UNO@main/version.json` 立即刷新分支缓存（本次已调用）。
- **v1.6.1 房主更新回退实测**：以 `SOLSTICE_UPDATE_MANIFEST_URL=http://127.0.0.1:8777/forbidden` 返回 403、`SOLSTICE_UPDATE_MANIFEST_FALLBACKS=http://127.0.0.1:8777/manifest.json` 返回临时的 `host.version=1.6.2` 启动最终 v1.6.1 GUI，点击「检查更新」后弹出「发现新版本 Solstice LAN Host v1.6.2！」——证明首个清单失败后会继续使用回退来源。未设置覆盖时，程序依次尝试 GitHub Contents API、jsDelivr CDN、raw.githubusercontent.com；在当前构建机 .NET Framework 链路上三条 HTTPS 均因本机 Schannel/网络限制失败（真实点击显示「已取消一个任务」），未能在本沙箱验证真实公网回退；该限制与 v1.5.1 以来记录的构建机 TLS 现象一致。
- **v1.6.1 构建**：`build.ps1` 重新编译成功；exe **833,536 字节**，SHA-256 `a468b85a4997a0cd96723c9ba9b32789c19e50501eb8279d0bc75ca74b2b0ba4`，FileVersion 1.6.1.0、ProductVersion `1.6.1 · 回梦小依 (BackDream)`。
- **v1.10.1 / v1.6.1 headless**：最终 v1.6.1 exe 以 `--headless` 加载最终 v1.10.1 HTML；`/` 返回 6,978,719 字节且 SHA-256 与源文件一致，`/api/config` 与 `/api/health` 的 `version` 为 1.6.1、`htmlBytes` 为 6,978,719、`htmlName` 为 `Solstice UNO v1.10.1.html`。
- **构建机说明**：本机 .NET Framework 的 OS Schannel 对 `api.github.com` 返回 `SEC_E_NO_CREDENTIALS`（同机 curl/git 亦受影响，Node / Edge 正常），房主程序的默认 HTTPS 更新检查在本机不可用；沿用受支持的环境变量 `SOLSTICE_UPDATE_MANIFEST_URL` 以本地 HTTP 清单验证更新检查的约定。正常 Windows 上默认仍走 GitHub API。
- 最终文件校验值与 [`version.json`](version.json) 一致；房主 exe 与 HTML 文件哈希见上表。

## 署名、许可与声明

- **作者 / 发布者**：回梦小依 (BackDream)。代码、文案、界面、自绘图标与背景音乐均由作者提供 / 制作；背景音乐《至日与轻摇》《轻跃至日之上》作者为回梦小依。
- **许可证**：仓库根目录的 [`LICENSE`](LICENSE) 为 **MIT License**，Copyright (c) 2026 回梦小依 (BackDream)。作者已确认：MIT 许可覆盖本仓库内的全部内容，**包括 `BGM/` 中的源 MP3、`previews/` 中的截图与由它们嵌入生成的单文件游戏**。
- 本项目是原创的非官方同人实现，与 Mattel / UNO 品牌方无关联；UNO 为其权利人的商标。
- 单机数据与设置只保存在当前浏览器本地存储；联机对局、聊天、踢人与重连令牌只在当前房间内存与房主电脑的 exe 间经局域网 TCP 中继，不落盘、不经过外部服务器；问卷链接仅在你主动点击时打开。
- 没有调用生图模型：游戏内视觉元素全部由内联 CSS、SVG、DOM 绘制；音效由 Web Audio 实时合成；背景音乐为作者提供的两首 MP3。
