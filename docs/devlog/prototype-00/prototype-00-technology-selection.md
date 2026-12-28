# PROJECT 01｜技術選定

> Status: Provisional Decision
> この文書は、PROJECT 01 / Prototype 00を実装するための初期技術選定と、その理由を記録する。
> この選定はPROJECT 01全体に対する永久的な決定ではなく、Prototype 00を実際に開発・使用した結果によって再検討する。

---

## 1. 選定結果

Prototype 00では、以下の構成を採用する。

| 用途              | 採用技術              |
| --------------- | ----------------- |
| ゲームエンジン         | Unity 6系          |
| ゲームロジック         | C#                |
| 最初の対象OS         | Android           |
| 歩数取得            | Health Connect    |
| Android固有機能との連携 | Kotlin            |
| データ保存           | ローカル保存            |
| iOS             | Prototype 00では対象外 |

基本構成は以下を想定する。

```text
Unity / C#
  │
  │ 歩数取得を要求
  ▼
Android Native / Kotlin
  │
  ▼
Health Connect
  │
  ▼
Android上の歩数データ
```

ゲーム本体はUnity/C#で実装し、Android固有機能との接続が必要な部分のみKotlinを利用する。

---

## 2. 今回の技術選定で重視したこと

一般的に最も優れたゲームエンジンを選ぶことではなく、PROJECT 01とPrototype 00に適していることを重視した。

主な判断基準は以下。

1. スマートフォンの歩数を取得できること
2. Android実機で開発・検証しやすいこと
3. ゲーム開発初心者でも取り組みやすいこと
4. Prototype 00からPROJECT 01へ育てられること
5. 将来的なiOS対応を妨げないこと
6. AIを利用した実装・調査・デバッグとの相性がよいこと
7. 個人開発として無理なく利用できること

---

## 3. Unityを選んだ理由

### 3.1 ゲーム制作を担当させやすい

PROJECT 01は歩数を利用するアプリではあるが、最終的に作りたいものはゲーム。

今後、

* マップ
* キャラクター
* UI
* アニメーション
* 戦闘
* イベント
* 演出

などを追加する可能性がある。

Prototype 00だけを最短で作るのではなく、その後ゲームとして発展させることを考え、最初からゲームエンジンを利用する。

---

### 3.2 C#を利用できる

UnityではゲームロジックをC#で記述できる。

ゲーム開発固有の知識は新しく学ぶ必要があるが、汎用的なプログラミング言語を利用できるため、既存のソフトウェア開発経験を活用しやすい。

また、

* 責務分離
* インターフェース
* 外部機能の抽象化
* モック
* 永続化
* テスト可能性

といった一般的なソフトウェア設計の考え方も適用できる。

---

### 3.3 Androidネイティブ機能との連携が可能

PROJECT 01では、通常のゲームとは異なりスマートフォンの歩数データを利用する。

Android固有の機能については、Kotlinによる小さなネイティブ連携部分を作り、Unityから呼び出す構成とする。

Unityだけですべてを実装しようとせず、

**ゲームはUnity、Androidとの接続はKotlin**

と役割を分ける。

---

### 3.4 情報量と利用実績

Unityはモバイルゲーム開発で広く利用されており、公式ドキュメントだけでなく、サンプルや技術情報も比較的多い。

ゲーム開発初心者として問題に遭遇した際、調査・AIへの相談・既存事例の確認がしやすいことを重視した。

---

### 3.5 Prototype 00以降も利用できる可能性が高い

Prototype 00では、

* 歩数取得
* 距離換算
* 街道の進行
* 冒険者経験
* 履歴

程度しか実装しない。

しかしPROJECT 01では、その後よりゲームらしい要素を追加する可能性がある。

Prototype専用の技術ではなく、そのまま完成版へ育てられる可能性が高いこともUnityを選ぶ理由とする。

---

## 4. Kotlinの役割

Kotlinをゲーム本体の開発言語として採用するわけではない。

Prototype 00では、主にAndroidのHealth ConnectとUnityの間をつなぐ役割として利用する。

イメージとしては、

```text
Game Logic
    │
IStepProvider
    │
    ├── MockStepProvider
    │
    └── AndroidHealthConnectStepProvider
                │
                ▼
              Kotlin
                │
                ▼
         Health Connect
```

とする。

Unity側のゲームロジックからAndroid固有実装を直接意識しすぎない構造を目指す。

これにより、PC上での開発時には疑似歩数を返すMock実装を利用し、Android実機ではHealth Connectを利用するといった切り替えも可能にする。

---

## 5. Health Connectを利用する理由

Androidで歩数などの健康・フィットネスデータを扱う仕組みとしてHealth Connectを利用する。

Prototype 00では、

**現実で歩いた歩数を取得し、ゲーム内の旅へ反映する**

