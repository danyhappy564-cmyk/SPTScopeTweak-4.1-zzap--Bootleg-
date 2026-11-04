<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** pein (peinwastaken)
- **Original Repository:** SPTScopeTweak
- **Original Link:** https://github.com/peinwastaken/SPTScopeTweak
- **License:** See upstream repository
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (1 entry) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# SPT Scope Tweaks (fork)

> **Original author · Original repository**
> **pein** (`peinwastaken`) — https://github.com/peinwastaken/SPTScopeTweak
>
> This repository is a **fork** of the original above. Features are unchanged; it is only **ported to build and run on SPT 4.1**.

A plugin that adjusts a magnified scope's **eye relief** size through a multiplier in the BepInEx Configuration Manager (F12). Increasing it makes the scope's inner circle (exit pupil) appear larger while aiming, reducing the black border. Default 1.4×, range 0.1~5×.

Current baseline: **SPT 4.1**.

---

## Changes for the 4.1 port

### No source renaming was needed

4.1 distributes a deobfuscated client, but **all names used by this mod were already real names**. All 68 source identifiers were checked against the SPT 4.1 wiki's 4.0→4.1 mapping table, with **zero matches**.

| Identifier | 4.1 status |
|---|---|
| `EFT.CameraControl.OpticSight` (`Awake`, `LensRenderer`) | Absent from the mapping table; unchanged |
| `EFT.Player.OnGameSessionEnd` | Unchanged (confirmed in actual 4.1 logs) |
| Shader keywords `_Scales` / `_Shifts` / `_ShiftDirection` | Material properties, unaffected by deobfuscation |

For verification, **builds against both pre-rename (original 4.0) and post-rename (4.1-form) assemblies passed**. This mod is unaffected by the 4.0/4.1 name changes.

### Build settings were the issue

- `net472` → `netstandard2.1` (SPT 4.1 client plugin target).
- **Hardcoded `..\..\` reference paths** only resolved with the repository exactly two levels inside the SPT installation. Replaced with `SptRoot` (default `E:\SPT 4.1`, overridable through `-p:SptRoot=...` or an environment variable). Existing `SPTPath` remains a working alias.
- **BepInEx / UnityEngine were downloaded from NuGet.** `BepInEx.Core` used `nuget.bepinex.dev`, which may be unreachable depending on network access. `UnityEngine.Modules` was pinned to **2019.4.39**, while EFT 0.16 runs Unity 2022. References now use the installation's assemblies—the exact versions the game actually loads.
- `CopyToSPT` required `'$(SPTPath)' != ''`, so **a plain build installed nothing**. `SptRoot` always has a value, making deployment work by default.
- If `SptRoot` is not an SPT installation, the build fails with **one explanatory error**, rather than dozens of missing-type messages.

### Also fixed one bug

`OnGameEndedPatch` existed but **was never `Enable()`d in `Plugin.Awake`**. As a result, `OpticMaterialData` was never cleared during a session, retaining destroyed `OpticSight` objects and iterating all of them on every F12 multiplier change. Registered the patch to perform its intended cleanup.

## Building

```
dotnet build SPTScopeTweaks.csproj -c Release
dotnet build SPTScopeTweaks.csproj -c Release -p:"SptRoot=D:\내 SPT 경로"
```

Builds automatically install to `$(SptRoot)\BepInEx\plugins\SPTScopeTweaks\`.

---

## Verified / Unverified

| | Status |
|---|---|
| Need for renaming | **Checked**: all 68 identifiers compared; 0 affected |
| Builds against original 4.0 / 4.1-form assemblies | **Both passed** |
| Compilation against actual 4.1 `Assembly-CSharp.dll` | **Not possible**: this environment has no 4.1 client assembly |
| In-game verification | **Not performed** |
