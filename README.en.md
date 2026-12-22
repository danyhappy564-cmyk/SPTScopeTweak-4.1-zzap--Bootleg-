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

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# SPT Scope Tweaks

Adjusts the **eye relief** of magnified scopes. A higher value shrinks the black shadow around the scope picture when you aim, a lower value makes it heavier.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (4.1)](https://github.com/danyhappy564-cmyk/SPTScopeTweak-4.1-zzap--Bootleg-/releases/tag/4.1). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/SPTScopeTweak-4.1-zzap--Bootleg-/tree/refs/heads/4.1).

Original: [peinwastaken/SPTScopeTweak](https://github.com/peinwastaken/SPTScopeTweak)

## Setting (F12)

| Setting | Default | Range | Meaning |
|---|---|---|---|
| `Eye Relief Multiplier` | 1.4 | 0.1 – 5 | Multiplies the original size. 1 is the game default |

Changes apply immediately, also in raid.

- **0.5**: the edge goes dark and only the centre stays visible.
- **1.4 and up**: almost no shadow when aiming straight. The picture is also covered less when weapon sway moves your eye off the lens centre.

Only magnified scopes are affected. Red dots and holographic sights do not change.

## Install

Extract `SPTScopeTweaks-2.0.0.zip` into the SPT folder. It is a single client plugin, there is no server part.

`BepInEx/plugins/SPTScopeTweaks/SPTScopeTweaks.dll`

## Build

```
dotnet build SPTScopeTweaks.csproj -c Release
```

Creates `release/SPTScopeTweaks-<version>.zip`. No game install needed.

## License

Original by pein. See [LICENSE](LICENSE).
