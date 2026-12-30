namespace PumpBot;

/// <summary>경과·보유 시간을 "1시간 2분", "12분 34초" 형식으로 표시</summary>
public partial class MainForm
{
    private static string Elapsed(double seconds)
    {
        var t = TimeSpan.FromSeconds(Math.Max(0, Math.Floor(seconds)));
        return t.TotalDays >= 1 ? $"{(int)t.TotalDays}d {t.Hours}h"
             : t.TotalHours >= 1 ? $"{t.Hours}h {t.Minutes}m"
             : t.TotalMinutes >= 1 ? $"{t.Minutes}m {t.Seconds}s"
             : $"{t.Seconds}s";
    }

    private void InitTimeColumns()
    {
        lvTokColAge.Text = "Age";
        foreach (ListView list in new[] { lvPos, lvClosed })
            foreach (ColumnHeader column in list.Columns)
                if (column.Text.StartsWith("Held", StringComparison.Ordinal)) { column.Text = "Held"; column.Width = Math.Max(column.Width, 90); }
        lvTokColAge.Width = Math.Max(lvTokColAge.Width, 90);
    }
}
