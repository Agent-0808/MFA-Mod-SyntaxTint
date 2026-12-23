# SyntaxTint

为 [Message From Aliens](https://store.steampowered.com/app/1858720/Message_From_Aliens/) 提供类似 IDE 语法高亮的 [BepInEx 5](https://github.com/BepInEx/BepInEx) 插件，按词性给外星单词着色，让句子结构一目了然。

[English](README.md)

![SyntaxTint 暗色配色，无注释](.github/imgs/theme-dark-textless.jpg)

## 功能

- 为六种词性着色：名词、动词、形容词、连词、数词、助词。
- 内置暗色与亮色两套配色，`auto` 会根据背景亮度自动选择，也可以手动切换。
- 两套配色的每个词性颜色都可以修改，留空则保持原色。
- 可选联动 [Mod Settings](https://github.com/sparr/messagefromaliens-mod-ModSettings)，所有选项都可以在游戏内实时调整并立即生效。

## 解锁条件

为避免剧透，只有词典进度推进到揭示词性后着色才会生效。总开关需要相关词典词条已填写，各词性也需要对应词条已填写后才会单独解锁。

随时可以将 `always color`（`always_enabled`）设为 `true` 跳过这一检查。

## 配色与主题

两套配色都针对可读性调校（在默认背景上的对比度均 ≥ 4.5:1），在游戏内置主题下能清晰区分。

| 暗色                                   | 亮色                                    |
| ------------------------------------ | ------------------------------------- |
| ![暗色配色](.github/imgs/theme-dark.jpg) | ![亮色配色](.github/imgs/theme-light.jpg) |

| 绿色主题                                  | 黄色主题                                   | 自定义蓝色（[CustomTheme](https://github.com/Agent-0808/MFA-Mod-CustomTheme)）                             |
| ------------------------------------- | -------------------------------------- | ---------------------------------------------- |
| ![绿色主题](.github/imgs/theme-green.jpg) | ![黄色主题](.github/imgs/theme-yellow.jpg) | ![自定义蓝色主题](.github/imgs/theme-custom-blue.jpg) |

## 安装

1. 安装 [BepInEx 5](https://github.com/BepInEx/BepInEx)（在 5.4.23.6 上测试）。
2. 将 `SyntaxTint.dll` 放到 `<游戏目录>/BepInEx/plugins/SyntaxTint/`。
3. 启动游戏，满足上述解锁条件后即可看到着色效果。

可选：安装 [Mod Settings](https://github.com/sparr/messagefromaliens-mod-ModSettings) 在游戏内调整所有选项。

## 配置

首次启动后会在 `BepInEx/config/0808.messagefromaliens.syntaxtint.cfg` 生成配置文件。手动修改文件后需重启游戏；通过 Mod Settings 修改会立即生效。

- `[general] enabled`：总开关，默认 `true`。
- `[general] always_enabled`：忽略词典解锁条件，默认 `false`。
- `[general] palette`：`auto`（按背景亮度自动选择）、`dark` 或 `light`，默认 `auto`。
- `[colors.dark]` / `[colors.light]`：`noun`、`verb`、`adj`、`linkword`、`num`、`changeword` 六个词性的颜色，格式为 `RRGGBB`，留空则保持原色。

```ini
[general]
enabled = true
always_enabled = false
palette = auto

[colors.dark]
noun = 60A5FA
verb = FB7185
adj = 4ADE80
linkword = C084FC
num = 22D3EE
changeword = FBBF24
```

## 构建

需要 [.NET SDK](https://dotnet.microsoft.com/download) 和游戏目录，游戏路径可通过 `-GameDir` / `-SteamLibraryDir` 参数或本地 `GamePaths.props` 指定。

```powershell
pwsh ./scripts/build.ps1
pwsh ./scripts/deploy.ps1
```
