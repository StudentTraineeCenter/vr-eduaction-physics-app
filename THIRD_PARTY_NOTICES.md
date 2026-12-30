# Licence a zdroje třetích stran

[English version](THIRD_PARTY_NOTICES.en.md)

Stav repozitáře k 30. 12. 2026.

## Kód
| Součást | Autor / zdroj | Licence | Umístění |
|---|---|---|---|
| OptimizedRopesAndCables (upraveno) | © 2024 Ali Rasheed (GogoGaga) | MIT, text v `LICENSE-OptimizedRopesAndCables.txt` | `Assets/Scripts/CableGuide.cs` |

## Návody
- Valem Tutorials: série „How to Make a VR Game in Unity“, https://www.youtube.com/playlist?list=PLpEoiloH-4eM15HYUXK_2a6rldDDx8FcF (cit. 30. 12. 2026). Podle série jsem stavěl VR interakce, pohyb a animaci rukou; z balíčku k sérii pocházejí modely rukou.

## Modely, textury, fonty
| Součást | Autor / zdroj | Licence | Umístění |
|---|---|---|---|
| Modely a animace rukou | Meta (Oculus Sample Framework), staženo z balíčku k videotutoriálu: https://drive.google.com/file/d/1cZn67HwxYs0z_pur8vamxQaK_BRtJp7h/view (cit. 30. 12. 2026) | Meta Platform Technologies SDK License, https://developers.meta.com/vr/licenses/oculussdk/ . Copyright © Meta Platform Technologies, LLC and its affiliates. All rights reserved. | `Assets/Animated Hands/` |
| SciFi Brick (2k, 16b) | AMD GPUOpen MaterialX Library, https://matlib.gpuopen.com (cit. 30. 12. 2026); autor materiálu neuveden, stránka materiálu nedostupná | Licenci konkrétního materiálu se nepodařilo ověřit; knihovna uvádí permisivní licence | `Assets/SciFi_Brick.mtlx`, `Assets/textures/Floor/` |
| Sci-fi Pipes 001 (MetallicSmooth složena z původních map) | Katsukagi, 3D TEXTURES, https://3dtextures.me/2021/09/29/sci-fi-pipes-001/ (cit. 30. 12. 2026) | CC0 1.0, https://creativecommons.org/publicdomain/zero/1.0/ | `Assets/textures/Pipes/` |
| Liberation Sans | © 2010 Google Corporation, © 2012 Red Hat, Inc. | SIL OFL 1.1, text v `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt` | `Assets/TextMesh Pro/Fonts/` |

## Unity
Licence Unity Companion License (https://unity.com/legal/licenses/unity-companion-license), © Unity Technologies. Přesné znění a případné výjimky jsou v souboru LICENSE.md každého balíčku.

- XR Interaction Toolkit 3.6.1 včetně ukázek (`Assets/Samples/`)
- Universal Render Pipeline 17.6.0
- Input System 1.20.0
- OpenXR Plugin 1.18.0, Oculus XR Plugin 4.5.5, XR Plug-in Management 4.7.0
- AR Foundation 6.6.2
- TextMesh Pro (shadery a zdroje v `Assets/TextMesh Pro/`)
- Ostatní balíčky viz `Packages/manifest.json`
- Obsah ze šablony Unity (URP): `Assets/Readme.asset`, `Assets/Settings/`, `Assets/InputSystem_Actions.inputactions`

Některé balíčky (např. XR Interaction Toolkit, URP, OpenXR, Oculus XR) obsahují i vlastní soubor `Third Party Notices.md`.

Vytvořeno v Unity 6000.6.2f1.

## Obsah vytvořený pomocí generativní AI
| Nástroj | Použití |
|---|---|
| Claude (Anthropic) | generování textur `Assets/SciFiLab/Textures/` a `Assets/textures/Wall/`, shaderů v `Assets/SciFiLab/`, editorových skriptů pro tvorbu materiálů, návody a ukázky kódu k siločárám, pomoc s nastavením projektu, revize a opravy kódu |
| Claude Code (Anthropic) | kontrola licencí a zdrojů, úpravy `THIRD_PARTY_NOTICES.md` a `README.md`, anglická verze `THIRD_PARTY_NOTICES.en.md`, komentář se zdrojem v `Assets/Scripts/AnimateHand.cs`, stránky „O aplikaci / Licence“ (`Assets/Scripts/Menu.cs`, `Assets/Scripts/LicensePages.cs`, zapnutí ve scéně `SampleScene`) |
| GitHub Copilot (GitHub) | revize a opravy kódu |

## Vlastní tvorba
Modely `Assets/Structures/` (export z Autodesk nástroje) a `Assets/Arrow.obj` (Blender).
