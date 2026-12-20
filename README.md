# EscapeGame

中学3年から高校3年にかけて、Unity（2020.3.0f1）とC#で制作した横スクロールの2DアクションRPGです。プレイヤーは三段攻撃やガード、回避を使い分けながら、通常の敵や銃を持つボスと戦います。

## 開発ブランチ

ブランチ名をクリックすると、その版のコードと解説を開けます。

| ブランチ | 主な実装 | C#ファイル数 |
| --- | --- | ---: |
| [edit](https://github.com/cimc24004/EscapeGame-Portfolio/tree/edit) | パリィの判定とスロー演出、空中からの下突き、アイテム管理、会話の分岐 | 181 |
| [only-boss](https://github.com/cimc24004/EscapeGame-Portfolio/tree/only-boss) | 侍の連続斬撃、王の召喚と落雷、ボス撃破後のイベント | 117 |
| [smartphone-dev](https://github.com/cimc24004/EscapeGame-Portfolio/tree/smartphone-dev) | 仮想スティック、画面ボタンの長押し、剣士と銃使いの入力処理 | 92 |
| [pc-dev](https://github.com/cimc24004/EscapeGame-Portfolio/tree/pc-dev) | キーボード操作、三段攻撃、ガード、ノックバック | 44 |
| [master](https://github.com/cimc24004/EscapeGame-Portfolio/tree/master) | 元の既定ブランチ。銃を持つボスの行動と基本戦闘 | 44 |

公開版の [main](https://github.com/cimc24004/EscapeGame-Portfolio/tree/main) には master のコードを収録しています。master と pc-dev は、抽出したC#の内容が同じです。各ブランチには開発時の最終状態からゲーム用のコードを抜粋し、元のコミット履歴は含めていません。

## 攻撃ボタンを押してから敵がのけぞるまで

一段目の攻撃を通常の敵に当てた場合を例に、処理を順にたどれます。

| 順番 | 処理 | コードで確認できること |
| --- | --- | --- |
| 1 | [攻撃の入力](Assets/Scripts/PlayerControllerScript.cs#L141-L171) | 攻撃の進み具合とガード状態を確認し、Animatorに `Attack1`、`Attack2`、`Attack3` のいずれかを渡します。 |
| 2 | [攻撃判定の切り替え](Assets/Scripts/PlayerControllerScript.cs#L218-L255) | `Attack1PlayStart()` で一段目の判定をオンにします。`AttacksEnd()` で各段の判定をオフにし、次の攻撃を受け付けます。 |
| 3 | [命中した相手の判別](Assets/Scripts/AttackColliderEvent.cs#L50-L94) | `OnTriggerEnter2D` で接触した敵の種類を調べます。通常の敵には `EnemyStatus.Attacked()` でプレイヤーの攻撃力を渡します。 |
| 4 | [ダメージとノックバック](Assets/Scripts/EnemyStatus.cs#L43-L50) | 敵のHPを減らし、ゲージを更新します。プレイヤーの向きに合わせて `Rigidbody2D` に力を加えます。 |

## 移動とボス戦

- [プレイヤーの移動](Assets/Scripts/PlayerMoveScript.cs#L124-L161)では、ガード中は速度をゼロにします。通常移動では縦方向の速度を保ち、横方向の速度だけを入力から計算します。
- [銃を持つボス](Assets/Scripts/GunBossControllerScript.cs#L57-L88)は、プレイヤーとの距離に応じて銃を構えるか走るかを切り替えます。[発射処理](Assets/Scripts/GunBossControllerScript.cs#L153-L180)では、発射の間隔を計り、生成した弾に向きと速度を渡します。

## 収録範囲

ゲームの実装を読めるよう、C#スクリプトを抜粋しています。画像、音声、アニメーション、マップ、シーン、プレハブ、外部パッケージとそのサンプル、プロジェクト設定は収録していません。Unity上のオブジェクトやイベントとの紐付けが必要なため、このリポジトリ単体ではビルドやプレイはできません。
