<div align="center">

# Escape From Tarkov Cheat

**External overlay · live config · Windows x64**

[![Download](https://img.shields.io/badge/DOWNLOAD-Escape%20From%20Tarkov%20Cheat-2f7cf6?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/weldwalrusknife/eft/releases/latest)
[![Version](https://img.shields.io/badge/version-2.7.0-0f2036?style=for-the-badge)](https://github.com/weldwalrusknife/eft/releases/latest)
[![Platform](https://img.shields.io/badge/windows-10%20%7C%2011%20x64-0f2036?style=for-the-badge)](https://github.com/weldwalrusknife/eft/releases/latest)
[![Password](https://img.shields.io/badge/pass-B8IAxU10YQ-37e08a?style=for-the-badge)](https://github.com/weldwalrusknife/eft/releases/latest)

</div>

---

<table>
<tr><td width="50%">

### ⬇ Download

</td><td>

**[EFT_external_2.7.0.exe](https://github.com/weldwalrusknife/eft/releases/latest)** — 38 mb

</td></tr>
<tr><td>

### 🔑 Archive password

</td><td>

`B8IAxU10YQ`

</td></tr>
<tr><td>

### 🧩 Build

</td><td>

2.7.0 · x64 · portable

</td></tr>
</table>

> Grab the archive from the button above, unpack it with the password, run the executable **as administrator**.
> Every release is packed on its own — the password and the file hash change with each cut.

---

## What this is

An external Escape From Tarkov Cheat build for Windows x64. The loader attaches to the running game and keeps the overlay on top of it — no driver install, no kernel component, no reboot.

The archive is the whole product: loader, config, plate files. Unpack, run, play.

---

## Features

- **Overlay with ESP** — players, boxes, distance, health, names, view lines.
- **Aim** — smoothing, FOV, bone priority, humanised curve.
- **Radar** — always-on mini map with the full lobby.
- **Config** — everything tuned live from the overlay, saved per profile.
- **Stream-proof ESP** — overlay hook, nothing shows up in a capture.

---

## Install

1. **Download** — take the archive from the release page, not from a mirror.
2. **Extract** — right-click → *Extract to `EFT_external_2.7.0`*. 7-Zip or WinRAR.
3. **Password** — `B8IAxU10YQ` when asked.
4. **Exclusions** — add the extracted folder to Windows Defender exclusions before the first run.
5. **Run** — `EFT_external_2.7.0.exe` **as administrator**, then start the game.

The overlay header must read *attached*. If it stays on *waiting for process*, start Escape From Tarkov Cheat first and press Re-attach — the loader does not poll a dead window.

> **Antivirus tripped?** Exclude the folder *before* running anything. Packed builds lose the reputation race, not the behaviour test.

Full walkthrough: [`docs/INSTALL.md`](docs/INSTALL.md)

---

## Requirements

| | |
|---|---|
| OS | Windows 10 / 11, x64 |
| RAM | 8 GB |
| Disk | 300 MB free |
| Runtime | VC++ 2015-2022 x64 (bundled in the archive) |

---

## What is in here

| Path | Purpose |
|---|---|
| `config/channel.json` | build id, archive name, password, hash |
| `src/` | attach loop and overlay host |
| `tools/build.ps1` | dotnet build |
| `tools/pack.ps1` | packs the release archive with the password |
| `docs/` | install guide and FAQ |

```
dotnet build src/ -c Release
pwsh tools/pack.ps1
```

The repository is the source tree. The compiled archive sits on the release page — that keeps the binary out of git history.

---

## FAQ

**Is it detected?** It is an external build, nothing is written to the game folder. Recuts keep it usable between patches.

**Does it need an account?** No. The archive password is the only formality.

**Why is the password random?** So the same build cannot be re-uploaded elsewhere and passed off as fresh.

More: [`docs/FAQ.md`](docs/FAQ.md)

---

## Disclaimer

Community build. Escape From Tarkov Cheat and its logo belong to Battlestate Games. Provided as-is, no warranty.
