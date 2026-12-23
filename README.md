# SyntaxTint

A [BepInEx 5](https://github.com/BepInEx/BepInEx) plugin for [Message From Aliens](https://store.steampowered.com/app/1858720/Message_From_Aliens/) that gives alien words IDE-style syntax highlighting by part of speech, making sentence structure easier to read at a glance.

[简体中文](README.zh-CN.md)

![SyntaxTint dark palette, no annotations](.github/imgs/theme-dark-textless.jpg)

## Features

- Colors six word types: noun, verb, adjective, linkword, number and affix.
- Two built-in palettes: dark and light. `auto` picks one from the background brightness, or you can switch manually.
- Every color in both palettes can be changed; leave an entry empty to keep the original color.
- Optional [Mod Settings](https://github.com/sparr/messagefromaliens-mod-ModSettings) integration: every option is available in-game and applies immediately.

## Unlock Requirement

To avoid spoilers: coloring stays off until dictionary progress reveals word types. The master switch requires the key dictionary entries to be filled, and each word type unlocks on its own once its entry is filled.

Set `always color` (`always_enabled`) to `true` to bypass this check at any time.

## Palettes & Themes

Both palettes are tuned for legibility (contrast ratio ≥ 4.5:1 on their default backgrounds) and stay easy to tell apart on the game's built-in themes.

| Dark | Light |
| --- | --- |
| ![dark palette](.github/imgs/theme-dark.jpg) | ![light palette](.github/imgs/theme-light.jpg) |

| Green theme | Yellow theme | Custom blue ([CustomTheme](https://github.com/Agent-0808/MFA-Mod-CustomTheme)) |
| --- | --- | --- |
| ![green theme](.github/imgs/theme-green.jpg) | ![yellow theme](.github/imgs/theme-yellow.jpg) | ![custom blue theme](.github/imgs/theme-custom-blue.jpg) |

## Installation

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx) (tested on 5.4.23.6).
2. Place `SyntaxTint.dll` into `<game directory>/BepInEx/plugins/SyntaxTint/`.
3. Launch the game. Coloring appears once the unlock condition above is met.

Optional: install [Mod Settings](https://github.com/sparr/messagefromaliens-mod-ModSettings) to edit all options in-game.

## Configuration

On first launch the plugin creates `BepInEx/config/0808.messagefromaliens.syntaxtint.cfg`. Restart the game after editing the file manually; changes made through Mod Settings apply immediately.

- `[general] enabled`: master switch. Default `true`.
- `[general] always_enabled`: ignore the dictionary unlock requirement. Default `false`.
- `[general] palette`: `auto` (by background brightness), `dark`, or `light`. Default `auto`.
- `[colors.dark]` / `[colors.light]`: colors for `noun`, `verb`, `adj`, `linkword`, `num`, `changeword`. Color format is `RRGGBB`; leave empty to keep the original color.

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

## Building

Requires the [.NET SDK](https://dotnet.microsoft.com/download) and the game directory. Specify the game path via `-GameDir` / `-SteamLibraryDir` or a local `GamePaths.props`.

```powershell
pwsh ./scripts/build.ps1
pwsh ./scripts/deploy.ps1
```
