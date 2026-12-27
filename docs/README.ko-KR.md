<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro"><img src="../Packages/com.vrclearn.gesture-manager-pro/Scripts/Editor/GestureManagerProIcon.png" width="84" alt="Gesture Manager Pro"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<a href="README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<strong>한국어</strong>&nbsp;·&nbsp;<a href="README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center">Gesture Manager Pro</h1>

<p align="center">
  업로드 전에 Unity에서 VRChat 아바타의 손동작, 표정, 애니메이션을 확인하세요.
</p>

<p align="center">
  <a href="https://vrclearn.github.io/Gesture-Manager-Pro/"><img src="assets/buttons/ko-KR/vpm.svg" alt="VPM으로 설치"></a>
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="assets/buttons/ko-KR/download.svg" alt=".unitypackage 다운로드"></a>
  <a href="#install-via-git"><img src="assets/buttons/ko-KR/upm.svg" alt="Git으로 설치"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/Gesture-Manager-Pro?label=version&amp;color=0062a0" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3 &nbsp; · &nbsp; Avatars SDK 3.10.x (최소 3.10.4) &nbsp; · &nbsp; 에디터 전용
</p>

<p align="center">
  <a href="#설치">설치</a> &nbsp; · &nbsp; <a href="guide.ko-KR.md">시작하기</a> &nbsp; · &nbsp; <a href="../VR-SIMULATION.md">VR 설정</a> &nbsp; · &nbsp; <a href="../CHANGELOG.md">변경 기록</a>
</p>

## 설치

> [!IMPORTANT]
> 기존 Gesture Manager에서 전환하려면 먼저 씬에서 기존 시뮬레이터를 제거하세요. VPM은 기존 패키지를 제거하며 컴포넌트와 설정은 자동으로 변환되지 않습니다.

VCC 또는 ALCOMD3에 [VPM 저장소를 추가](https://vrclearn.github.io/Gesture-Manager-Pro/)한 뒤 프로젝트에 **Gesture Manager Pro** 를 설치하세요.

<details>
<summary>저장소 수동 추가</summary>

```text
https://vrclearn.github.io/Gesture-Manager-Pro/index.json
```

</details>

Git 또는 UnityPackage로 설치하려면 먼저 Avatars SDK를 설치하세요. [최신 릴리스](https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest)에서 `.unitypackage` 를 다운로드하거나 아래 Git URL을 사용하세요.

<a id="install-via-git"></a>

## Git으로 설치

Unity에서 **Window → Package Manager → + → Add package from git URL** 을 선택하고 아래 URL을 붙여넣은 후 **Add** 를 누릅니다.

```text
https://github.com/VRCLearn/Gesture-Manager-Pro.git?path=/Packages/com.vrclearn.gesture-manager-pro
```

## 사용법

VRChat 아바타를 업로드하기 전에 Unity에서 표정과 손동작을 테스트하고 애니메이션 레이어와 파라미터를 확인하세요. 처리 전후의 SDK 성능 등급도 비교할 수 있습니다. [Gesture Manager](https://github.com/BlackStartx/VRC-Gesture-Manager) 3.9.9 시뮬레이터가 포함되어 있습니다.

**Tools → Gesture Manager Pro** 를 선택하고 시뮬레이터를 선택한 뒤 플레이 모드로 들어가세요. **Expressions** 에서 아바타 메뉴를 테스트하거나 **도구 → 게임 시뮬레이션** 에서 이동을 확인할 수 있습니다. 마이크 립싱크와 SteamVR은 Windows용 Unity 에디터에서 사용할 수 있습니다.

## 라이선스와 원본 저작권 안내

[GNU AGPL v3 only](../LICENSE.md) · [SDK linking permission](../LICENSING.md) · [Gesture Manager MIT](../Packages/com.vrclearn.gesture-manager-pro/ThirdParty/GestureManager/LICENSE.txt) · [Meta OVRLipSync](../Packages/com.vrclearn.gesture-manager-pro/ThirdParty/OVRLipSync/LICENSE.txt)
