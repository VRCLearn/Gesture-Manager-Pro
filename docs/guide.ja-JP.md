# はじめに

[Gesture Manager Pro](README.ja-JP.md) · [VR 設定](../VR-SIMULATION.md) · [変更履歴](../CHANGELOG.md)

<a id="installation"></a>

## インストール

Unity 2022.3 · Avatars SDK 3.10.x（3.10.4 以降）· エディター専用

> [!IMPORTANT]
> オリジナルの Gesture Manager から移行する場合は、先にシーンから元のシミュレーターを削除してください。VPM は元のパッケージを削除しますが、コンポーネントや設定は引き継がれません。

VCC または ALCOMD3 に [VPM リポジトリを追加](https://vrclearn.github.io/Gesture-Manager-Pro/)し、プロジェクトに **Gesture Manager Pro** (`com.vrclearn.gesture-manager-pro`)をインストールします。

<details>
<summary>リポジトリを手動で追加</summary>

```text
https://vrclearn.github.io/Gesture-Manager-Pro/index.json
```

</details>

Git または UnityPackage を使う場合は、先に Avatars SDK をインストールしてください。[最新リリース](https://github.com/VRCLearn/Gesture-Manager-Pro/releases/latest)から `.unitypackage` をダウンロードするか、[README の Git URL](README.ja-JP.md#install-via-git) を使用します。

## 使い方

### アバターとメニュー

Unity で **Tools → Gesture Manager Pro** を選びます。青い再生ボタンの付いた吹き出しが目印の **GestureManagerPro** を選択し、再生モードに入ります。初期化後、ラジアルメニューの **Expressions** でアバターのメニューを試せます。**オプション → 状態** では **AFK**、**IK Pose**、**T Pose** を切り替えられます。この 4 項目はどの言語でも英語表記です。

### ゲームシミュレーション

1. インスペクターで **ツール → ゲームシミュレーション** を開きます。Windows 版では **マイクのリップシンク** が初期状態で有効です。開始前にマイクを選択するか、録音を無効にしてください。
2. **ゲームシミュレーションを開始** を押し、ゲームビューをクリックしてキーを離します。**WASD** で移動、カンマとピリオドで旋回、**Shift** で走り、**C / Z** でしゃがみと伏せを切り替えます。衝突判定が有効で接地しているときはスペースキーでジャンプできます。
3. **F5** で三人称に切り替え、ホイールで距離を調整します。**Tab** でカメラを自由に回し、**Esc** でマウスを解放します。**終了して元に戻す** を押すと、録音が止まり、開始時の位置と向きに戻ります。

### SteamVR と OSC

再生モードの外でインスペクターの歯車から **設定 → VR 設定** を開き、VR を有効にします。指示があれば Unity を再起動します。SteamVR に接続後、ゲームシミュレーションで **VR (SteamVR)** を選びます。OSC を使う場合は、開始前にトラッカーを有効にしてポートを設定します。頭部はヘッドセット専用です。ほかの部位を割り当ててキャリブレーションを行います。ヘッドセットから終了すると次回は PC が選択されます。

### その他のツール

- **モデル統計** でアバター、プラットフォーム、スナップショットを選び、処理前後の SDK 評価を比較します。ビルド成功後に対象プラットフォームのサイズを確認できます。
- **ツール → その他のツール** の **MMD シミュレーション** で手持ちの AnimationClip を試せます。ビルド先を Android にすると、**Android シェーダープレビュー** で非対応のマテリアルがピンク色になります。
- 再生モードの外で **設定 → 概要と貢献者** を開くと、パッチ番号を含むバージョンが表示されます。

VRChat クライアントが置き換える歩行アニメーションは、Unity で移動パラメーターが変化しても静止したままの場合があります。最終的な動作はクライアントで確認してください。
