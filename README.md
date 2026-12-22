<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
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

## 변경 이력

전체 변경 이력 2개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# SPT Scope Tweaks

배율 스코프의 **아이릴리프**(눈과 렌즈 사이 여유)를 조절하는 모드입니다. 값을 올리면 조준했을 때 스코프 둘레의 검은 그늘이 줄고, 내리면 그늘이 짙어집니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(4.1)](https://github.com/danyhappy564-cmyk/SPTScopeTweak-4.1-zzap--Bootleg-/releases/tag/4.1)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/SPTScopeTweak-4.1-zzap--Bootleg-/tree/refs/heads/4.1)에 있습니다.

원작: [peinwastaken/SPTScopeTweak](https://github.com/peinwastaken/SPTScopeTweak)

## 설정 (F12)

| 항목 | 기본 | 범위 | 뜻 |
|---|---|---|---|
| `Eye Relief Multiplier` | 1.4 | 0.1 ~ 5 | 원래 크기에 곱하는 값. 1이면 게임 기본 |

레이드 중에 바꿔도 바로 적용됩니다.

- **0.5**: 가장자리가 짙게 어두워져 가운데만 보입니다.
- **1.4 이상**: 똑바로 조준하면 그늘이 거의 없습니다. 총이 흔들려 눈이 렌즈 중심에서 벗어날 때도 화면이 덜 가려집니다.

배율이 있는 스코프에만 듣습니다. 도트와 홀로그램 조준기는 바뀌지 않습니다.

## 설치

`SPTScopeTweaks-2.0.0.zip`을 SPT 폴더에 풉니다. 클라 모드 하나뿐이고 서버 쪽은 없습니다.

`BepInEx/plugins/SPTScopeTweaks/SPTScopeTweaks.dll`

## 빌드

```
dotnet build SPTScopeTweaks.csproj -c Release
```

`release/SPTScopeTweaks-<버전>.zip`이 만들어집니다. 게임 설치 없이 빌드됩니다.

## 라이선스

원작 pein. [LICENSE](LICENSE) 참고.
