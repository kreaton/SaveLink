# <img src="docs/images/logo.png" width="36" alt=""> SaveLink

[![Latest release](https://img.shields.io/github/v/release/kreaton/SaveLink?label=download)](https://github.com/kreaton/SaveLink/releases/latest)
[![Release build](https://github.com/kreaton/SaveLink/actions/workflows/release.yml/badge.svg)](https://github.com/kreaton/SaveLink/actions/workflows/release.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/SaveLink?style=flat&logo=github&color=yellow)](https://github.com/kreaton/SaveLink/stargazers)

⭐ If SaveLink earns a place on your machine, [star it on GitHub](https://github.com/kreaton/SaveLink) — it's free, made by one developer, and stars are how other people find it. I'd also be grateful if you <a href="https://www.buymeacoffee.com/phejndorf"><img src="https://img.shields.io/badge/buy%20me%20a%20coffee-FFDD00?style=flat&logo=buymeacoffee&logoColor=black" alt="buy me a coffee ☕" align="top"></a> to show your appreciation.

⬇️ **[Download the installer](https://github.com/kreaton/SaveLink/releases/latest/download/SaveLink-win-Setup.exe)** · [How to install](#install)

![SaveLink: any web address as a desktop shortcut with the site's own icon](docs/images/banner.png)

**Turn any web address into a desktop shortcut that carries the site's own icon.**

Paste or drag a link into SaveLink. It finds the page's title and best icon, and makes a shortcut on your Desktop. Your favourite sites then sit on the Desktop looking like apps, instead of a row of identical browser icons.

▶️ **[Watch the video on YouTube](https://youtu.be/bnFzlCXYfUo)**

**[⬇ Download SaveLink for Windows](https://github.com/kreaton/SaveLink/releases/latest/download/SaveLink-win-Setup.exe)** (Windows 10 or 11, 64-bit)

## What it does

- **Finds the real icon.** It looks for the site's best icon, and makes a coloured letter tile if there isn't one.
- **Lets you choose the icon.** Use your own image, generate a letter tile, or go back to the website's icon. You can also save the icon as a multi-size `.ico` file.
- **Opens the way you want.** Use your default browser, a specific browser, or a clean app window with no tabs or address bar, much like a web app pinned to a phone's home screen.
- **Stays quick.** A link on the clipboard is already filled in when SaveLink starts, and you can drop links, selected text or `.url` files onto the window.
- **Respects your privacy.** There's no account, no ads and no tracking. See the [privacy policy](PRIVACY.md).

## Install

**[Download the installer](https://github.com/kreaton/SaveLink/releases/latest/download/SaveLink-win-Setup.exe)** and run it. If your PC doesn't have the .NET 10 Desktop Runtime yet, the installer adds it.

The installer isn't code-signed and not many people have downloaded it yet, so expect warnings along the way.

The [illustrated install guide](https://kreaton.github.io/WindowsApps/#install) shows each step, and also covers [other blockers](https://kreaton.github.io/WindowsApps/#blocked) such as Smart App Control, antivirus and work PCs.

**You only need to install it once: the app updates itself.** It checks for a newer version each time it starts, downloads it in the background and installs it when you close the app.

SaveLink installs just for you and adds Desktop and Start menu shortcuts. If you uninstall it, your shortcuts and saved icons stay where they are, because they're your files.

## Make a shortcut

1. Copy a link, or drag one onto the window.
2. Check the name and icon.
3. Click **Create Shortcut**.

![SaveLink with a web address filled in and the site's icon found](docs/images/shortcut.png)

Press **F1** in the app for help with every option.

| Settings | Help |
|---|---|
| ![The Settings tab: preferred browser and icon folder](docs/images/settings.png) | ![The Help tab](docs/images/help.png) |

## Choosing how a shortcut opens

| Choose | What the shortcut does |
|---|---|
| **Default browser** | Opens in whichever browser is your default when you click it. |
| **A specific browser** | Always opens in that browser, even if your default changes. |
| **App window** | Opens in its own window with its own taskbar button, and no tabs or address bar. |

App windows work with Edge, Chrome, Brave, Vivaldi and Chromium. Firefox and Opera can open links, but they don't have an app-window mode.

## Start SaveLink with a hotkey

- **Windows' own shortcut key:** right-click a Desktop shortcut to SaveLink, choose **Properties** and set **Shortcut key** (always `Ctrl+Alt` plus a key).
- **PowerToys Keyboard Manager:** this works with any key combination. Use **Remap a shortcut** with the action **Run program**, and pick `SaveLink.exe`.

## Good to know

- **Keep your saved icons.** Shortcuts point at the icon files in `Documents\SaveLink\Icons`, or the folder you chose in Settings. If you delete the files, the shortcuts lose their icons.
- **Moving shortcuts to another PC.** A copied shortcut opens fine, but it shows no icon unless its icon file is copied to the same place.
- **Uninstalling a browser.** Shortcuts tied to a specific browser or an app window stop working. Default-browser shortcuts keep working.

## For developers

SaveLink is a .NET 10 Windows Forms app. To run it from source:

```
dotnet run --project SaveLink
```

- [Building, releasing and publishing to the Microsoft Store](docs/DEVELOPMENT.md)

Bug reports and ideas are welcome in [Issues](https://github.com/kreaton/SaveLink/issues).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

SaveLink is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by Microsoft or any other rights holder. Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, font and online service the project uses, with version, licence, source and whether it was modified. It also records where the icons, images, audio and video came from and how they are licensed.
<!-- notices:end -->
