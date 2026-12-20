# EscapeGame ／ スマートフォン操作

横スクロールの2DアクションRPGを画面上のスティックとボタンで操作する版です。Unity 2021.1.16f1 で制作しました。

## 同じ攻撃ボタンを剣士と銃使いで使い分ける

1. [ボタンを押したときと離したとき](Assets/ActionButtonScript.cs#L44-L75)に、剣士なら押下状態を切り替えて溜め攻撃の処理を呼びます。銃使いなら、回避中や攻撃中を除いて攻撃入力を受け付けます。
2. [剣士の長押し判定](Assets/Scripts/PlayerSwordManControllerScript.cs#L366-L437)では、押している時間を計ります。ボタンを離したときに規定時間を超えていれば、大技のオブジェクトを生成します。
3. [銃使いの武器切り替え](Assets/Scripts/PlayerGunManControllerScript.cs#L163-L209)では、銃を構えていれば射撃、素手なら打撃や蹴りを選びます。

## 回避の入力から移動まで

[回避ボタン](Assets/ActionButtonScript.cs#L99-L115)からキャラクターに `TouchEscape` を渡します。[移動処理](Assets/Scripts/PlayerMoveScript.cs#L60-L116)では、スティックの水平・垂直入力を読み、回避できる状態ならキャラクターの向きに合わせて横方向の速度を設定します。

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
