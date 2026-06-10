using System;

namespace pedido.api.Application.DTOs.Common
{
    public class Result
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public static Result Ok() => new() { Success = true };
        public static Result Error(string message) => new() { Success = false, Message = message };
    }

    public class Result<T> : Result
    {
        public T? Data { get; set; }

        public static Result<T> Ok(T data) => new() { Success = true, Data = data };
        public new static Result<T> Error(string message) => new() { Success = false, Message = message };
    }
}
