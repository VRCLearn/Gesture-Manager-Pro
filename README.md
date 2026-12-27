<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro"><img src="Packages/com.vrclearn.gesture-manager-pro/Scripts/Editor/GestureManagerProIcon.png" width="84" alt="Gesture Manager Pro"></a>
</p>

<p align="center">
  <strong>English</strong>&nbsp;·&nbsp;<a href="docs/README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<a href="docs/README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<a href="docs/README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="docs/README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center">Gesture Manager Pro</h1>

<p align="center">
  Test VRChat avatar gestures, expressions and animations in Unity before uploading.
</p>

<p align="center">
  <a href="https://vrclearn.github.io/Gesture-Manager-Pro/"><img src="docs/assets/buttons/en-US/vpm.svg" alt="Install with VPM"></a>
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="docs/assets/buttons/en-US/download.svg" alt="Download .unitypackage"></a>
  <a href="#install-via-git"><img src="docs/assets/buttons/en-US/upm.svg" alt="Install via Git"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/Gesture-Manager-Pro?label=version&amp;color=0062a0" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3 &nbsp; · &nbsp; Avatars SDK 3.10.x (minimum 3.10.4) &nbsp; · &nbsp; Editor only
</p>

<p align="center">
  <a href="#installation">Installation</a> &nbsp; · &nbsp; <a href="docs/guide.en-US.md">Getting started</a> &nbsp; · &nbsp; <a href="VR-SIMULATION.md">VR setup</a> &nbsp; · &nbsp; <a href="CHANGELOG.md">Changelog</a>
</p>

## Installation

> [!IMPORTANT]
> Switching from the original Gesture Manager? Remove its emulator from the scene first. VPM removes the original package without converting scene components or settings.

Add the [VPM repository](https://vrclearn.github.io/Gesture-Manager-Pro/) to VCC or ALCOMD3 and install **Gesture Manager Pro** in your avatar project.

<details>
<summary>Manual repository URL</summary>

```text
https://vrclearn.github.io/Gesture-Manager-Pro/index.json
```

</details>

For Git or UnityPackage installation, install the Avatars SDK first. Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest) or use the Git URL below.

## Install via Git

In Unity, choose **Window → Package Manager → + → Add package from git URL**, paste the URL below and select **Add**.

```text
https://github.com/VRCLearn/Gesture-Manager-Pro.git?path=/Packages/com.vrclearn.gesture-manager-pro
```

## Usage

Test VRChat avatars in Unity before uploading. Try expressions, inspect animation layers and parameters, and compare SDK performance ratings before and after processing. Gesture Manager Pro includes the [Gesture Manager](https://github.com/BlackStartx/VRC-Gesture-Manager) 3.9.9 simulator.

Choose **Tools → Gesture Manager Pro**, select the emulator and enter Play Mode. Open **Expressions** to test the avatar menu or **Tools → Game Simulation** to move around. Microphone lip sync and SteamVR require the Windows Editor.

## Upstream and licenses

Gesture Manager Pro is licensed under **GNU AGPL version 3 only (`AGPL-3.0-only`)**, with an additional permission under section 7 limited to linking with Unity, the VRChat Base/Avatars SDKs and the unchanged bundled OVRLipSync native library. Covered Pro code and modifications remain subject to AGPL, including applicable source-sharing requirements. Read [LICENSING.md](LICENSING.md) for the grant, exact exception and third-party scope, and [LICENSE.md](LICENSE.md) for the complete GNU AGPL text. The manifest uses `SEE LICENSE IN LICENSING.md` to describe these terms together. Previously distributed versions retain the permissions granted with them; this change does not revoke earlier MIT grants.

The inherited simulator is based on Gesture Manager 3.9.9, commit `9eea5c1`, by BlackStartx. The original MIT copyright and permission notice is retained verbatim in [ThirdParty/GestureManager/LICENSE.txt](Packages/com.vrclearn.gesture-manager-pro/ThirdParty/GestureManager/LICENSE.txt). See [UPSTREAM.md](.github/docs/UPSTREAM.md) for the source baseline and maintenance approach.

The native analyzer is the unchanged Windows library from the official Oculus Lipsync Unity SDK 29.0.0. Its Meta SDK license, third-party notices, download provenance, and binary hash are retained in `ThirdParty/OVRLipSync`. It has been renamed to `VRCLearnOVRLipSync.dll` and its importer enables it only in the Windows x86_64 editor. The GNU AGPL and upstream MIT licenses do not cover that native library; the linking permission does not replace Meta's terms.
