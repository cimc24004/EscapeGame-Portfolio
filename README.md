# EscapeGame

中学3年から高校3年にかけて、Unity（2020.3.0f1）とC#で制作した横スクロールの2DアクションRPGです。プレイヤーは三段攻撃やガード、回避を使い分けながら、通常の敵や銃を持つボスと戦います。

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
