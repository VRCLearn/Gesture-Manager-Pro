<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro"><img src="../Packages/com.vrclearn.gesture-manager-pro/Scripts/Editor/GestureManagerProIcon.png" width="84" alt="Gesture Manager Pro"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<a href="README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<a href="README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<a href="README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<strong>繁體中文</strong>
</p>

<h1 align="center">Gesture Manager Pro</h1>

<p align="center">
  上傳前，在 Unity 中測試 VRChat 虛擬形象的手勢、表情與動畫。
</p>

<p align="center">
  <a href="https://vrclearn.github.io/Gesture-Manager-Pro/"><img src="assets/buttons/zh-TW/vpm.svg" alt="透過 VPM 安裝"></a>
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="assets/buttons/zh-TW/download.svg" alt="下載 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-TW/upm.svg" alt="透過 Git 安裝"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/Gesture-Manager-Pro?label=version&amp;color=0062a0" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3 &nbsp; · &nbsp; Avatars SDK 3.10.x（最低 3.10.4） &nbsp; · &nbsp; 僅限編輯器
</p>

<p align="center">
  <a href="#安裝">安裝</a> &nbsp; · &nbsp; <a href="guide.zh-TW.md">使用指南</a> &nbsp; · &nbsp; <a href="../VR-SIMULATION.md">VR 設定</a> &nbsp; · &nbsp; <a href="../CHANGELOG.md">更新紀錄</a>
</p>

## 安裝

> [!IMPORTANT]
> 從原版 Gesture Manager 切換前，請先移除場景中的原版模擬器。VPM 會移除原版套件，既有元件與設定不會自動轉換。

在 VCC 或 ALCOMD3 中[新增 VPM 存放庫](https://vrclearn.github.io/Gesture-Manager-Pro/)，再為專案安裝 **Gesture Manager Pro**。

<details>
<summary>手動新增存放庫</summary>

```text
https://vrclearn.github.io/Gesture-Manager-Pro/index.json
```

</details>

使用 Git 或 UnityPackage 安裝前，請先安裝 Avatars SDK。可以從[最新版本](https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest)下載 `.unitypackage`，也可以使用下方的 Git 網址。

<a id="install-via-git"></a>

## 透過 Git 安裝

在 Unity 中選擇 **Window → Package Manager → + → Add package from git URL**，貼上下方網址並按下 **Add**。

```text
https://github.com/VRCLearn/Gesture-Manager-Pro.git?path=/Packages/com.vrclearn.gesture-manager-pro
```

## 使用方式

在 Unity 中測試 VRChat 虛擬形象的手勢與表情，檢查動畫圖層及參數，並比較處理前後的 SDK 效能評級。Gesture Manager Pro 已內建 [Gesture Manager](https://github.com/BlackStartx/VRC-Gesture-Manager) 3.9.9 模擬器。

選擇 **Tools → Gesture Manager Pro**，選取模擬器並進入播放模式。開啟 **Expressions** 測試虛擬形象選單，或在 **工具 → 遊戲模擬** 中控制移動。麥克風口型和 SteamVR 需要 Windows 版 Unity 編輯器。

## 授權與上游聲明

[GNU AGPL v3 only](../LICENSE.md) · [SDK linking permission](../LICENSING.md) · [Gesture Manager MIT](../Packages/com.vrclearn.gesture-manager-pro/ThirdParty/GestureManager/LICENSE.txt) · [Meta OVRLipSync](../Packages/com.vrclearn.gesture-manager-pro/ThirdParty/OVRLipSync/LICENSE.txt)
