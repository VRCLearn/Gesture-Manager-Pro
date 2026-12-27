# 使用指南

[Gesture Manager Pro](README.zh-CN.md) · [VR 设置](../VR-SIMULATION.md) · [更新日志](../CHANGELOG.md)

<a id="installation"></a>

## 安装

Unity 2022.3 · Avatars SDK 3.10.x（最低 3.10.4）· 仅限编辑器

> [!IMPORTANT]
> 从原版 Gesture Manager 切换前，请先移除场景中的原版模拟器。VPM 会移除原版包，已有组件和设置不会自动转换。

在 VCC 或 ALCOMD3 中[添加 VPM 仓库](https://vrclearn.github.io/Gesture-Manager-Pro/)，然后为模型项目安装 **Gesture Manager Pro** (`com.vrclearn.gesture-manager-pro`)。

<details>
<summary>手动添加仓库</summary>

```text
https://vrclearn.github.io/Gesture-Manager-Pro/index.json
```

</details>

使用 Git 或 UnityPackage 安装前，请先安装 Avatars SDK。可以从[最新发行版](https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest)下载 `.unitypackage`，也可以使用[README 中的 Git 地址](README.zh-CN.md#install-via-git)。

## 使用方法

### 模型与菜单

在 Unity 中选择 **Tools → Gesture Manager Pro**。选中带蓝色播放气泡图标的 **GestureManagerPro**，进入播放模式。初始化模型后，打开轮盘中的 **Expressions** 测试模型菜单，或在 **选项 → 状态** 中切换 **AFK**、**IK Pose** 和 **T Pose**。这四个名称在所有语言下保留英文。

### 游戏模拟

1. 在检查器中展开 **工具 → 游戏模拟**。Windows 版编辑器默认启用 **麦克风口型**。开始前可以选择设备或关闭录音。
2. 点击 **进入游戏模拟**，在游戏视图中单击并松开按键。用 **WASD** 移动，逗号和句号转向，**Shift** 加速，**C / Z** 切换蹲姿和趴姿。启用场景碰撞并着地后可按空格跳跃。
3. **F5** 切换第三人称，滚轮调整距离，**Tab** 自由旋转镜头。**Esc** 释放鼠标。点击 **退出并恢复** 停止模拟和录音，恢复进入时的位置与朝向。

### SteamVR 和 OSC

在播放模式外打开检查器齿轮菜单，进入 **设置 → VR 设置**，启用 VR 并按提示重启 Unity。连接 SteamVR 后，在游戏模拟中选择 **VR (SteamVR)**。需要 OSC 时，先启用追踪器并设置端口，再开始模拟和校准。头部由头显控制，其他设备只能分配到身体部位。通过头显菜单退出后，下次默认选择 PC。

### 其他工具

- 在 **模型统计** 中选择模型、平台和快照，对比处理前后的 SDK 性能评级。成功构建后可查看对应平台的包体大小。
- 在 **工具 → 更多工具** 中使用 **MMD 模拟** 测试自备的 AnimationClip。选择 Android 构建目标后，**Android 着色器预览** 会用粉色标出不支持的材质。
- 在非播放模式下打开 **设置 → 关于与贡献者** 查看完整版本号。

Unity 中的移动参数可能会变化，但 VRChat 客户端替换的行走动画在编辑器中可能保持静止。请在客户端确认最终表现。
