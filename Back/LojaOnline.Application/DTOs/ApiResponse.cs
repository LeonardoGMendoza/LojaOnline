// LojaOnline.Application/DTOs/ApiResponse.cs
namespace LojaOnline.Application.DTOs;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    // Construtores úteis
    public ApiResponse() { }

    public ApiResponse(bool success, string message, T? data)
    {
        Success = success;
        Message = message;
        Data = data;
    }

    // Método helper para sucesso
    public static ApiResponse<T> SuccessResponse(T data, string message = "Operação realizada com sucesso.")
    {
        return new ApiResponse<T>(true, message, data);
    }

    // Método helper para erro
    public static ApiResponse<T> ErrorResponse(string message = "Ocorreu um erro.", T? data = default)
    {
        return new ApiResponse<T>(false, message, data);
    }
}

// Uma versão sem genérico para respostas simples (opcional)
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;

    public static ApiResponse SuccessResponse(string message = "Operação realizada com sucesso.")
    {
        return new ApiResponse { Success = true, Message = message };
    }

    public static ApiResponse ErrorResponse(string message = "Ocorreu um erro.")
    {
        return new ApiResponse { Success = false, Message = message };
    }
}