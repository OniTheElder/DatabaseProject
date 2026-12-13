namespace UniversitySystem.Helpers;

public static class GradingPolicy {
    public const decimal MaxCoursework = 40, MaxMidterm = 25, MaxFinal = 35;
    public const decimal LowGradeThreshold = 70;

    private static readonly (decimal Min, string Letter, decimal Points)[] Scale =
    [
        (90, "A", 4.0m), (85, "B+", 3.3m), (75, "B", 3.0m), (65, "C+", 2.3m),
        (60, "C", 2.0m), (55, "D+", 1.3m), (50, "D", 1.0m), (0, "F", 0.0m),
    ];

    // Total is null until all three marks exist
    public static decimal? Total(decimal? coursework, decimal? midterm, decimal? final)
        => coursework is null || midterm is null || final is null ? null : coursework + midterm + final;

    public static (string Letter, decimal Points) ToLetter(decimal total) {
        foreach (var s in Scale)
            if (total >= s.Min) return (s.Letter, s.Points);
        return ("F", 0.0m);
    }

    // GPA = Σ(points × credits) ÷ Σ credits
    public static decimal? Gpa(IEnumerable<(decimal Points, int Credits)> grades) {
        var list = grades.ToList();
        var credits = list.Sum(g => g.Credits);
        return credits == 0 ? null : Math.Round(list.Sum(g => g.Points * g.Credits) / credits, 2);
    }
}