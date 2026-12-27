<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro"><img src="assets/icon.png" width="84" alt="Gesture Manager Pro"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<strong>日本語</strong>&nbsp;·&nbsp;<a href="README.ko-KR.md">한국어</a>&nbsp;·&nbsp;<a href="README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center">Gesture Manager Pro</h1>

<p align="center">
  アップロード前に Unity で VRChat アバターのジェスチャー、表情、アニメーションを確認できます。
</p>

<p align="center">
  <a href="https://vrclearn.github.io/Gesture-Manager-Pro/"><img src="assets/buttons/ja-JP/vpm.svg" alt="VPM でインストール"></a>
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="assets/buttons/ja-JP/download.svg" alt=".unitypackage をダウンロード"></a>
  <a href="#install-via-git"><img src="assets/buttons/ja-JP/upm.svg" alt="Git でインストール"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/Gesture-Manager-Pro?label=version&amp;color=0062a0" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3 &nbsp; · &nbsp; <a href="guide.ja-JP.md#installation">インストール</a> &nbsp; · &nbsp; <a href="guide.ja-JP.md">はじめに</a>
</p>

<p align="center">
  Avatars SDK 3.10.x（3.10.4 以降） &nbsp; · &nbsp; エディター専用 &nbsp; · &nbsp; <a href="../VR-SIMULATION.md">VR 設定</a> &nbsp; · &nbsp; <a href="../CHANGELOG.md">変更履歴</a>
</p>

> [!IMPORTANT]
> オリジナルの Gesture Manager から移行する場合は、先にシーンから元のシミュレーターを削除してください。VPM は元のパッケージを削除しますが、コンポーネントや設定は引き継がれません。

<a id="install-via-git"></a>

## Git でインストール

Unity で **Window → Package Manager → + → Add package from git URL** を選び、次の URL を貼り付けて **Add** を押します。

```text
https://github.com/VRCLearn/Gesture-Manager-Pro.git?path=/Packages/com.vrclearn.gesture-manager-pro
```

## 使い方

VRChat アバターをアップロードする前に、Unity で表情やジェスチャーを試し、アニメーションレイヤーとパラメーターを確認できます。処理前後の SDK パフォーマンス評価も比較できます。[Gesture Manager](https://github.com/BlackStartx/VRC-Gesture-Manager) 3.9.9 のシミュレーターを内蔵しています。

**Tools → Gesture Manager Pro** を選び、シミュレーターを選択して再生モードに入ります。**Expressions** でアバターのメニューを試し、**ツール → ゲームシミュレーション** で移動を確認できます。マイクのリップシンクと SteamVR には Windows 版 Unity エディターが必要です。

## ライセンスと原作者の表記

[GNU AGPL v3 only](../LICENSE.md) · [SDK linking permission](../LICENSING.md) · [Gesture Manager MIT](../Packages/com.vrclearn.gesture-manager-pro/ThirdParty/GestureManager/LICENSE.txt) · [Meta OVRLipSync](../Packages/com.vrclearn.gesture-manager-pro/ThirdParty/OVRLipSync/LICENSE.txt)
