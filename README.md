# 屏遮 · Shade

双击 **Shade.exe**，桌面上会出现一个置顶的黑色矩形。拖动中间移动，拖动四边或四角调整大小。

| 操作 | 功能 |
| --- | --- |
| 右键遮挡块或托盘图标 | 更改颜色、不透明度、恢复居中或退出 |
| Ctrl + Alt + H | 显示或隐藏遮挡块 |
| 双击托盘图标 | 快捷键被占用时也可切换显示 |
| Alt + F4 | 遮挡块获得焦点时退出 |

共享单个应用窗口时，遮挡块可能不会出现在共享画面中。分享前请先检查预览。

## 从源码编译

在安装了 .NET Framework 4.x 的 64 位 Windows 上，退出正在运行的 Shade 后，在项目目录打开 PowerShell 运行以下命令。

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe Shade.cs
(Start-Process .\Shade.exe -ArgumentList '--test' -Wait -PassThru).ExitCode
```

测试退出码为 0 表示移动及八个方向的缩放计算通过。

