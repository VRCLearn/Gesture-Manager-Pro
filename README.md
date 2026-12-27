<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro"><img src="Packages/com.vrclearn.gesture-manager-pro/Scripts/Editor/GestureManagerProIcon.png" width="84" alt="Gesture Manager Pro"></a>
</p>

<p align="center">
  <a href="#features">Features</a> &nbsp; · &nbsp; <a href="#installation">Installation</a> &nbsp; · &nbsp; <a href="#usage">User guide</a> &nbsp; · &nbsp; <a href="VR-SIMULATION.md">VR setup</a> &nbsp; · &nbsp; <a href="CHANGELOG.md">Changelog</a>
</p>

<h1 align="center"><img src=".github/docs/assets/overview.svg" width="100%" alt="Gesture Manager Pro · Test VRChat avatars in Unity"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/Gesture-Manager-Pro/"><img src=".github/docs/assets/vpm.svg" alt="Install with VPM"></a>
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src=".github/docs/assets/download.svg" alt="Download .unitypackage"></a>
  <a href="#install-via-git"><img src=".github/docs/assets/git.svg" alt="Install via Git"></a>
</p>

<p align="center">Unity 2022.3 &nbsp; · &nbsp; Avatars SDK 3.10.x (min. 3.10.4) &nbsp; · &nbsp; Editor only</p>

