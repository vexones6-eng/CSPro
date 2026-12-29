# <img src="icon.png" width="48"> cspro 1.0

A small, quiet file organizer for Windows, Linux and macOS.

![cspro home screen](docs/home.png)

## Highlights
- 🎮 Game room: Steam and Epic games with Steam cover art
- 💻 Whole-computer file manager: new, copy, cut, paste, rename, delete to Recycle Bin
- 🗂️ Built-in file browser with sorting
- 🔎 Instant search across the whole library (Ctrl+K)
- 📊 Insights: space per category, largest and newest files
- 🧰 3D workshop home: a bookshelf of your folders, an arcade for games, tools for settings. Click anything to open it, drag to look around, or switch to List view
- 🎨 Five themes (Aurora, Paper, Blueprint, Arcade, Graphite) or match the system; the Windows pop-ups and tray menu follow
- 🔔 Notifications with a countdown that waits while you hover; click one to show the file
- 🧾 Undo, plus CSV export of recent activity

- 🖱️ Custom tray menu, dialogs and pickers
- 🏷️ Search by file type, filters for games, activity and folders
- ⌨️ This PC shortcuts: Backspace, F5, Ctrl+V

## Install
Download the installer for your system from the Releases page.

## What it does
- Scans every folder on all Windows drives (videos, music, pictures, documents, 3D models, archives, installers), skipping system, program, game and project folders
- Sorts every loose file on the top level of data drives (D:, E: ...), including text, HTML, logs and programs (programs stay together in Apps/Loose programs)
- Puts program and game folders from Downloads and Desktop into Apps and Games, plus shortcuts to installed ones
- "Tidy drive" gathers the folders you pick into Shelf/Folders, without deleting anything
- Opens library folders inside the app: browse subfolders, open files, or jump to the file manager
- Shows a preview first; nothing moves until you click "Apply and turn on"
- Keeps one library in a "Shelf" folder on the drive that holds the most videos (or any folder you choose)
- Sorts every loose file in Downloads and Desktop (shortcuts stay) and deletes empty folders
- Sorts videos, series, music, pictures, documents, installers and archives
- Moves new files after 5 minutes (adjustable)
- Sets identical media copies aside in "Duplicates" (never deletes them)
- Moves watched videos to "Videos/Watched"
- Keeps subtitles next to their videos and leaves installed games and code projects alone
- Logs every move and can undo the last run
- Runs silently at startup

## Build
    dotnet publish cspro.csproj -c Release

## Fonts
Bricolage Grotesque and Instrument Sans are embedded under the SIL Open Font License 1.1, see `licenses/`.

## The 3D room
The scene is `web/room.src.js` (three.js, MIT license). `web/room.js` is its bundled build and is embedded in the app, so building cspro needs no Node. After editing the source:

    npm i three@0.188.0 esbuild
    npx esbuild web/room.src.js --bundle --minify --format=iife --legal-comments=eof --outfile=web/room.js
