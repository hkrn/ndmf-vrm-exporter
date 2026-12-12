# CLI

> [!IMPORTANT]
> この機能を利用する際は [Unity Pipeline の導入要件](https://docs.unity.com/en-us/unity-cli/unity-pipeline/unity-pipeline-package) である Unity 6.0 以上が必要です。くわえて Unity CLI を導入した上で Unity Pipeline を `unity pipeline install` コマンドで入れる必要があります

NDMF VRM Exporter 2.0 から Unity Pipeline を通じて Unity CLI に対応しています。これにより Unity CLI または Unity CLI MCP を経由する形で出力の自動化が行えるようになります。

Unity CLI から実行する場合は先頭に `unity command` を追加します。具体例として `export` コマンドの場合は `unity command ndmf.vrm_exporter export` となります。

## `ndmf.vrm_exporter export`

VRM のファイル出力を行います。出力処理は NDMF Console 経由で出力するものと同じになり、出力した VRM ファイルアセットのレコードを返します。

|引数|型|説明|必須？|
|---|---|---|---|
|`--name`|string|`VRM Export Description` のついたアバターがふたつ以上あるときアバターを指定し、同じ名前がある場合は最初に見つかったアバターを優先する。ひとつのみの場合は不要||
|`--directory`|string|書き出し先ディレクトリを指定する（プロジェクト外の指定は不可）。未指定の場合は `Assets/NDMF VRM Exporter/CliArtifacts/{シーン名}/{アバター名}` ディレクトリに書き出される||

## `ndmf.vrm_exporter export_all_animations`

`VRM Export Description` のついたアバターに設定されている全てのアニメーションクリップを VRM Animations 形式のファイルとして出力された文のレコードを返します。

|引数|型|説明|必須？|
|---|---|---|---|
|`--name`|string|`VRM Export Description` のついたアバターがふたつ以上あるときアバターを指定し、同じ名前がある場合は最初に見つかったアバターを優先する。ひとつのみの場合は不要||
|`--directory`|string|書き出し先ディレクトリを指定する（プロジェクト外の指定は不可）。未指定の場合は `Assets/NDMF VRM Exporter/CliArtifacts/{シーン名}/{アバター名}/Animations` ディレクトリに書き出される||

## `ndmf.vrm_exporter export_json`

VRM のうち glTF JSON 部分のみを標準出力に書き出します。基本的な処理は `ndmf.vrm_exporter export` と同じですが、メッシュやテクスチャなどのバイナリデータは含まれません。

|引数|型|説明|必須？|
|---|---|--|---|
|`--name`|string|`VRM Export Description` のついたアバターがふたつ以上あるときアバターを指定し、同じ名前がある場合は最初に見つかったアバターを優先する。ひとつのみの場合は不要||

## `ndmf.vrm_exporter set_preview`

> [!NOTE]
> このコマンドは [UniVRM 0.130](https://github.com/vrm-c/UniVRM) 以上を導入していることが前提となります。未導入でも実行できますがその場合はエラーを返します

UniVRM を通じて NDMF プレビュー機能の有効また無効を切り替えます。

|引数|型|説明|必須？|
|---|---|---|---|
|`--enabled`|bool|プレビューを有効にするかどうか？|✅|