**Gesture Manager Pro** lets you test gestures, expressions, movement and lip sync in Unity before uploading your avatar. It includes the simulator from [Gesture Manager](https://github.com/BlackStartx/VRC-Gesture-Manager) 3.9.9 and works on its own.

## Features

### Test expressions and animation layers

Open **Tools → Gesture Manager Pro**, enter Play Mode and select the emulator. Choose **Expressions** on the radial menu to try your avatar's controls. Open **Options → States** to test **AFK**, **T Pose** or **IK Pose**. Inspect parameters and animation layers as you make changes.

### Move around in Game Simulation

Open **Tools → Game Simulation** in the emulator Inspector and click **Enter Game Simulation**. Click the Game view to capture input. Walk, jump, switch to third person and orbit the camera to check how your avatar moves.

<p align="center"><img src=".github/docs/assets/controls.svg" width="100%" alt="WASD moves, Shift runs, Space jumps, F5 toggles third person and Tab enters free rotation in third person"></p>

**Microphone Lip Sync** starts enabled in Game Simulation. Choose a microphone or disable recording before you start. The analyzer requires the Windows x86_64 Editor. [SteamVR and OSC](#steamvr-and-osc) are optional.

### Compare performance before and after processing

Open **Model Statistics** beside **Enter Play Mode**. Compare PC and Mobile ratings across 31 SDK metrics. Switch between snapshots to see what changed after avatar processing, then check the bundle sizes after a successful SDK build.

### Preview MMD and Android materials

Under **Tools → Extra Tools**, try an AnimationClip in **MMD Simulation** or switch the build target to Android and use **Android Shader Preview** to spot unsupported materials. [See how both previews work](#extra-tools).

## Installation

Use **Unity 2022.3** and **VRChat Avatars SDK 3.10.x** starting at **3.10.4**. Choose one installation method per project.

> [!IMPORTANT]
> **Switching from the original Gesture Manager?** Remove its emulator GameObject from your scene before installing Pro. VPM removes the original `vrchat.blackstartx.gesture-manager` package. Existing components and settings are not converted and can leave missing scripts. Remove any original GM installation under `Assets` manually.

### VPM

[Add the VPM repository](https://vrclearn.github.io/Gesture-Manager-Pro/) to VCC or ALCOMD3, then install **Gesture Manager Pro** (`com.vrclearn.gesture-manager-pro`) in your project. VPM resolves the Avatars SDK from the official VRChat repository. To update, refresh the repository and choose **Update**.

<details>
<summary><strong>Manual VPM repository URL</strong></summary>

```text
https://vrclearn.github.io/Gesture-Manager-Pro/index.json
```

</details>

### Install via Git

Install the Avatars SDK first. In Unity's Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/Gesture-Manager-Pro/releases) to pin a version.

```text
https://github.com/VRCLearn/Gesture-Manager-Pro.git?path=/Packages/com.vrclearn.gesture-manager-pro
```

For a local checkout, choose **Add package from disk** and select [package.json](Packages/com.vrclearn.gesture-manager-pro/package.json).

<details>
<summary><strong>UnityPackage download</strong></summary>

Import the `.unitypackage` from the [latest release](https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest) into a project with the SDK installed. The files appear under `Assets/VRCLearn/GestureManagerPro`.

</details>

Git and UnityPackage installs do not apply VPM's package removal rules. Use one active simulator per avatar.

## Usage

1. Choose **Tools → Gesture Manager Pro** in Unity. Select the **GestureManagerPro** object with the blue play button in a speech bubble.
2. Enter Play Mode with the emulator selected so the Inspector can initialize your avatar.
3. Test your avatar from the radial menu or open the Inspector's **Tools** tab. The radial menu and Inspector share the same Game Simulation settings and running session.

### Game Simulation

In Play Mode, expand **Tools → Game Simulation**. Choose **PC (Keyboard and Mouse)** or **VR (SteamVR)**, review **Microphone Lip Sync**, then click **Enter Game Simulation**. The radial menu's **Tools → Game Simulation** toggle uses the same settings and session.

**Exit and Restore** returns the avatar to its entry pose and restores the motion parameters, camera selection and cursor. Pausing the Unity Editor, leaving Play Mode or disconnecting the avatar also ends the session. Collapsing the tool or changing Inspector tabs keeps it running. Only one simulation can run at a time.

### PC controls

Start in **First Person**. Click the Game view or choose **Resume Input**, then release all control keys and mouse buttons to capture the mouse. Keyboard and mouse input requires **Active Input Handling** set to **Input Manager (Old)** or **Both**, with the standard **Mouse X** and **Mouse Y** axes.

<details>
<summary><strong>Keyboard shortcuts, mouse capture and free rotation</strong></summary>

| Input | Action |
| --- | --- |
| **W / A / S / D** | Move in the focused Game or Scene view |
| **Comma / Period** | Turn left or right |
| **Shift** | Run forward or backward |
| **C / Z** | Toggle crouching or going prone |
| **Space** | Jump while grounded with **Scene Collisions** enabled |
| **Esc** | Release the Game view mouse and suspend captured input |
| **F5** | Toggle third person in the Game view |
| **Mouse wheel** | Adjust distance while third person is enabled and the mouse is captured |
| **Tab** | Orbit freely in captured third person without turning the avatar |

In free rotation, **A/D** turns the avatar and **Comma/Period** rotates the camera. A new **W/S** press aligns the avatar with the camera and resumes movement. Zooming to zero distance shows first person but keeps wheel zoom available. After disabling third person with **F5**, press **F5** again to restore the last positive distance.

In the Scene view, **Alt** and right or middle mouse navigation suspend avatar control. Release movement keys after navigating or changing focus. **Scene Camera** keeps the cursor free. Enable **Follow Avatar in Observer View** to move the observer with the avatar. Exiting removes only the translation applied by the simulation, preserving manual camera adjustments.

</details>

<details>
<summary><strong>Movement, camera behavior and animation limits</strong></summary>

- **Scene Collisions** enables gravity and jumping. If the avatar has no supporting ground, the simulator creates an invisible 100 × 100 m floor at foot height and removes it on exit. Default speeds are 2 m/s for walking and strafing and 4 m/s for running. Acceleration and deceleration are 10.5 m/s². The default jump impulse is 3 m/s.
- **First Person** uses the descriptor's View Position and hides the local avatar only while that camera renders. Other cameras can still see it. Visible first-person arms and body are unsupported. **Third Person** orbits the avatar's body axis at the descriptor's world-space eye height. Obstacles shorten the camera distance.
- For Humanoid avatars, **Head = Tracking** follows the player's view. **Head = Animation** and **Pose Avatar** preserve the authored pose. **Temporary Pose Space** captures the viewpoint without changing the descriptor. Use **Locomotion Control** separately to block movement.
- **Scene Camera** outside simulation temporarily mirrors the Scene view in the selected Game camera. Disabling it restores the original camera transform and projection. **Clickable Contacts** starts disabled with an empty tag filter and releases held contact parameters when disabled.

The VRChat client replaces [SDK locomotion proxies](https://creators.vrchat.com/avatars/#proxy-animations) at runtime. In Unity, an avatar may stay in a static pose while movement parameters change. GMP does not generate substitute walking animations. See [Game Simulation behavior and limits](.github/docs/GAME-SIMULATION-PARITY.md).

</details>

### Microphone lip sync

Select your device and adjust the gain and noise floor in **Game Simulation**. If the microphone cannot start, you can still move the avatar.

Recording follows the simulation session. Audio is not played through the speakers. Jaw motion follows the parent bone as the avatar turns. If the face mesh changes during simulation, GMP looks up the viseme blend shapes again by name. Stopping restores speech parameters and mouth state unless animation has taken control of the mouth.

### SteamVR and OSC

1. Outside Play Mode in the Windows Editor, select the emulator and open **Gear → Settings → VR Setup → Enable VR**. This installs the Unity dependencies, sets input handling to **Both** and disables automatic desktop XR startup. Save and restart Unity if prompted.
2. Connect your headset to the SteamVR desktop application. In Play Mode, select **VR (SteamVR)** under **Game Simulation**. For OSC body trackers, enable **OSC Trackers** and choose the receiving port before starting VR.
3. Enter simulation, assign body roles under **Tracker Roles** and confirm calibration. **Head** is reserved for the headset. OSC head messages align tracking space. Tracker position and rotation expire one second after receipt, even if the Editor stalls.

You can switch between PC and VR during a session without losing the avatar's position or rotation. Entering VR starts a fresh calibration. **Exit VR** in the headset restores the original entry pose and selects PC for the next session.

GMP includes controller bindings, a headset expression menu and an independent three- to eleven-point Humanoid solver. Closing a submenu through an external parameter change cancels any pending selection. See [VR setup, calibration and client differences](VR-SIMULATION.md) for hardware requirements and limitations.

### Model Statistics

Click **Model Statistics** beside **Enter Play Mode** in the emulator Inspector. Choose an avatar and platform, then select a **Processing Stage** and **Recorded Snapshot**. **All Avatars** includes runtime clones. The Editor keeps the latest 48 records across domain reloads for the current session.

<details>
<summary><strong>Capture stages, build sizes and rating labels</strong></summary>

| Stage | Capture point |
| --- | --- |
| **Before Processing** | Manual Edit Mode scan, the transition out of Edit Mode, or the original avatar at SDK build start. Earlier transition callbacks may already have changed the model during the Edit Mode transition. |
| **After Play Mode Processing** | First Editor update in Play Mode, following the same sampling timing as [Actual Performance Window](https://vpm.anatawa12.com/gists/en/docs/reference/actual-performance-window/). Includes processing completed before this callback. |
| **After SDK Processing** | Last-priority SDK preprocessing callback. A matching successful SDK build adds download and uncompressed sizes for its actual platform; other metrics exclude later SDK processing. |
| **Current Play Mode State** | Manual scan of the current running model, including simulator and other runtime changes. |

Use **Measure Before Processing** outside Play Mode or **Measure Current Play Mode State** while running. Automatic observations calculate PC and Mobile ratings for the same avatar state. Changing the platform in this window changes the rating thresholds without switching the build target or running optimizers again.

The 31 metrics use the SDK calculator. Bounds show center and extents. To see bundle sizes, build through the SDK and select **After SDK Processing** for the actual build platform. Download size comes from the bundle and uncompressed size comes from the matching build report. A missing report leaves uncompressed size unknown. A successful build does not confirm upload or measure client FPS.

Metric names and the five ranked captions follow [VRCX-0's performance translations](https://github.com/Map1en/VRCX-0/tree/421d84d86fada534f7e1e508844dbe46a7f58dee/src/localization) in all five interface languages. Simplified Chinese uses 流畅, 低负载, 中负载, 高负载 and 极高负载. Japanese uses English rank names, and Traditional Chinese follows VRCX-0's existing English rank fallback. Hover the Bounds, Contact count and Constraint depth labels for the SDK data-scope details; legacy bounds retain their original size-only data.

</details>

### Extra Tools

#### MMD Simulation

In Play Mode, stop Game Simulation, Pose Avatar or Test Animation before opening **Tools → Extra Tools → MMD Simulation**. Assign a Unity AnimationClip or leave **Animation (optional)** empty to test station behavior without a dance. Choose **Loop** and the Gesture/FX controls, then click **Enter MMD Simulation**. **Exit and Restore**, pausing or resetting the avatar restores the controlled state. GMP does not import VMD or PMX files or download motions or music. See [MMD Simulation](.github/docs/MMD-SIMULATION.md).

#### Android Shader Preview

With Android as the active build target, the preview starts enabled for a connected avatar in Play Mode. Open **Tools → Extra Tools → Android Shader Preview** to toggle **Restrict Unsupported Shaders** and inspect affected materials.

The preview uses the installed SDK's avatar shader allowlist. Pink highlights unsupported materials. Toon Standard (Outline) previews without outlines, following the documented [mobile shader behavior](https://creators.vrchat.com/platforms/android/quest-content-limitations/#shaders). Overrides apply only during rendering and preserve the source materials. The preview also covers remote clones and the animation-test avatar. It does not simulate mobile GPU lighting or the client's Safety System.

### Inspector settings

Outside Play Mode, select the emulator and open the **gear icon**. **Language** switches between English, Japanese, Korean, Traditional Chinese and Simplified Chinese. **Automatic** follows the operating system's UI language and Chinese script or region, defaulting to English for other languages.

`AFK`, `Expressions`, `IK Pose` and `T Pose` retain their English names in every language. Avatar names, user-defined expression names and parameter identifiers retain their original spelling. The interface uses system fonts. See the [font preferences](Packages/com.vrclearn.gesture-manager-pro/Resources/GestureManagerPro/EditorFontPreferences.txt).

**About and Contributors** shows the full installed version, project links and a contributor list. Names and profile links are available offline. Opening the section loads profile images on demand. Closing it cancels pending requests.

## Development and validation

Restore the Avatars SDK with VCC before opening this repository in Unity 2022.3.22f1. The [embedded package](Packages/com.vrclearn.gesture-manager-pro) separates simulation, localization, audio analysis and motion input into distinct assemblies.

The 1.5.2 candidate passed the graphics-enabled Editor and Play Mode suites on Unity 2022.3.22f1 with Avatars SDK 3.10.5. These checks use injected VR input. Physical headset behavior, microphone recognition accuracy, real avatar configurations and client parity still require manual validation.

See the [validation guide](.github/docs/VALIDATION-TOOLS.md) for local tests and Windows runner configuration. The [publishing guide](.github/docs/PUBLISHING.md) covers the VPM ZIP, UnityPackage and release workflow.

## Upstream and licenses

Gesture Manager Pro is licensed under **GNU AGPL version 3 only (`AGPL-3.0-only`)**, with an additional permission under section 7 limited to linking with Unity, the VRChat Base/Avatars SDKs and the unchanged bundled OVRLipSync native library. Covered Pro code and modifications remain subject to AGPL, including applicable source-sharing requirements. Read [LICENSING.md](LICENSING.md) for the grant, exact exception and third-party scope, and [LICENSE.md](LICENSE.md) for the complete GNU AGPL text. The manifest uses `SEE LICENSE IN LICENSING.md` to describe these terms together. Previously distributed versions retain the permissions granted with them; this change does not revoke earlier MIT grants.

The inherited simulator is based on Gesture Manager 3.9.9, commit `9eea5c1`, by BlackStartx. The original MIT copyright and permission notice is retained verbatim in [ThirdParty/GestureManager/LICENSE.txt](Packages/com.vrclearn.gesture-manager-pro/ThirdParty/GestureManager/LICENSE.txt). See [UPSTREAM.md](.github/docs/UPSTREAM.md) for the source baseline and maintenance approach.

The native analyzer is the unchanged Windows library from the official Oculus Lipsync Unity SDK 29.0.0. Its Meta SDK license, third-party notices, download provenance, and binary hash are retained in `ThirdParty/OVRLipSync`. It has been renamed to `VRCLearnOVRLipSync.dll` and its importer enables it only in the Windows x86_64 editor. The GNU AGPL and upstream MIT licenses do not cover that native library; the linking permission does not replace Meta's terms.
