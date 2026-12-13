namespace UniversitySystem.ViewModels.Shared;

public interface IPaged {
    int Page { get; }
    int TotalCount { get; }
    int TotalPages { get; }
    int FirstItemNumber { get; }
    int LastItemNumber { get; }
}
