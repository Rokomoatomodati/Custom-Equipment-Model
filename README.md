
# Custom Equipment Model (CEM)

## CEMとは？

CEM（Custom Equipment Model）は、Modで追加した装備品に専用の3Dモデルを設定できるフレームワークです。

従来、Modで追加した装備品は、装備してもプレイヤーキャラクターの見た目を変更することができませんでした。

CEMを使用することで、この問題を解決できます。

## CEMでできること

CEMを導入すると、以下の機能を利用できます。

- Modで追加した装備品に専用の3Dモデルを設定
- 装備品ごとにモデルを管理
- プレイヤーの装備状態に応じたモデルの表示
- オンラインマルチプレイヤーでのモデル同期
- プレイヤーごとのモデル管理

複雑なモデル管理やオンライン同期の仕組みを各Modに実装する必要はありません。

CEMにそれらの処理を任せることで、Mod作者は装備品そのものの開発に集中できます。

## 導入方法

### 必要なもの

- BepInEx
- Custom Equipment Model (CEM)

### インストール

1. CEMをダウンロードします。
2. ダウンロードしたCEMのDLLファイルをゲームの `BepInEx/plugins` フォルダに配置します。
3. ゲームを起動します。

これでCEMを利用できるようになります。

## 開発者向け情報

### CEMの使用方法

Visual StudioでModのプロジェクトを開き、CEMのDLLを参照に追加します。

その後、ソースコードに以下を記述します。

```csharp
using CEM;
```

装備品を登録する際に、以下の処理を追加することでモデルを設定できます。

```csharp
CEM.Plugin.Attach(
    new EquipmentData(
        装備品のid,
        モデルのid,
        associatedGameObject,
        装着部分,
        PlayerModelType,
        Position,
        Rotation,
        Size
    )
);
```

### EquipmentDataの各引数

| 引数 | 説明 |
|---|---|
| 装備品のid | モデルを関連付ける装備品のID |
| モデルのid | CEMで管理するモデルのID |
| associatedGameObject | 表示する3DモデルのGameObject |
| 装着部分 | モデルを装着する身体の部位（BodyType型） |
| PlayerModelType | 一人称視点または三人称視点の指定 |
| Position | モデルの位置 |
| Rotation | モデルの回転 |
| Size | モデルのサイズ |

`associatedGameObject` には、表示する3DモデルのGameObjectを指定します。

### サンプルコード

実際のCEMの使用例は、以下のExampleModを参照してください。

[ExampleMod - Class1.cs](https://github.com/Rokomoatomodati/Custom-Equipment-Model/blob/main/ExampleMod/Class1.cs)

## ライセンスと利用許可

CEMについては、クレジットを適切に記載していただければ、他のModへの組み込み・連携・利用を全面的に許可します。

ただし、CEM以外の本Modに含まれるアセットについては、作者の明示的な許可なく以下の行為を禁止します。

- 無断転載・再配布
- 無断流用・転用
- 他のModへの無断組み込み
- 改変した状態での再配布
- その他、作者の許可を得ていない一切の利用

個別に明示的な許可を得た場合は、その許可の範囲内で利用できます。

## ソースコード

GitHub:

https://github.com/Rokomoatomodati/Custom-Equipment-Model
