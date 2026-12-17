# UltraTimelineView – 稼働時間を設定する

UltraTimelineView で、稼働時間を設定するサンプルです。
全体の既定の稼働時間は `UltraCalendarInfo.DaysOfWeek` の各曜日の `WorkDayStartTime` と `WorkDayEndTime` で、特定のオーナーの稼働時間は `Owner.DayOfWeekSettings` の各曜日で指定します。
このサンプルでは、既定を 9:00〜17:30 にして、オーナー "Charlie" の月曜日だけ 7:00〜15:30 にしています。

詳しい解説は、KB 記事「[UltraTimelineView – 稼働時間を設定する](https://kb.jp.infragistics.com/?p=9946)」を参照してください。

## ポイント

- [Form1.cs](KB9946_UltraTimelineView_WorkingHours_WinFormsApp1/Form1.cs): `Form1_Load` で、`DaysOfWeek` の各曜日に既定の稼働時間を設定し、"Charlie" の `DayOfWeekSettings` で月曜日だけ別の稼働時間にしています。

## 実行方法

Visual Studio でソリューション `KB9946_UltraTimelineView_WorkingHours_WinFormsApp1.sln` を開いて実行してください。
ターゲットフレームワークは net6.0-windows で、NuGet パッケージ `Infragistics.WinForms.Schedule` 22.2.16 を使います。パッケージの復元には、Infragistics の NuGet フィードが必要です。
`dotnet build` でビルドできることを確認しています。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
