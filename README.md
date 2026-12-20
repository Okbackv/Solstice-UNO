# Solstice UNO · 至日优诺

白色与浅蓝为主色的 UNO 游戏。**单文件、零外部依赖、可离线游玩**：完整规则、1–3 位 AI 对手、三语界面、7 页图解规则书、自动存档、可局域网联机的多人模式（等待房间、聊天、掉线重连等待）、内置更新公告与两首内嵌循环播放的背景音乐。

作者 / 发布者：**回梦小依 (BackDream)**  
当前版本：游戏 **v1.9.1** · 房主程序 **v1.5.1**（2026-12-20）

仓库地址：**https://github.com/Okbackv/Solstice-UNO** · [Releases](https://github.com/Okbackv/Solstice-UNO/releases)

![Solstice UNO 大厅](previews/lobby.png)

## 立即开始

- **单机 / AI 对战**：下载或克隆本仓库后，用现代浏览器（Edge / Chrome / Firefox / Safari）直接打开 `Solstice UNO v1.9.1.html` 即可；无需安装、无需联网，也可以把这一份 HTML 单独发给朋友离线玩。
- **局域网多人（Windows）**：运行 `lan-host/SolsticeLanHost v1.5.1.exe` → 点「导入游戏文件…」选择 `Solstice UNO v1.9.1.html` → 启动服务（默认端口 8765）→ 打开房主页面；朋友们用浏览器打开窗口显示的局域网地址并加入房间。
- **GitHub Release（推荐发布方式）**：在 [Releases](https://github.com/Okbackv/Solstice-UNO/releases) 中下载 v1.9.1 附件。GitHub 会把附件名里的空格规范为点号，所以 Release 里实际文件名是 `Solstice.UNO.v1.9.1.html` 与 `SolsticeLanHost.v1.5.1.exe`（仓库内路径仍为带空格的 `Solstice UNO v1.9.1.html` / `lan-host/SolsticeLanHost v1.5.1.exe`，内容相同）。
- 当前发布文件的完整校验值见 [`version.json`](version.json) 与 [`CHANGELOG.md`](CHANGELOG.md)。

| 游戏文件 | 大小 | SHA-256 |
| --- | --- | --- |
| `Solstice UNO v1.9.1.html` | 6,928,058 字节 | `866f30e6b25d44dff621bab36c1e872ee97366c6cbadc6b79ced7bc62567a01c` |
| `lan-host/SolsticeLanHost v1.5.1.exe` | 807,424 字节 | `ede7e4abe4decabeea18868802079d5b832ae63e43404618d27d4c566f27d165` |

> 房主 exe 是用 Windows 自带 .NET Framework 4.x 的 `csc.exe` 本地编译的小工具，没有购买商业代码签名证书，SmartScreen 可能提示未知发布者；可用源码与 `lan-host/build.ps1` 自行重编译。

## 功能亮点

- **UNO 规则**：数字牌、+2 / +4、跳过、反转、变色牌，UNO 喊牌与待回应、复核惩罚；思考限时（联机真人：出牌 / 补牌选择 30 秒，选色 12 秒）。
- **单机多人桌**：1–3 位 AI（宽容的 / 正常的 / 犀利的），速战或俱乐部积分赛；自动存档、连胜与最佳连胜统计。
- **三语界面**：简体中文 / English / 日本語，可在设置中切换。
- **局域网联机**：房主浏览器为权威端，房主 exe 原样发送 HTML 并中继 WebSocket 消息；最多 4 人桌，空位 AI 补齐；等待房间与局内聊天；房主可踢出等待中的客人。
- **掉线重连等待**：房主可选 5（默认）/ 10 / 15 / 20 秒。客人短暂断线时保留座位、手牌与重连令牌，自动带令牌重连；局内等待时轮次、选色、UNO 待回应与 AI 行动计时暂停，重连成功后从剩余时间继续；超过等待时间才由 AI 接管。该保护针对客人端短暂断网；房主关闭 / 离开仍会结束房间。
- **结算后回等待房间**：多人对局结束后点「回到等待房间」，保留房间、座位与聊天，直接准备下一局；也可用「离开房间」回大厅。单机结算仍为「回到大厅」。
- **背景音乐与署名**：左下角显示两行彩色渐变字——`BGM: 至日与轻摇` / `AUTHOR: 回梦小依`（牌桌为 `BGM: 轻跃至日之上`）；两首 MP3 完整内嵌，不依赖外部文件或网络。
- **更新公告与检查更新**：顶栏扩音器按钮，三语公告弹窗，当前版本未读小红点；公告底部可手动「检查更新」，有新版本时显示「前往下载」。房主 exe 主窗口左下角也有「更新公告」窗口，右上角可手动「检查更新」。
- **界面与无障碍**：桌面 / 手机适配、键盘操作、读屏标签、减弱动画偏好、自绘 SVG 图标。

## 问卷调查

更新公告弹窗底部常驻一份**问卷调查**链接（房主 exe 的公告弹窗底部也有同一份）：

**https://v.wjx.cn/vm/YYHQQ9v.aspx**

- 入口在游戏内「更新公告」列表下方与房主程序公告窗口底部，始终可见。
- 只有点击链接时才在新窗口 / 默认浏览器打开问卷；游戏与 exe 本身不会自动加载该网址或上传任何游戏数据。
- 欢迎反馈玩法、界面、联机体验或任何建议。

## 界面预览

| 牌桌 | 规则书 |
| --- | --- |
| ![牌桌](previews/game.png) | ![规则书](previews/rulebook.png) |
| 独立设置界面 | 结算 |
| ![设置](previews/settings.png) | ![结算](previews/result.png) |

| 局域网等待房间（掉线重连等待 5 / 10 / 15 / 20 秒、房间聊天） | 房主主窗口预览（v1.5.0 实际窗口，IP 已脱敏） |
| --- | --- |
| ![局域网等待房间](previews/lan.png) | ![Solstice LAN Host](previews/lan-host.png) |

| 更新公告（v1.9.0 版式；v1.9.1 新增检查更新栏） | 等待掉线重连（计时暂停示例） |
| --- | --- |
| ![更新公告](previews/news.png) | ![重连等待](previews/reconnect.png) |

| 房主程序「更新公告」弹窗（v1.5.1，右上角检查更新） | 牌桌聊天 |
| --- | --- |
| ![房主公告弹窗](previews/lan-host-news.png) | ![牌桌聊天](previews/chat.png) |

| 手机大厅（390×844 视口） | 手机牌桌（390×844 视口） |
| --- | --- |
| <img src="previews/mobile-lobby.png" width="250" alt="手机大厅"> | <img src="previews/mobile-game.png" width="250" alt="手机牌桌"> |

> 预览由最终 v1.9.0 / v1.5.0 界面生成；v1.9.1 / v1.5.1 的逻辑与当前更新公告均已分别重新验证并刷新公告预览，其余截图的版本徽标仍为 v1.9.0 / v1.5.0。更新公告预览里的「发现新版本 v1.9.2」是用演示响应截取的检查更新成功状态示意；当前真实版本以 Releases / `version.json` 为准。联机预览里的玩家名、聊天与地址是演示样本。房主窗口截图中的真实局域网 IP 已脱敏绘制为 `127.0.0.1`。

## 局域网玩法速览

1. 同一 Wi-Fi / 局域网内的房主电脑运行 `lan-host/SolsticeLanHost v1.5.1.exe` 并导入当前 HTML；可在窗口左下角打开「更新公告」。
2. 房主打开自己的局域网页面并「创建房间（我是房主）」；把窗口显示的网页地址给朋友；朋友打开后「加入房间」。
3. 等待房间可设本桌人数（2–4 人）、掉线重连等待（5 / 10 / 15 / 20 秒）、聊天、房主踢人；准备好后「开始对局」，空位由 AI 补齐。
4. 结算后可「回到等待房间」开下一局；房主离开 / 结束联机时房间关闭。
5. 连接地址占位示例为 `ws://127.0.0.1:8080/ws`（只是回环示例；实际连接请直接打开房主窗口里的网页地址，或粘贴房主窗口「复制 WS 地址」给出的地址）。

更详细的房主程序说明、命令行、版本校验与排错见 [`lan-host/README.md`](lan-host/README.md)。

## 检查更新

v1.9.1 游戏与 v1.5.1 房主程序都已内置**手动检查更新**：

- **游戏**：在「更新公告」底部点「检查更新」→ 请求 GitHub Releases API 的 `releases/latest` → 用 `tag_name` 与本地 `APP_VERSION` 按数字段比较。已是最新会显示「已是最新版本（v…）」；有新版本会显示「发现新版本 v…」与「前往下载」按钮，点击在新窗口打开 GitHub Releases 页面。只在你点击时联网；离线或请求失败时提示稍后再试，内置公告照常可看。
- **房主程序**：在「更新公告」右上角点「检查更新」→ 通过 GitHub Contents API 读取仓库 `main` 分支的 `version.json`（自动解码 base64）→ 比较 `host.version` 与程序版本。已是最新 / 发现新版 / 暂时无法检查都会弹窗提示；发现新版可选择打开 Releases 页面。不自动下载、安装或执行任何文件。
- 房主程序支持环境变量 `SOLSTICE_UPDATE_MANIFEST_URL` 指向自定义清单 URL（镜像 / 测试；支持 GitHub Contents API 结构或直接 manifest JSON）。
- 机器可读清单为 [`version.json`](version.json)（版本、文件名、大小、SHA-256、发布标签、仓库与更新接口地址），各版本记录见 [`CHANGELOG.md`](CHANGELOG.md)，发布与更新检查约定见 [`docs/GITHUB_UPDATES.md`](docs/GITHUB_UPDATES.md)。
- 更新接口：`https://api.github.com/repos/Okbackv/Solstice-UNO/releases/latest`（游戏）；`https://api.github.com/repos/Okbackv/Solstice-UNO/contents/version.json?ref=main`（房主）。附件名以 `version.json` 的 `releaseAsset` 为准。

## 项目结构

```text
.
├─ Solstice UNO v1.9.1.html       单文件游戏（内联 CSS / JS / SVG / Web Audio / 两首 MP3）
├─ BGM/                            两首背景音乐源 MP3（回梦小依）
├─ lan-host/
│  ├─ SolsticeLanHost v1.5.1.exe   房主程序（Windows，.NET Framework 4.x）
│  ├─ README.md                   使用、版本校验与排错
│  ├─ build.ps1                   用系统 csc.exe 重编译
│  ├─ assets/solstice-icon.ico    自绘图标
│  ├─ tools/IconGen.cs            图标生成器
│  └─ src/
│     ├─ LanServer.cs             HTTP / WebSocket / 房间中继 / resumeToken 透传
│     └─ Program.cs               WinForms 界面、文件名检测、更新公告 / 检查更新窗口、命令行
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

产物是 `lan-host/SolsticeLanHost v1.5.1.exe`。详细说明见 [`lan-host/README.md`](lan-host/README.md)。

## 验证摘要

- v1.9.1 更新检查：游戏在 Edge 中真实请求 `api.github.com` 公开 Releases 接口，验证了「发现新版本 + 前往下载」与「已是最新版本」；离线异常时回退为友好错误提示，内置公告仍可阅读。房主程序用本地清单测试了「已是最新」「发现新版本」「请求失败」三条路径（因构建机 .NET Framework 的 OS TLS 凭据异常，默认 HTTPS 直连在本机不可用，改用受支持的环境变量清单验证；正常 Windows 上默认仍走 GitHub API）。
- v1.5.1 exe 以 headless 加载 v1.9.1 HTML：根路径返回字节与源文件逐字节一致；`/api/config` 与 `/api/health` 的 `version` 为 `1.5.1`、`htmlName` 为 `Solstice UNO v1.9.1.html`。HTML 三语各 **420** 个 i18n 键且对齐、`node --check` 通过。
- v1.9.0 真实中继双客户端 QA **21 / 21 项通过**（回归保留）：真实 exe WebSocket 中继覆盖等待房间 / 局内掉线重连、计时冻结与顺延、超时 AI 接管、结算回等待房间与二次开局。v1.9.1 / v1.5.1 未改这些路径。
- 最终文件校验值与 [`version.json`](version.json) 一致；房主 exe 与 HTML 文件哈希见上表。

## 署名、许可与声明

- **作者 / 发布者**：回梦小依 (BackDream)。代码、文案、界面、自绘图标与背景音乐均由作者提供 / 制作；背景音乐《至日与轻摇》《轻跃至日之上》作者为回梦小依。
- **许可证**：仓库根目录的 [`LICENSE`](LICENSE) 为 **MIT License**，Copyright (c) 2026 回梦小依 (BackDream)。作者已确认：MIT 许可覆盖本仓库内的全部内容，**包括 `BGM/` 中的源 MP3、`previews/` 中的截图与由它们嵌入生成的单文件游戏**。
- 本项目是原创的非官方同人实现，与 Mattel / UNO 品牌方无关联；UNO 为其权利人的商标。
- 单机数据与设置只保存在当前浏览器本地存储；联机对局、聊天、踢人与重连令牌只在当前房间内存与房主电脑的 exe 间经局域网 TCP 中继，不落盘、不经过外部服务器；问卷链接仅在你主动点击时打开。
- 没有调用生图模型：游戏内视觉元素全部由内联 CSS、SVG、DOM 绘制；音效由 Web Audio 实时合成；背景音乐为作者提供的两首 MP3。
