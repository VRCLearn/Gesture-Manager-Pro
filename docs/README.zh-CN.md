<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro"><img src="../Packages/com.vrclearn.gesture-manager-pro/Scripts/Editor/GestureManagerProIcon.png" width="84" alt="Gesture Manager Pro"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<a href="README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<a href="README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<strong>简体中文</strong>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center">Gesture Manager Pro</h1>

<p align="center">
  上传前，在 Unity 中测试 VRChat 模型的手势、表情和动画。
</p>

<p align="center">
  <a href="https://vrclearn.github.io/Gesture-Manager-Pro/"><img src="assets/buttons/zh-CN/vpm.svg" alt="通过 VPM 安装"></a>
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="assets/buttons/zh-CN/download.svg" alt="下载 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-CN/upm.svg" alt="通过 Git 安装"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/Gesture-Manager-Pro?label=version&amp;color=0062a0" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3 &nbsp; · &nbsp; Avatars SDK 3.10.x（最低 3.10.4） &nbsp; · &nbsp; 仅限编辑器
</p>

<p align="center">
  <a href="#安装">安装</a> &nbsp; · &nbsp; <a href="guide.zh-CN.md">使用指南</a> &nbsp; · &nbsp; <a href="../VR-SIMULATION.md">VR 设置</a> &nbsp; · &nbsp; <a href="../CHANGELOG.md">更新日志</a>
</p>

## 安装

> [!IMPORTANT]
> 从原版 Gesture Manager 切换前，请先移除场景中的原版模拟器。VPM 会移除原版包，已有组件和设置不会自动转换。

在 VCC 或 ALCOMD3 中[添加 VPM 仓库](https://vrclearn.github.io/Gesture-Manager-Pro/)，然后为模型项目安装 **Gesture Manager Pro**。

<details>
<summary>手动添加仓库</summary>

```text
https://vrclearn.github.io/Gesture-Manager-Pro/index.json
```

</details>

使用 Git 或 UnityPackage 安装前，请先安装 Avatars SDK。可以从[最新发行版](https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest)下载 `.unitypackage`，也可以使用下方的 Git 地址。

<a id="install-via-git"></a>

## 通过 Git 安装

在 Unity 中选择 **Window → Package Manager → + → Add package from git URL**，粘贴下方地址并点击 **Add**。

```text
https://github.com/VRCLearn/Gesture-Manager-Pro.git?path=/Packages/com.vrclearn.gesture-manager-pro
```

## 使用方法

在 Unity 中测试 VRChat 模型的手势和表情，检查动画层与参数，并对比模型处理前后的 SDK 性能评级。Gesture Manager Pro 已内置 [Gesture Manager](https://github.com/BlackStartx/VRC-Gesture-Manager) 3.9.9 模拟器。

选择 **Tools → Gesture Manager Pro**，选中模拟器并进入播放模式。打开 **Expressions** 测试模型菜单，或在 **工具 → 游戏模拟** 中控制模型移动。麦克风口型和 SteamVR 需要 Windows 版 Unity 编辑器。

## 许可与上游声明

[GNU AGPL v3 only](../LICENSE.md) · [SDK linking permission](../LICENSING.md) · [Gesture Manager MIT](../Packages/com.vrclearn.gesture-manager-pro/ThirdParty/GestureManager/LICENSE.txt) · [Meta OVRLipSync](../Packages/com.vrclearn.gesture-manager-pro/ThirdParty/OVRLipSync/LICENSE.txt)
