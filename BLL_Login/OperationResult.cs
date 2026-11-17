using System;
using System.Collections.Generic;
using System.Text;

namespace BLL_Login;

public class OperationResult
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }

    public static OperationResult Success(string message = "عملیات با موفقیت انجام شد.")
    {
        return new OperationResult { IsSuccess = true, Message = message };
    }

    public static OperationResult Failure(string message)
    {
        return new OperationResult { IsSuccess = false, Message = message };
    }
}

public class OperationResult<T> : OperationResult
{
    public T Data { get; set; }

    public static OperationResult<T> Success(T data, string message = "عملیات با موفقیت انجام شد.")
    {
        return new OperationResult<T> { IsSuccess = true, Data = data, Message = message };
    }

    public new static OperationResult<T> Failure(string message)
    {
        return new OperationResult<T> { IsSuccess = false, Message = message };
    }
}
