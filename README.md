# EscapeGame ／ 戦闘と探索

横スクロールの2DアクションRPGで、パリィや空中攻撃に加え、アイテムや会話の処理を確認できる版です。Unity 2021.3.35f1 で制作しました。

## パリィが成功すると何が起きるか

1. [入力とスタミナの確認](Assets/Scripts/GardParryControllerScript.cs#L42-L68)で、動作を開始できるときに `Parry` アニメーションを再生します。
2. [攻撃を受けた瞬間](Assets/Scripts/GardParryControllerScript.cs#L90-L108)に `ParryMode` を参照し、通常ガードとパリィでスタミナの消費、効果音、カメラの揺れを変えます。
3. [成功時の演出](Assets/Scripts/GardParryControllerScript.cs#L69-L88)では時間の進み方を一時的に半分にし、攻撃してきた相手を止めます。設定時間を過ぎると相手の移動を再開します。

## 戦闘と探索のコード

- [空中からの下突き](Assets/Scripts/PlayerSkillController.cs#L62-L90)では、空中で下方向と攻撃の入力が重なると、通常移動を止めて下向きの速度を設定します。
- [所持品の管理](Assets/Scripts/ItemDatabaseController.cs#L99-L129)では、初めて拾ったアイテムにはUIを生成し、同じアイテムを拾ったときは所持数を更新します。
- [会話の分岐](Assets/Scripts/ScenarioEvent.cs#L381-L420)では、選択肢ごとに次のシナリオを設定してから、行番号と文字送りの状態を更新します。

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
