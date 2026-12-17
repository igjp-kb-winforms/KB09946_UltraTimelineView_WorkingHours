using Infragistics.Win.UltraWinSchedule;
using System;
using System.Data;

namespace KB9946_UltraTimelineView_WorkingHours_WinFormsApp1;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        // 予定およびオーナーのデータ バインディングに必要なサンプル データを取得します
        DataSet ds = GetSampleData();

        // 未指定のオーナーを非表示にします
        ultraCalendarInfo1.Owners.UnassignedOwner.Visible = false;

        // ultraCalendarInfo を Appointments データ テーブルにバインドします
        ultraCalendarInfo1.DataBindingsForAppointments.DataSource = ds.Tables["Appointments"];

        // ultraCalendarInfo を Owners データ テーブルにバインドします
        ultraCalendarInfo1.DataBindingsForOwners.DataSource = ds.Tables["Owners"];

        // Appointments データ バインディング プロパティを UltraCalendarInfo に設定します
        ultraCalendarInfo1.DataBindingsForAppointments.StartDateTimeMember = "StartTime";
        ultraCalendarInfo1.DataBindingsForAppointments.EndDateTimeMember = "EndTime";
        ultraCalendarInfo1.DataBindingsForAppointments.SubjectMember = "Subject";
        ultraCalendarInfo1.DataBindingsForAppointments.OwnerKeyMember = "OwnerKey";

        // Owners データ バインディング プロパティを UltraCalendarInfo に設定します
        ultraCalendarInfo1.DataBindingsForOwners.KeyMember = "OwnerKey";
        ultraCalendarInfo1.DataBindingsForOwners.NameMember = "Name";

        ultraTimelineView1.MaximumOwnersInView = 4;
        ultraTimelineView1.EnsureDateTimeVisible(DateTime.Today.AddHours(7));
        ultraTimelineView1.PrimaryInterval = new TimeInterval(30, TimeIntervalUnits.Minutes);
        ultraTimelineView1.AdditionalIntervals.Add(new DateInterval(1, DateIntervalUnits.Days));

        ultraTimelineView1.CalendarInfo = ultraCalendarInfo1;

        // デフォルトの稼働開始時間9:00と稼働終了時間17:30を設定する。
        // ultraCalendarInfo1.DaysOfWeekの各曜日に関してWorkDayStartTimeとWorkDayEndTimeを指定する。
        foreach (var dayOfWeek in ultraCalendarInfo1.DaysOfWeek)
        {
            dayOfWeek.WorkDayStartTime = DateTime.Today.AddHours(9);
            dayOfWeek.WorkDayEndTime = DateTime.Today.AddHours(17).AddMinutes(30);
        }


        // "Charlie"の稼働時間を、月曜日は7:00～15:30、それ以外はデフォルトの稼働時間にする場合

        // "Charlie"オーナーオブジェクトを取得する。
        Owner charlie = ultraCalendarInfo1.Owners["Charlie"];
        // CharlieのDayOfWeekSettingsの各曜日の設定に関して
        foreach (var dayOfWeekSetting in charlie.DayOfWeekSettings)
        {
            // 月曜日なら
            if(dayOfWeekSetting.DayOfTheWeek == System.DayOfWeek.Monday)
            {
                // 7:00～15:30で設定する。
                dayOfWeekSetting.WorkDayStartTime = DateTime.Today.AddHours(7);
                dayOfWeekSetting.WorkDayEndTime = DateTime.Today.AddHours(15).AddMinutes(30);
            }
            // 月曜日以外なら
            else
            {
                // デフォルト（ultraCalendarInfoにある設定）を設定する
                dayOfWeekSetting.WorkDayStartTime = ultraCalendarInfo1.DaysOfWeek[dayOfWeekSetting.DayOfTheWeek].WorkDayStartTime;
                dayOfWeekSetting.WorkDayEndTime = ultraCalendarInfo1.DaysOfWeek[dayOfWeekSetting.DayOfTheWeek].WorkDayEndTime;
            }
        }
    }

    private DataSet GetSampleData()
    {
        DataSet theDataSet = new DataSet();

        // Appointments DataTable を作成します
        DataTable theAppointments = theDataSet.Tables.Add("Appointments");
        theAppointments.Columns.Add("AppointmentID", typeof(int));
        theAppointments.Columns.Add("StartTime", typeof(DateTime));
        theAppointments.Columns.Add("EndTime", typeof(DateTime));
        theAppointments.Columns.Add("Subject", typeof(string));
        theAppointments.Columns.Add("OwnerKey", typeof(string));

        // Owners DataTable を作成します
        DataTable theOwners = theDataSet.Tables.Add("Owners");
        theOwners.Columns.Add("OwnerID", typeof(int));
        theOwners.Columns.Add("Name", typeof(string));
        theOwners.Columns.Add("OwnerKey", typeof(string));

        // Owners サンプル データを追加します
        theOwners.Rows.Add(new object[] { "1", "Maria Charlie", "Charlie" });
        theOwners.Rows.Add(new object[] { "2", "John Jamie", "Jamie" });
        theOwners.Rows.Add(new object[] { "3", "Matthew Lukas", "Lukas" });
        theOwners.Rows.Add(new object[] { "4", "Leah Lopez", "Lopez" });

        return theDataSet;
    }
}
