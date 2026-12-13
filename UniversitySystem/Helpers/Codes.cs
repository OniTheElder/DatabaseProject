namespace UniversitySystem.Helpers;

public static class Codes {
    public static string Section(string courseCode, int sectionNumber) => $"{courseCode}·{sectionNumber:00}";
    public static string ShortName(string first, string last) => $"{first[0]}. {last}";
}