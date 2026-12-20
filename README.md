# EscapeGame ／ ボス戦

横スクロールの2DアクションRPGで、ボスごとの攻撃パターンと撃破後の処理を確認できる版です。Unity 2021.1.20f1 で制作しました。

## 侍と王の攻撃パターン

- **侍** は[横方向の距離](Assets/Scripts/SamuraiBossController.cs#L115-L168)を使って接近と攻撃を切り替えます。連続斬撃では、攻撃を続ける時間と次の一撃までの間隔を別々に計ります。[斬撃の生成時](Assets/Scripts/SamuraiBossController.cs#L286-L293)に、ボスの攻撃力の2倍のダメージとノックバックの値を渡します。
- **王** は[召喚と落雷](Assets/Scripts/KingBossControllerScript.cs#L158-L196)にそれぞれタイマーを持ち、魔法の発動中には移動を止めます。召喚と落雷で異なる間隔や継続時間を設定できます。

## 撃破後のイベント

[AfterBossDeathEventScript](Assets/AfterBossDeathEventScript.cs#L12-L41) はボスのオブジェクトが消えたことを確認して `UnityEvent` を呼びます。`OnceEventRun` が有効なら、次のフレーム以降に同じ処理を繰り返さないようにします。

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

## 収録範囲

ゲームの実装を読めるよう、C#スクリプトを抜粋しています。画像、音声、アニメーション、マップ、シーン、プレハブ、外部パッケージとそのサンプル、プロジェクト設定は収録していません。Unity上のオブジェクトやイベントとの紐付けが必要なため、このリポジトリ単体ではビルドやプレイはできません。