ことが最重要の技術検証となる。

GPSによる常時位置追跡は行わず、まず歩数データの取得に限定する。

---

## 6. Godotを今回は採用しなかった理由

GodotもPROJECT 01の有力候補として検討した。

主な魅力は、

* 無料・オープンソース
* 比較的軽量
* 個人開発との相性
* 2Dゲーム開発への適性
* Android向けプラグインを利用できる

など。

そのため、GodotがPROJECT 01に不向きと判断したわけではない。

今回は、

**ゲーム開発初心者
＋ Androidネイティブ連携
＋ 将来的なiOS対応
＋ AIを活用した開発**

という条件を総合し、最初の試行としてUnityの方が取り組みやすいと判断した。

またGodotでC#を利用する場合、モバイル対応について現時点で注意点があるため、Godotを採用するならGDScriptを中心に検討する可能性が高い。

その場合、

* Godot
* GDScript
* Androidネイティブ連携

を同時に学ぶ必要がある。

Prototype 00では新しく学ぶ要素を増やしすぎないことを優先し、Unityを選択した。

---

## 7. Androidネイティブのみで作らない理由

Prototype 00の機能だけを考えれば、Kotlinを利用したAndroidネイティブアプリとして実装する選択肢もある。

Health Connectとの連携だけを目的とするなら、むしろ直接的な方法でもある。

しかしPROJECT 01の目的は歩数管理アプリを作ることではなく、最終的にはゲームを作ること。

Prototype 00以降、

* ゲーム世界
* キャラクター
* 演出
* 探索
* 戦闘

などを追加する可能性を考え、ゲームエンジンを利用する方針とした。

---

## 8. iOSについて

Prototype 00ではAndroidのみを対象とする。

最初からAndroid/iOSの両方へ対応すると、ゲームそのものの検証よりプラットフォーム対応の負担が大きくなるため。

ただし将来的なiOS対応は想定する。

歩数取得部分をゲームロジックから分離し、

```text
IStepProvider
    ├── Android / Health Connect
    └── iOS / HealthKit
```

のようにプラットフォームごとの実装を切り替えられる構造を意識する。

Prototype 00ではiOS版そのものは実装しない。

---

## 9. GPS・位置情報について

Prototype 00ではGPSを利用しない。

これはPROJECT 01でGPSを利用しないと決定したわけではない。

将来、

* 新しい場所へ行ったことを検出する
* 普段とは違う道を歩いたことを反映する
* 現実の場所とゲーム世界を関連付ける

などの機能を検討する場合、位置情報が必要になる可能性がある。

その段階で、

* GPS
* バックグラウンド位置取得
* バッテリー消費
* プライバシー
* Android/iOSの仕様差
* ゲームエンジンとの連携

などを改めて調査する。

**Prototype 00で必要ない技術を、将来使うかもしれないという理由だけで現在のスコープへ入れない。**

---

## 10. データ保存について

Prototype 00ではサーバーを用意せず、端末内へのローカル保存を基本とする。

対象データは、

* 日ごとの歩数
* 推定歩行距離
* 累計値
* 街道の進行状況
* 冒険者経験

など。

Prototype 00ではアカウント同期、クラウド保存、ランキングなどを必要としないため、バックエンドサーバーは作らない。

必要になった時点で改めて検討する。

---

## 11. この選定は暫定

今回の技術選定は、

**「PROJECT 01はUnityで作る」と永久に決定するものではない。**

正確には、

**「Prototype 00を作る現時点ではUnityが最も妥当と判断したため、まずUnityで実際に作ってみる」**

という決定。

Prototype 00ではゲームそのものだけでなく、

* Unityでの開発を楽しめるか
* C#でゲームロジックを書きやすいか
* Androidとの連携に無理がないか
* 実機テストを繰り返しやすいか
* 開発を続けたいと思えるか

も確認する。

---

## 12. 再検討する条件

以下のような問題が発生した場合、Unityを含めた技術選定を再検討する。

* Unityでの開発が個人開発として重すぎる
* Androidネイティブ連携が想定以上に複雑
* 実機テストのサイクルが悪い
* 作りたいゲーム表現とUnityが合わない
* 将来必要になった機能と相性が悪い
* ライセンスや料金体系がPROJECT 01に適さなくなる
* 単純に開発していて自分に合わないと感じる

最後の項目も重要な判断材料とする。

個人開発では、機能要件を満たすことだけでなく、

**「この環境でゲームを作り続けたいと思えるか」**

も重視する。

---

## 13. 現時点の結論

Prototype 00は、

**Unity 6系 + C#**

をゲーム開発の中心とする。

Androidの歩数取得には、

**Health Connect + 必要最小限のKotlin**

を利用する。

まずこの構成で、

