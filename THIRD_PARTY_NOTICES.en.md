# Third-party licenses and sources

[Česká verze](THIRD_PARTY_NOTICES.md)

State of the repository as of 30 December 2026.

## Code
| Component | Author / source | License | Location |
|---|---|---|---|
| OptimizedRopesAndCables (modified) | © 2024 Ali Rasheed (GogoGaga) | MIT, text in `LICENSE-OptimizedRopesAndCables.txt` | `Assets/Scripts/CableGuide.cs` |

## Tutorials
- Valem Tutorials: the series "How to Make a VR Game in Unity", https://www.youtube.com/playlist?list=PLpEoiloH-4eM15HYUXK_2a6rldDDx8FcF (accessed 30 December 2026). I followed the series to build the VR interactions, movement and hand animation; the hand models come from the package that accompanies the series.

## Models, textures, fonts
| Component | Author / source | License | Location |
|---|---|---|---|
| Hand models and animations | Meta (Oculus Sample Framework), downloaded from the package accompanying the video tutorial: https://drive.google.com/file/d/1cZn67HwxYs0z_pur8vamxQaK_BRtJp7h/view (accessed 30 December 2026) | Meta Platform Technologies SDK License, https://developers.meta.com/vr/licenses/oculussdk/ . Copyright © Meta Platform Technologies, LLC and its affiliates. All rights reserved. | `Assets/Animated Hands/` |
| SciFi Brick (2k, 16b) | AMD GPUOpen MaterialX Library, https://matlib.gpuopen.com (accessed 30 December 2026); material author not stated, material page unavailable | The license of this particular material could not be verified; the library states permissive licenses | `Assets/SciFi_Brick.mtlx`, `Assets/textures/Floor/` |
| Sci-fi Pipes 001 (MetallicSmooth assembled from the original maps) | Katsukagi, 3D TEXTURES, https://3dtextures.me/2021/09/29/sci-fi-pipes-001/ (accessed 30 December 2026) | CC0 1.0, https://creativecommons.org/publicdomain/zero/1.0/ | `Assets/textures/Pipes/` |
| Liberation Sans | © 2010 Google Corporation, © 2012 Red Hat, Inc. | SIL OFL 1.1, text in `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt` | `Assets/TextMesh Pro/Fonts/` |

## Unity
Unity Companion License (https://unity.com/legal/licenses/unity-companion-license), © Unity Technologies. The exact wording and any exceptions are in the LICENSE.md file of each package.

- XR Interaction Toolkit 3.6.1 including samples (`Assets/Samples/`)
- Universal Render Pipeline 17.6.0
- Input System 1.20.0
- OpenXR Plugin 1.18.0, Oculus XR Plugin 4.5.5, XR Plug-in Management 4.7.0
- AR Foundation 6.6.2
- TextMesh Pro (shaders and resources in `Assets/TextMesh Pro/`)
- For other packages see `Packages/manifest.json`
- Content from the Unity template (URP): `Assets/Readme.asset`, `Assets/Settings/`, `Assets/InputSystem_Actions.inputactions`

Some packages (e.g. XR Interaction Toolkit, URP, OpenXR, Oculus XR) also contain their own `Third Party Notices.md` file.

Made with Unity 6000.6.2f1.

## Content created with generative AI
| Tool | Use |
|---|---|
| Claude (Anthropic) | generating the textures in `Assets/SciFiLab/Textures/` and `Assets/textures/Wall/`, the shaders in `Assets/SciFiLab/`, editor scripts for creating materials, guidance and code samples for field lines, help with project setup, code review and fixes |
| Claude Code (Anthropic) | checking licenses and sources, edits to `THIRD_PARTY_NOTICES.md` and `README.md`, this English version, the source comment in `Assets/Scripts/AnimateHand.cs`, the "About / Licenses" pages (`Assets/Scripts/Menu.cs`, `Assets/Scripts/LicensePages.cs`, enabled in the `SampleScene` scene) |
| GitHub Copilot (GitHub) | code review and fixes |

## Own work
The models in `Assets/Structures/` (exported from an Autodesk tool) and `Assets/Arrow.obj` (Blender).
