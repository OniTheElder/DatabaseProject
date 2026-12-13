namespace UniversitySystem.Services.Common;

public enum ResultStatus { Ok, Invalid, NotFound, Forbidden }

public record FieldError(string Field, string Message);

public class ServiceResult {
    public ResultStatus Status { get; init; }
    public string? Message { get; init; }
    public List<FieldError> Errors { get; init; } = [];
    public bool Succeeded => Status == ResultStatus.Ok;

    public static ServiceResult Ok(string? message = null) => new() { Status = ResultStatus.Ok, Message = message };
    public static ServiceResult Invalid(string field, string message) => new() { Status = ResultStatus.Invalid, Message = message, Errors = [new(field, message)] };
    public static ServiceResult Invalid(IEnumerable<FieldError> errors) {
        var list = errors.ToList();
        return new() { Status = ResultStatus.Invalid, Message = list.FirstOrDefault()?.Message, Errors = list };
    }
    public static ServiceResult Fail(string message) => Invalid("", message);
    public static ServiceResult NotFound() => new() { Status = ResultStatus.NotFound };
    public static ServiceResult Forbidden() => new() { Status = ResultStatus.Forbidden };
}

public class ServiceResult<T> : ServiceResult {
    public T? Value { get; init; }
    public static ServiceResult<T> Ok(T value, string? message = null) => new() { Status = ResultStatus.Ok, Value = value, Message = message };
    public static new ServiceResult<T> NotFound() => new() { Status = ResultStatus.NotFound };
    public static new ServiceResult<T> Forbidden() => new() { Status = ResultStatus.Forbidden };
}
