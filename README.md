# PROJECT 01｜Walking Game

現実の散歩や日常生活で歩いた経験が、ファンタジー世界での冒険につながるスマートフォン向けゲームの個人開発プロジェクト。

ゲームのために散歩するのではなく、散歩を楽しんだ結果としてゲームも進んでいる、という体験を目指す。

詳細：[企画コンセプト・開発方針](docs/concept.md)

最終更新日：2026/12/28

## 1. 現在の開発状況

**Prototype 00（開発中）**

Android実機で歩数の取得・同期・保存と旅への反映を確認済み。技術基盤からゲーム体験の開発へ重点を移す段階。

- Health Connectから歩数を取得し、起動時に同期する。
- 1歩を0.7mとして、10kmの街道の進捗を表示する。
- 途中地点の到達ログ、累積歩数、距離、残り距離を表示する。
- ローカルセーブと3世代管理、直近7日間の日別差分同期を実装済み。

詳細：[Prototype 00の当初計画・実装状況・評価](docs/devlog/prototype-00/prototype-00.md)

## 2. 今後の開発予定

直近の候補（順序・仕様は未確定）。

- [ ] 前回起動時の位置から今回の位置までの移動演出
- [ ] 現在地に応じた景色の変化
- [ ] 10kmで終わらない旅路と、累積距離を活かす仕組み
- [ ] 訪れた場所や出来事の記録、冒険者としての成長
- [ ] 没入感や知的好奇心を満たすゲームプレイ

未検証事項・技術的な課題は[Prototype 00の実装状況・評価](docs/devlog/prototype-00/prototype-00.md#12-実装状況と評価20261228)に記録する。必要に応じて対応し、ゲーム本体の開発を止めてまで検証を増やさない。

## 3. 技術構成

| 項目 | 採用技術 |
| --- | --- |
| ゲーム本体 | Unity 6.5 / C# |
| 対象OS | Android 12以上（minSdk 31） |
| 歩数取得 | Health Connect |
| Android連携 | Kotlin / AAR |
| 保存 | 端末内JSONファイル |
| バージョン管理 | Git / GitHub |

詳細：[技術選定・実装構成](docs/devlog/prototype-00/prototype-00-technology-selection.md)

## 4. 開発ログ

| No. | 内容 |
| --- | --- |
| 001 | [開発環境構築](docs/devlog/prototype-00/001-development-environment.md) |
| 002 | [Android・Health Connectによる歩数取得](docs/devlog/prototype-00/002-health-connect.md) |
| 003 | [Unityとの連携・ライブラリ化](docs/devlog/prototype-00/003-unity-integration.md) |
| 004 | [最初の歩きゲームと実地試験](docs/devlog/prototype-00/004-first-walking-game.md) |
| 005 | [セーブ機能](docs/devlog/prototype-00/005-save-data.md) |
| 006 | [日別歩数同期への変更](docs/devlog/prototype-00/006-daily-step-sync.md) |
| 007 | [開発全体の振り返り・AIとの共同開発](docs/devlog/prototype-00/007-retrospective.md) |

## 5. 関連リポジトリ

- [project-01-walking-game](https://github.com/K1-42/project-01-walking-game)：Unityによるゲーム本体。
- [project-01-walking-game-lab](https://github.com/K1-42/project-01-walking-game-lab)：Android側の検証・共通ライブラリ。
