namespace UniversitySystem.Helpers;

public static class ScheduleParser
{
    public static readonly string[] AllDays = ["Sun", "Mon", "Tue", "Wed", "Thu"];

    public static string Format(IEnumerable<string> days, TimeOnly start, TimeOnly end)
        => $"{string.Join(",", AllDays.Where(days.Contains))} {start.ToString("HH:mm")}-{end.ToString("HH:mm")}";

    public static (List<string> Days, TimeOnly Start, TimeOnly End) Parse(string schedule) {
        var parts = schedule.Split(' ');            // ["Mon,Wed", "12:00-13:30"]
        var times = parts[1].Split('-');            // ["12:00", "13:30"]
        return (parts[0].Split(',').ToList(), TimeOnly.Parse(times[0]), TimeOnly.Parse(times[1]));
    }

    public static string Display(string? schedule) {
        if (string.IsNullOrWhiteSpace(schedule)) return "TBA";
        var p = Parse(schedule);
        return $"{string.Join(" ", p.Days)} {p.Start.ToString("HH:mm")}";
    }

    public static bool Overlaps(string? a, string? b) {
        if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) return false;
        var x = Parse(a); var y = Parse(b);
        return x.Days.Intersect(y.Days).Any() && x.Start < y.End && y.Start < x.End;
    }
}