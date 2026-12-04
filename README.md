# BD2 Resource Selector

[插件发布页](https://bd2.qzink.me)

让《棕色尘埃 2》在同一客户端中同时使用独立客户端的立绘与动画以及谷歌版客户端的完整配音的 BepInEx 插件。

## 安装

1. 下载 [BepInEx 5.4.22（x64）](https://github.com/BepInEx/BepInEx/releases/download/v5.4.22/BepInEx_x64_5.4.22.0.zip)，解压到 `BrownDust II.exe` 所在的游戏目录。
2. 从 [Release](https://github.com/Qzincs/BD2ResourceSelector/releases) 下载最新的插件 ZIP 包，解压到同一个游戏目录。
3. 启动游戏即可自动生效。

**如果电脑中同时安装了 Google 版和独立版两个 PC 客户端，插件目录相互独立，请安装到你实际启动的那个客户端根目录中。**

## 卸载

关闭游戏，从游戏目录中删除以下插件文件夹即可恢复默认行为：

```text
BepInEx/plugins/BD2ResourceSelector
```

## 从源码构建

需要 .NET SDK 与 .NET Framework 4.7.2 Targeting Pack。

在 `BD2ResourceSelector.csproj` 同目录下创建 `Game.Local.props`，将 `GameDir` 设为 `BrownDust II.exe` 所在的目录：

```xml
<Project>
  <PropertyGroup>
    <GameDir>D:\Neowiz\Browndust2\Browndust2_10000001</GameDir>
  </PropertyGroup>
</Project>
```

运行 `dotnet build -c Release` 即可构建。构建产物位于 `bin\Release\net472`，将 DLL 文件放入 `BepInEx/plugins/BD2ResourceSelector` 即可。

## 相关插件

- **[BD2CutsceneViewer](https://github.com/Qzincs/BD2CutsceneViewer)**：搜索预览全服装技能动画，支持录制并导出 MP4。

## 免责声明

这是一个非官方的第三方插件，与《棕色尘埃 2》官方及发行商无任何关联。虽然插件仅作用于本地客户端表现、不修改任何游戏数值或网络通信，但使用第三方插件理论上仍存在违反游戏用户协议的风险，请自行评估并决定是否下载使用。
