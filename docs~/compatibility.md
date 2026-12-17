# 出力の互換性

[README.md に戻る](../README.md)

名前はビルド対象のアバター（ゲームオブジェクト）につけられた名前がそのまま利用されます。

ビルド時に非表示のゲームオブジェクトが存在する場合はそのノードがなかったものとして扱われます。またそのノードの子孫が存在する場合も同様に扱われます。

## Spring Bone の変換

> [!NOTE]
> VRC PhysBone が登場する前に使われていた [Dynamic Bone](https://assetstore.unity.com/packages/tools/animation/dynamic-bone-16743) からの変換には対応していません

VRC PhysBone については VRM Spring Bone のジョイントに変換されます。ただし Immobile および Limit については VRM Spring Bone に直接対応する仕様が存在しないため、`(Experimental) Enable Spring Bone Limit` を無効にしている場合に限り「動きにくくする措置」として以下で計算されます。

* Limit の場合は角度を 180 で割り、その係数を以って乗算
  * 0 の場合は Stiffness と DragForce を無効化
* Immobile の場合は条件分岐により変化
  * 「Immobile Type が `World (Experimental)` かつ Immobile が 1.0 であること」に該当する場合
    * スプリングボーンのセンターにヒューマノイドの Hips ボーンを設定する形で擬似的に実装
  * 該当しない場合は Stiffness と DragForce に 1:1 の割合で加算
    * Limit がある場合は先の係数を以って乗算

1.5.1 から `Integration Type` の種別に応じて変換式が変化するようになりました。また `Ignore Transforms` を考慮するようになりました。

* Simplified の場合
  * stiffness が `pull + spring` で計算
  * drag が `1.0 - pull` で計算、0.0 から 1.0 の間に補正
* Advanced の場合
  * stiffness が `stiffness` の値をそのまま利用で計算
  * drag が `pull` の値をそのまま利用で計算

VRM Spring Bone と VRC PhysBone は計算方法が異なるため結果は同一になりません。また VRM Spring Bone の仕様に存在しない以下の項目には変換に対応していません。

* `Endpoint Position`
* `Grab & Pose`

> [!TIP]
> 枝分かれが生成される場合スプリングボーン名に `.${番号}` が末尾に付与されます。番号は 1 からはじまり、たとえばスプリングボーン名が `SB` で 2 つ存在する場合は `SB.1` と `SB.2` になります。

VRC PhysBone の子孫に枝分かれが存在する場合は `Multi-Child Type` に基づき以下の対応が行われます。

* `Ignore`
  * 分岐元が含まれないそれぞれ独立した VRM Spring Bone のジョイント集合が作られます [^1]
* `First`
  * 分岐元が含まれる VRM Spring Bone のジョイント集合として作られます
  * VRM の仕様では分岐が含まれる Spring Bone の動作は [未定義で実装依存](https://github.com/vrm-c/vrm-specification/blob/master/specification/VRMC_springBone-1.0/README.ja.md#%E5%88%86%E5%B2%90%E3%81%99%E3%82%8B-springchain-%E6%9C%AA%E5%AE%9A%E7%BE%A9) のため動作の一貫性が取れない可能性があります
* `Average`
  * 同等の実装ができないため First と同じ扱いで処理します

VRC PhysBone のコライダーは以下の三種類に対応しています。

* `Capsule` (カプセル)
* `Plain` (平面)
* `Sphere` (球)

`Inside Bounds` が有効もしくは `Plain` の場合は [VRMC_springBone_extended_collider](https://github.com/vrm-c/vrm-specification/blob/master/specification/VRMC_springBone_extended_collider-1.0/README.ja.md) 拡張に対応しているアプリケーションが必要となります。対応していないアプリケーションを利用した場合は前者が存在しないものとして、後者の場合は半径 10km の巨大スフィアコライダーを設定する形でそれぞれ処理されます。

`(Experimental) Enable Spring Bone Limit Extension` を有効にしている場合は VRC PhysBone の角度制限を [VRMC_springBone_limit](https://github.com/vrm-c/vrm-specification/pull/496) に移植します。VRC PhysBone の角度制限のうち以下の種別に対応しており、ほぼ同じ形で移植されます。

* `Angle`
  * `Cone` として移植
* `Hinge`
  * `Hinge` そのまま
* `Polar`
  * `Spherical` として移植
  * `Max Angle` を Pitch に、`Max Yaw` を Yaw にコピー

`VRMC_springBone_limit` 未対応のアプリケーションで読み込まれた場合は単にスプリングボーンに対する角度制限が行われません。

## Constraint の変換

Constraint または VRC Constraint が使われている場合は VRM Constraint に変換されます。またその場合は以下の三種類に対応しています。[^2] 変換元に複数の Constraint または VRC Constraint が存在する場合は最初のひとつのみが変換されます。[^3]

* `AimConstraint`
  * VRM の仕様上 X/Y/Z の単一方向ベクトルのみに制約されるため、例えば斜め方向の場合変換できません
  * またアップベクトル設定の変換に対応していません
* `RotationConstraint`
* `ParentConstraint`
  * ソースノードが存在しない場合のみ
  * VRM Constraint の仕様の整合性のため専用のノードが追加され、それを参照先として利用します。

いずれも複数ソースノードを持つものについては VRM Constraint の仕様上対応できないため、最初のソースノードのみ利用されます。

`RotationConstraint` は `Freeze Rotation Axes` の結果によって変換先が変わります（✅ はチェックあり、❌ はチェックなしを意味します）

|X軸|Y軸|Z軸|変換先|
|---|---|---|---|
|✅|✅|✅|`RotationConstraint`|
|✅|❌|❌|`RollConstraint` (X軸)|
|❌|✅|❌|`RollConstraint` (Y軸)|
|❌|❌|✅|`RollConstraint` (Z軸)|
|✅|✅|❌|（変換しない）|
|❌|✅|✅|（変換しない）|
|❌|❌|❌|（変換しない）|

Unity Constraint での `Constraint Settings` および VRC Constraint での `Freeze Rotation Axes` **以外の** `Constraint Settings` と `Advanced Settings` の設定の変換は VRM に仕様に対応する機能が存在しないため対応していません。

スプリングボーンと同様に VRM Constraint と Unity/VRC Constraint は計算方法が異なるため結果は同一になりません。

## 材質（マテリアル）の変換

> [!IMPORTANT]
> MToon の仕様上 lilToon の見た目と同じように再現出来ない場合があります。特にラメ、宝石、屈折、ファーは直接対応する項目がないため正しく変換できません

lilToon シェーダが使われている場合は MToon 互換設定に変換します（MToon 未対応の環境のために `KHR_materials_unlit` を付与するため、未対応の環境でも同一ではないものの近い見た目になります）。その場合は以下の処理を行います。

* lilToon の MToon 変換と基本的に同じ方法で再設定
* 以下のテクスチャがある場合は焼き込みした上で再設定
  * メイン
  * アルファマスク
    * `MToon Options` の `Enable Baking Alpha Mask Texture` が有効の時のみ
  * 影
  * リム
    * `MToon Options` の `Enable Rim` が有効かつ乗算モードの時のみ
  * マットキャップ
    * `MToon Options` の `Enable MatCap` が有効かつ加算モードの時のみ
  * アウトライン
    * `MToon Options` の `Enable Outline` が有効の時のみ

`Enable MatCap` が有効かつ `Enable Rim` が **無効** の場合（有効の場合はリムの設定を優先するため行わない）は MToon のマットキャップの計算がリムライトに依存している都合上、以下の追加設定が行われます。

* リムライトの係数を 1.0 に設定
* リムライトの乗算テクスチャにマットキャップのマスクテクスチャを割り当て

1.4.0 以降で追加された `Enable PBR Compatible Conversion` が有効の場合は lilToon の光沢設定が次の設定を全て満たす（PBR こと物理ベースレンダリングを適用する）場合は lilToon から PBR を持たない MToon としてではなく PBR を規格レベルで持つ glTF の材質として可能な限り再現するように適用するようにします

> [!WARNING]
> lilToon の PBR と glTF の PBR は実装仕様上異なるため、lilToon が持つ PBR が glTF の PBR に全て再現されるわけではないのでご注意ください

* 「反射」が有効
* 「光沢のタイプ」が「リアル」
* 「合成モード」が「加算」

VRoid Studio の XAvatar 形式経由での VRChat アバター向けに VRM 1.0 用の MToon シェーダが使われている場合は変換ではなくパラメータを直接コピーする形で対応します。VRM 0.x 用の MToon シェーダには対応しません。

VRM 1.0 用の MToon または lilToon 以外のシェーダが使われている場合は MToon の変換は行われず、glTF 準拠の最低限の設定で変換します。

### lilToon -> MToon 変換における既知の制約

* メインカラーの 2nd/3rd の UV Mode に UV0 **以外** を指定している場合はテクスチャの焼き込みが行われません [^4]

## 材質（マテリアル）の切り替え

材質（マテリアル）の切り替えについては [lilycalInventory](https://lilxyzw.github.io/lilycalInventory/) と [Modular Avatar](https://modular-avatar.nadena.dev) のコンポーネント設定に対応しており、両方設定している場合は両方とも適用されます。いずれの場合も公式の glTF 拡張である [KHR_materials_variants](https://github.com/KhronosGroup/glTF/tree/main/extensions/2.0/Khronos/KHR_materials_variants) に変換します。

> [!WARNING]
> 切り替えに必要なマテリアル数及びテクスチャ数が増加する関係でその分出力される VRM のファイルサイズが大きくなるため、切り替えが不要であればコンポーネント設定の `glTF Extension Options` 内にある `Enable KHR_materials_variants` を無効にしてください。また `KHR_materials_variants` に対応しているかどうかは読み込み先アプリケーションに依存します

### lilycalInventory を利用している場合

lilycalInventory の [LI CostumeChanger](https://lilxyzw.github.io/lilycalInventory/ja/docs/components/costumechanger.html) コンポーネントのうち「マテリアルの置き換え」を使っている場合に適用されます。

* 名前は「メニュー・パラメーター名」とコスチューム側の「メニュー名」を利用
  * 「メニューの親フォルダ」が設定されている場合はその名前を再帰的にたどります
    * 「コスチューム」にある方と両方設定されている場合は「コスチューム」の方が優先されます
    * 「メニューのオーバーライド」は使用されません
    * 親フォルダがひとつでも無効化されている場合はスキップされます
  * `${メニューの親フォルダ名}/${メニュー・パラメーター名}/${メニュー名}` の法則で名前が設定されます
    * メニューの親フォルダ名は親フォルダの数だけ `/` が追加されます
  * 例えば「メニューの親フォルダ」の設定なしで「メニュー・パラメーター名」が「衣装」で「メニュー名」が「派生」の場合は `衣装/派生` になります
* 「メッシュ」と「置き換え先」は VRM に対応するものと直接マッピング
  * 置き換え先が `None` の場合は元のマテリアルを参照します
* それ以外の項目は全て無視される

> [!NOTE]
> [LI AutoDresser](https://lilxyzw.github.io/lilycalInventory/ja/docs/components/autodresser.html) コンポーネントは内部的に LI CostumeChanger に変換されますが、こちらは NDMF VRM Exporter としてサポート対象外です

`LI CostumeChanger` がもつ機能であるオブジェクトのオンオフ、材質のプロパティ操作、アニメーション再生、ブレンドシェイプの切り替えその他諸々には対応していません。それらが設定されている場合でも全て無視されます。

LI CostumeChanger コンポーネントをを無効化すると生成されなくなります。

### Modular Avatar を利用している場合

以下の条件を **全て** 満たしている時に変換されます。もし全て満たしているにもかかわらず変換されていない場合は非対応条件に当てはまってないかと Unity の Console 画面を確認してください。

* Modular Avatar 1.13 以上がインストールされていること
  * これは Modular Avatar 1.13 に導入された API に依存しているためです
* [Material Setter](https://modular-avatar.nadena.dev/dev/ja/docs/reference/reaction/material-setter) または [Material Swap](https://modular-avatar.nadena.dev/dev/ja/docs/reference/reaction/material-swap) コンポーネントを利用していること
* [Menu Installer](https://modular-avatar.nadena.dev/dev/ja/docs/reference/menu-installer) と [Menu Item](https://modular-avatar.nadena.dev/dev/ja/docs/reference/menu-item) が両方とも有効かつ同じコンポーネント内に設定されていること
* Menu Item コンポーネントに Material Setter または Material Swap コンポーネントが紐づけられていること
  * サブメニューに対応していますが、2階層以上のネストされたサブメニューには対応していません

名前はサブメニューが設定されている場合に lilycalInventory と同じよう `/` で区切られます。

Menu Installer または Menu Item コンポーネントを無効化することで生成されなくなります。

## アニメーションの変換

> [!NOTE]
> VRM Animation は変換元アバター以外の別の VRM アバターにも原理的には適用できますが、各アバターの体型及びボーンの位置や想定される回転量の差異から必ずしも全ての VRM アバターが期待通りに再生できるとは限りません。基本的には変換元アバター専用のアニメーションとして扱うのが無難です

[VRM Animation](https://vrm.dev/vrma/) 形式への変換は以下の仕様に基づいて行われます。変換元アバターは NDMF Console 経由で `VRM 1.0 (NDMF VRM Exporter)` を選択して出力する際に使われるデータと同一のものが利用されます

* `Export` ボタンによってのみ行われ、ビルドや NDMF Console のタイミングでは行われない
* 出力時はフォルダ指定により指定されたフォルダに全ての変換対象のアニメーションが書き出される
  * Animation Clip のファイル名に拡張子 `.vrma` を付与する形で書き出し
  * 指定されたフォルダになんらかのファイルまたはフォルダが含まれても事前に警告を行いません
* `VRMC_vrm_animation` のメタデータに変換元の Animation Clip のファイル名と GUID が含まれる
* 変換元アバターのヒューマノイドにマッピングされているノードのみ書き出される
  * それ以外の無関係のノードは出力段階でフィルタリングされ、書き出し前に除去されます
  * ノード名は変換元アバターの元のノード名が使用されます
* 変換元アバターのメッシュとマテリアルはアニメーションに一切含まれない
* 表情のアニメーションは含まれない

[^1]: 1.0.5 以前は枝分かれに考慮されていなかったため、枝分かれも繋がったひとつのスプリングボーンとして出力されていました
[^2]: Position Constraint (実質的に Parent Constraint も同様) は未対応ですが <https://github.com/vrm-c/vrm-specification/issues/468> で要望があがっています
[^3]: VRM Constraint が glTF のノードの拡張として実装されており、ひとつのノード（＝ゲームオブジェクト）につきひとつの VRM Constraint しか持つことができないためです
[^4]: MToon が UV0 以外のテクスチャ座標に対応していないためです
