# Devlog 001｜Prototype 00 開発環境構築

> Status: In Progress
> PROJECT 01 / Prototype 00の開発ログ。
> ブログ記事そのものではなく、開発中に考えたこと・試したこと・結果を後から振り返れるように記録する。

---

## 今回やること

Prototype 00の実装を始めるため、Unityによる開発環境を構築する。

今回のゴールは、

**Unityをインストールし、Prototype 00用の空のプロジェクトを作成すること。**

歩数取得やゲーム実装はまだ行わない。


---

## 作業の全体像

1. Unity Hubをインストールする
2. Unity 6 LTS系をインストールする
3. Android Build Support一式を導入する
4. Unityプロジェクトを作成する

---

## 前提

技術選定の結果、Prototype 00では以下を暫定採用した。

* Unity 6系
* C#
* Android
* Health Connect
* Android固有機能との連携には必要最低限のKotlinを使用
* データはまずローカル保存

詳細な選定理由は `prototype-00-technology-selection.md` を参照。

---

## 開発環境構築の方針

### Unity Hub

Unity Editor本体やプロジェクトを管理するため、Unity Hubを使用する。

Unity HubからUnity Editorをインストールする。

---

### Unity Editor

Prototype 00では安定性を優先し、Unity 6のLTS系を利用する。

最新機能を積極的に利用することより、最初のゲームを完成させることを優先する。

---

### Android開発環境

Prototype 00では最初の対象OSをAndroidとする。

Unity Editorとあわせて、Android向けビルドに必要な環境を導入する。

* Android Build Support
* Android SDK & NDK Tools
* OpenJDK

iOSやWebGLなど、Prototype 00で使用しないBuild Supportは現時点では導入しない。

**必要になったものを、必要になった時点で追加する。**

---

## Unityプロジェクト

PROJECT 01は現時点では2D中心のゲームを想定している。

Prototype 00で必要になる主な表現も、

* 街道
* 故郷の村
* 目的地の街
* 現在地点
* 歩数・距離
* 冒険者経験
* 履歴

など。

そのため、最初は2D向けテンプレートから開始する予定。

---

## Gitリポジトリとの関係

GitHubにはすでに以下のリポジトリを作成済み。

`project-01-walking-game`

GitリポジトリとUnityプロジェクトを別階層に分けず、

```text
project-01-walking-game/
├── README.md
├── docs/
├── .gitignore
├── Assets/
├── Packages/
└── ProjectSettings/
```

のように、

**Gitリポジトリのルート = Unityプロジェクトのルート**

とする予定。

Unityプロジェクト作成時に同名フォルダを追加して二重階層にしないよう注意する。

---

## 今回はまだやらないこと

環境構築の段階では以下を行わない。

* Health Connectとの連携
* Kotlinプラグイン作成
* 歩数取得
* ゲームロジック実装
* GPS・位置情報
* 本格的なUI制作

まずUnityそのものを動かし、開発環境が正常に利用できることを確認する。

---

## 作業記録

### Unity Hub
- Unityのバージョンやプロジェクトを管理するもの

Unity公式ダウンロードページ
https://login.unity.com/ja/sign-up

1. アカウント登録
2. ダウンロード
3. インストール
- Unity Editorが自動でダウンロード、インストールされる


### Unity Editor
-  実際にゲームを作る開発環境

1. インストール
- Unity Hubの初期セットアップで提示された Unity 6.5（6000.5.7f1）を採用
- 途中でインストール許可を求める表示あり。時間がかかるから放置して散歩していたが無駄に…
- 当初はLTSを想定していたが、現在のUnityのリリース方針を確認し、6.5で問題ないと判断（公式推奨）


### Android Build Support

1. モジュール追加
- Android Build Support（OpenJDK、Android SDK & NDK Toolsを含む）
- Visual Studio Community 2026
※Unity側で動作確認済みのものを選んでくれるので、こちらを推奨
※ダウンロードが「キューに追加しました」のまま開始されなかった。一時停止 → Unity Hub再起動 → 再開でダウンロード開始
※各キューのインストール完了後も時々とまる。一時停止 → 再開 で復旧（何回か実施）
※Visual Studio Community 2026がインストール済みの状態で実施したところインストール失敗した



### Unityプロジェクト作成

1. 新しいプロジェクト
2. 使い方を学ぶを選択
3. コアを選択
4. Universal 2D（2Dゲームを作るため）


### 発生した問題

- 初回起動時、adbのネットワークアクセス許可を求められたため、今回は拒否

### その他

- 初回起動時、adbのネットワークアクセス許可を求められたため、今回は拒否
- Git管理対象の確認は次回。本Gitリポジトリにマージ予定


## 作業の全体像

1. Unity Hubをインストールする
2. Unity 6 LTS系をインストールする
3. Android Build Support一式を導入する
4. Unityプロジェクトを作成する
5. Git管理対象を確認する
6. 最初の起動確認を行う

作業中に問題や疑問が発生した場合は、その都度このログへ追記する。
