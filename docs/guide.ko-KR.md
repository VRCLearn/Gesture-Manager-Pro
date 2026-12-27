# 시작하기

[Gesture Manager Pro](README.ko-KR.md) · [VR 설정](../VR-SIMULATION.md) · [변경 기록](../CHANGELOG.md)

<a id="installation"></a>

## 설치

Unity 2022.3 · Avatars SDK 3.10.x (최소 3.10.4) · 에디터 전용

> [!IMPORTANT]
> 기존 Gesture Manager에서 전환하려면 먼저 씬에서 기존 시뮬레이터를 제거하세요. VPM은 기존 패키지를 제거하며 컴포넌트와 설정은 자동으로 변환되지 않습니다.

VCC 또는 ALCOMD3에 [VPM 저장소를 추가](https://vrclearn.github.io/Gesture-Manager-Pro/)한 뒤 프로젝트에 **Gesture Manager Pro** (`com.vrclearn.gesture-manager-pro`)를 설치하세요.

<details>
<summary>저장소 수동 추가</summary>

```text
https://vrclearn.github.io/Gesture-Manager-Pro/index.json
```

</details>

Git 또는 UnityPackage로 설치하려면 먼저 Avatars SDK를 설치하세요. [최신 릴리스](https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest)에서 `.unitypackage` 를 다운로드하거나 [README의 Git URL](README.ko-KR.md#install-via-git)을 사용하세요.

## 사용법

### 아바타와 메뉴

Unity에서 **Tools → Gesture Manager Pro** 를 선택하세요. 파란색 재생 버튼이 있는 말풍선 아이콘으로 표시된 **GestureManagerPro** 를 선택하고 플레이 모드에 들어가세요. 초기화가 끝나면 원형 메뉴의 **Expressions** 에서 아바타 메뉴를 테스트할 수 있습니다. **옵션 → 상태** 에서는 **AFK**, **IK Pose**, **T Pose** 를 전환합니다. 이 네 항목은 모든 언어에서 영어로 표시됩니다.

### 게임 시뮬레이션

1. 인스펙터에서 **도구 → 게임 시뮬레이션** 을 여세요. Windows 에디터에서는 **마이크 립싱크** 가 기본으로 켜져 있습니다. 시작하기 전에 장치를 선택하거나 녹음을 끄세요.
2. **게임 시뮬레이션 시작** 을 누르고 게임 뷰를 클릭한 다음 키에서 손을 떼세요. **WASD** 로 이동하고 쉼표와 마침표로 회전합니다. **Shift** 로 달리고 **C / Z** 로 앉기와 엎드리기를 전환합니다. 씬 충돌이 켜져 있고 지면에 닿아 있을 때 스페이스바로 점프합니다.
3. **F5** 로 3인칭 시점을 전환하고 휠로 거리를 조정합니다. **Tab** 으로 카메라를 자유롭게 회전하고 **Esc** 로 마우스를 해제합니다. **종료 및 복원** 을 누르면 녹음이 중지되고 원래 위치와 방향으로 돌아갑니다.

### SteamVR 및 OSC

플레이 모드 밖에서 인스펙터의 톱니바퀴를 눌러 **설정 → VR 설정** 으로 이동합니다. VR을 활성화하고 안내가 나오면 Unity를 다시 시작하세요. SteamVR에 연결한 뒤 게임 시뮬레이션에서 **VR (SteamVR)** 을 선택합니다. OSC를 사용하려면 시작 전에 트래커를 켜고 포트를 설정하세요. 머리는 헤드셋 전용입니다. 나머지 신체 부위를 할당한 뒤 보정하세요. 헤드셋 메뉴에서 종료하면 다음 실행 시 PC가 선택됩니다.

### 추가 도구

- **모델 통계** 에서 아바타, 플랫폼, 스냅샷을 선택해 처리 전후의 SDK 등급을 비교하세요. 빌드에 성공하면 해당 플랫폼의 번들 크기도 확인할 수 있습니다.
- **도구 → 추가 도구** 에서 **MMD 시뮬레이션** 으로 직접 준비한 AnimationClip을 테스트하세요. 빌드 대상을 Android로 바꾸면 **Android 셰이더 미리 보기** 에서 지원되지 않는 머티리얼이 분홍색으로 표시됩니다.
- 플레이 모드 밖에서 **설정 → 정보 및 기여자** 를 열면 패치 번호를 포함한 버전을 볼 수 있습니다.

VRChat 클라이언트가 교체하는 걷기 애니메이션은 이동 파라미터가 바뀌어도 Unity에서 정지해 보일 수 있습니다. 최종 동작은 클라이언트에서 확인하세요.