**「辺境の故郷から、冒険者になるため最寄りの街まで歩く」**

Prototype 00を実際に完成させる。

技術の評価は、比較表だけで終わらせない。

**実際に作り、実際に自分のスマートフォンで歩いてから判断する。**

---

## 14. 採用技術の実装結果（2026/12/28）

上記は初期選定時の方針・構想。以下は現時点の実装構成であり、上記のインターフェース案（IStepProvider等）を実装済みとみなさない。

| 項目 | 現在の構成 |
| --- | --- |
| Unity | Unity 6.5 / C# / Android |
| Android最低対応 | API 31（Android 12） |
| Java | 17 |
| Android検証環境 | Android Studio / Kotlin / Jetpack Compose |
| 検証アプリ | MyApp14 |
| ライブラリモジュール | healthconnectbridge |
| namespace | com.walkinggame.bridge |
| ライブラリcompileSdk | 36 |
| Health Connect Client | 1.1.0 |
| 実機 | Motorola moto e32(s) / Android 12 |
| 永続化 | ローカルJSON、最新＋バックアップ2世代 |

### 14.1 リポジトリと責務

- [ゲーム本体](https://github.com/K1-42/project-01-walking-game)：Unity / C#。
- [Android検証・ライブラリ](https://github.com/K1-42/project-01-walking-game-lab)：KotlinでHealth Connectとの接続を実装し、AARとして提供する。

```text
Unity / C#
  HealthConnectController
    │ Android呼び出し
    ▼
healthconnectbridge-release.aar / Kotlin
    │ 歩数取得要求
    ▼
Health Connect
    │ コールバックで結果を返す
    ▼
HealthConnectCallback → Unityメインスレッド → 日別同期・保存・画面更新
```

### 14.2 Unity側の主要ファイル

Assets/Scripts/ 配下。

| ファイル | 責務 |
| --- | --- |
| WalkingGameController.cs | 距離計算・旅の進捗表示。SetSteps(long steps)で累積歩数を反映 |
| HealthConnectController.cs | 権限確認・7日分の非同期同期・保存・画面反映 |
| HealthConnectCallback.cs | AndroidJavaProxyとSynchronizationContextでコールバックをメインスレッドへ戻す |
| SaveData.cs | SaveData・DailyStepDataの定義 |
| SaveDataManager.cs | JSON保存・読み込み・3世代管理・復旧 |
| DailyStepSynchronizer.cs | 日別差分計算と保持期間内への整理。Health Connectやファイル操作に依存しない |

### 14.3 ビルドと実機確認

Android側のAAR生成（検証リポジトリのルートで実行）：

```powershell
.\gradlew.bat :healthconnectbridge:assembleRelease
```

生成先：`healthconnectbridge/build/outputs/aar/healthconnectbridge-release.aar`  
Unityへの配置先：`Assets/Plugins/Android/healthconnectbridge-release.aar`

UnityのmainTemplate.gradleの依存関係（現行構成）：

- org.jetbrains.kotlin:kotlin-stdlib:2.2.10
- androidx.health.connect:connect-client:1.1.0
- androidx.activity:activity:1.9.3

UnityではBuildのみを行い、生成APKをADBでインストールする方針。

```powershell
adb devices
adb install -r "APKファイルのパス"
adb logcat -c
adb logcat -s Unity HealthConnectTest AndroidRuntime
```

パッケージ名：`com.DefaultCompany.WalkingGame`。

ビルドが長時間かかる場合は、プロジェクト内のLogs/Editor.logなどで進捗を確認する。以前IL2CPPのネイティブコンパイルに時間を要した。安易なキャッシュ削除は行わない。

### 14.4 テスト用ファイル

| ファイル | 用途 |
| --- | --- |
| Assets/Debug/Scripts/SaveDataTest.cs | 保存・読み込みの検証 |
| Assets/Debug/Scripts/DailyStepSyncTest.cs | 日別同期ロジックの検証 |
| Assets/Debug/Scenes/SaveDataTest.unity | 保存検証用シーン |
| Assets/Debug/Scenes/DailyStepSyncTest.unity | 日別同期検証用シーン |

テスト用ファイル名はsave_test。本番のMainシーンへ検証用GameObjectを置かず、デバッグシーンは本番ビルドに含めない方針。

### 14.5 評価

UnityとKotlinの組み合わせにより技術上の最初の目的を達成した。開発者はAndroid固有処理のAAR化を成功と評価している。ただし、依存関係の解決・非同期処理・実機確認のサイクルには苦労した。ゲーム本体の開発を優先し、必要になるまで技術選定の再検討は行わない。

詳細は[002](002-health-connect.md)、[003](003-unity-integration.md)、[005](005-save-data.md)、[006](006-daily-step-sync.md)を参照。
