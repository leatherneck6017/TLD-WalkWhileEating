# Walk While Eating

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-WalkWhileEating/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-WalkWhileEating/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-WalkWhileEating/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-WalkWhileEating/releases/latest)

<img width="960" height="540" alt="Walk While Eating" src="imgs/WalkWhileEating-thumbnail.png" />

Walk While Eating lets you keep moving while the eating and drinking progress bar runs. Vanilla locks you in place until you're done; with this mod you can keep walking and looking around while you finish your meal or your tea.

## Features

- Walk (and look around) while eating food, opening and eating canned food, and drinking water or other drinks.
- Sprinting is blocked while the bar is running, so you can't run flat out with a mouthful of beans. You can sprint again as soon as the bar finishes or you cancel it.
- Only eating and drinking are affected. Crafting, reading, first aid, repairs, fire starting and every other progress bar still hold you in place like normal.
- Anything else that freezes you in vanilla still does: cutscenes, fades, shelters, vehicles, and other menus opened on top of the bar.
- The bar still works the way it always did, including cancelling with ESC and the in-game time passing while you eat or drink.

## Requirements

- The Long Dark v2.60
- MelonLoader 0.7.2

## Installation

1. Download the latest release and extract it.
2. Copy the `WalkWhileEating` folder into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`), so it looks like this:

   ```
   TheLongDark
   └── Mods
       └── WalkWhileEating
           ├── WalkWhileEating.dll
           └── manifest.json
   ```

   MelonLoader only loads a mod in a subfolder when `manifest.json` is next to the DLL, so keep both files together.
3. Launch the game. There's nothing to configure.

## Good to know

- Your hands are still emptied while you eat or drink, the same as vanilla, and whatever you were holding comes back when the bar finishes.
- You can't crouch, open menus or use other items while the bar is up. That's vanilla behavior too.
- Watch your footing. Nothing stops you from walking off a ledge or into danger while the bar is running, so find a safe spot first.

## Credits

- Hinterland Studio for creating this amazing game
- Other TLD modders for inspiration and reference materials
- The TLD Modding Discord server for guidance, testing, and feedback
- Modding Framework and Libraries: MelonLoader, Harmony (HarmonyLib), and Il2CppInterop

## Building from Source

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/WalkWhileEating/WalkWhileEating.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll` and `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` resolve.
4. On a successful build, `BuildActions.targets` copies `WalkWhileEating.dll` and `manifest.json` into `Mods\WalkWhileEating\` automatically.

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-WalkWhileEating/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were consulted during the development of this mod as part of my learning process for exploring The Long Dark's IL2CPP APIs and troubleshooting. All code was tested and verified in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
