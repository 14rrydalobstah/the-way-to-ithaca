# 归航 · 开发入口

双击「试玩归航.cmd」编译并启动刺鳍兽海战。双击「打开编辑器.cmd」进入 Godot，F5 运行。关闭游戏窗口即可退出。
本机依赖相邻的 ../.tools 目录。不要单独把工程发给玩家。首次导出 Windows 发行包前需要匹配的 .NET 导出模板。

## 工程约定
Godot 4.8 .NET，SDK 10.0.405。请通过 env.cmd 建立进程环境。编辑器启动参数使用英语和线程限制，绕开本机默认导入崩溃。游戏文本为中文。
Core 是纯 C# 规则库，Game 是 Godot 工程，Tests 是独立测试。命令提示符中运行 call env.cmd，再运行 dotnet run --project Tests。
当前可进行单场刺鳍兽海战。选骰后点击招式，贴船时用组合选骰凑足 11 点发动重击。海面来自原型 prototype/art/aegean.png。

