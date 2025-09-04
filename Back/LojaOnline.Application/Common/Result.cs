// LojaOnline.Application/Common/Result.cs
namespace LojaOnline.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Value { get; set; }
    public string? Error { get; set; }
    public bool IsFailure => !IsSuccess;

    public static Result<T> Success(T value) => new Result<T> { IsSuccess = true, Value = value };
    public static Result<T> Failure(string error) => new Result<T> { IsSuccess = false, Error = error };
}

// Versão sem genérico para operações que não retornam dados
public class Result
{
    public bool IsSuccess { get; set; }
    public string? Error { get; set; }
    public bool IsFailure => !IsSuccess;

    public static Result Success() => new Result { IsSuccess = true };
    public static Result Failure(string error) => new Result { IsSuccess = false, Error = error };
}