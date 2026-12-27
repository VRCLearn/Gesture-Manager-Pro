# 使用指南

[Gesture Manager Pro](README.zh-TW.md) · [VR 設定](../VR-SIMULATION.md) · [更新紀錄](../CHANGELOG.md)

<a id="installation"></a>

## 安裝

Unity 2022.3 · Avatars SDK 3.10.x（最低 3.10.4）· 僅限編輯器

> [!IMPORTANT]
> 從原版 Gesture Manager 切換前，請先移除場景中的原版模擬器。VPM 會移除原版套件，既有元件與設定不會自動轉換。

在 VCC 或 ALCOMD3 中[新增 VPM 存放庫](https://vrclearn.github.io/Gesture-Manager-Pro/)，再為專案安裝 **Gesture Manager Pro** (`com.vrclearn.gesture-manager-pro`)。

<details>
<summary>手動新增存放庫</summary>

```text
https://vrclearn.github.io/Gesture-Manager-Pro/index.json
```

</details>

使用 Git 或 UnityPackage 安裝前，請先安裝 Avatars SDK。可以從[最新版本](https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest)下載 `.unitypackage`，也可以使用[README 中的 Git 網址](README.zh-TW.md#install-via-git)。

## 使用方式

### 虛擬形象與選單

在 Unity 選擇 **Tools → Gesture Manager Pro**。選取帶藍色播放氣泡圖示的 **GestureManagerPro** 並進入播放模式。初始化後，開啟圓形選單中的 **Expressions** 測試虛擬形象選單，或在 **選項 → 狀態** 切換 **AFK**、**IK Pose** 和 **T Pose**。這四個名稱在所有語言中保留英文。

### 遊戲模擬

1. 在 Inspector 展開 **工具 → 遊戲模擬**。Windows 版編輯器預設啟用 **麥克風口型**。開始前可選擇裝置或停用錄音。
2. 按下 **進入遊戲模擬**，點選遊戲視窗後放開按鍵。以 **WASD** 移動，逗號和句號轉向，**Shift** 加速，**C / Z** 切換蹲姿和趴姿。啟用場景碰撞並著地後可按空白鍵跳躍。
3. **F5** 切換第三人稱，滾輪調整距離，**Tab** 自由旋轉鏡頭。按 **Esc** 釋放滑鼠。選擇 **結束並還原** 停止模擬和錄音，還原進入時的位置與朝向。

### SteamVR 與 OSC

在播放模式外開啟 Inspector 的齒輪選單，進入 **設定 → VR 設定**，啟用 VR 並依提示重新啟動 Unity。連接 SteamVR 後，在遊戲模擬中選擇 **VR (SteamVR)**。使用 OSC 時，先啟用追蹤器並設定連接埠，再開始模擬和校正。頭部由頭戴裝置控制，其他裝置只能指派給身體部位。從頭戴裝置選單結束後，下次預設選擇 PC。

### 其他工具

- 在 **模型統計** 中選擇虛擬形象、平台和快照，比較處理前後的 SDK 效能評級。建置成功後可查看該平台的檔案大小。
- 在 **工具 → 更多工具** 中使用 **MMD 模擬** 測試自備的 AnimationClip。選擇 Android 建置目標後，**Android 著色器預覽** 會以粉紅色標示不支援的材質。
- 在播放模式外開啟 **設定 → 關於與貢獻者** 查看完整版本號。

即使 Unity 中的移動參數已改變，由 VRChat 用戶端替換的行走動畫仍可能保持靜止。請在用戶端確認最終效果。
