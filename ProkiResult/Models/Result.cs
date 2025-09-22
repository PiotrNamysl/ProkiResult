using System;
using ProkiResult.Enums;

namespace ProkiResult.Models;

public class Result
{
    public Status Status { get; set; }
    public StatusCode StatusCode { get; set; }
    public string? Message { get; set; }

    public Result(Status status, StatusCode statusCode, string message)
    {
        Status = status;
        StatusCode = statusCode;
        Message = message;
    }

    public Result(Status status, StatusCode statusCode)
    {
        Status = status;
        StatusCode = statusCode;
        Message = null;
    }

    public Result(Result result)
    {
        Status = result.Status;
        StatusCode = result.StatusCode;
        Message = result.Message;
    }

    public static Result Success() => new(Status.Success, StatusCode.Ok);
    public static Result Success(StatusCode statusCode) => new(Status.Success, statusCode);
    public static Result Success(StatusCode statusCode, string message) => new(Status.Success, statusCode, message);

    public static Result Warning(StatusCode statusCode) => new(Status.Warning, statusCode);
    public static Result Warning(StatusCode statusCode, string message) => new(Status.Warning, statusCode, message);

    public static Result Error(StatusCode statusCode) => new(Status.Error, statusCode);
    public static Result Error(StatusCode statusCode, string message) => new(Status.Error, statusCode, message);
    public static Result Error(StatusCode statusCode, Exception exception) => new(Status.Error, statusCode, exception.Message);
}

public class Result<T> : Result where T : class
{
    public Result(Status status, StatusCode statusCode, string message, T? data) : base(status, statusCode, message)
    {
        Data = data;
    }

    public Result(Status status, StatusCode statusCode, T? data) : base(status, statusCode)
    {
        Data = data;
    }

    public Result(Result<T> result) : base(result)
    {
        Data = result.Data;
    }

    public Result(Result result) : base(result)
    {
        Data = null;
    }

    public T? Data { get; set; }

    public static Result<T> Success(T data) => new(Status.Success, StatusCode.Ok, data);
    public static Result<T> Success(StatusCode statusCode, T data) => new(Status.Success, statusCode, data);
    public static Result<T> Success(StatusCode statusCode, string message, T data) => new(Status.Success, statusCode, message, data);
    public new static Result<T> Success(StatusCode statusCode) => new(Status.Warning, statusCode, null);
    public new static Result<T> Success(StatusCode statusCode, string message) => new(Status.Warning, statusCode, message, null);

    public static Result<T> Warning(StatusCode statusCode, T data) => new(Status.Warning, statusCode, data);
    public static Result<T> Warning(StatusCode statusCode, string message, T data) => new(Status.Warning, statusCode, message, data);
    public new static Result<T> Warning(StatusCode statusCode) => new(Status.Warning, statusCode, null);
    public new static Result<T> Warning(StatusCode statusCode, string message) => new(Status.Warning, statusCode, message, null);

    public static Result<T> Error(StatusCode statusCode, T data) => new(Status.Error, statusCode, data);
    public static Result<T> Error(StatusCode statusCode, string message, T data) => new(Status.Error, statusCode, message, data);
    public static Result<T> Error(StatusCode statusCode, Exception exception, T data) => new(Status.Error, statusCode, exception.Message, data);
    public new static Result<T> Error(StatusCode statusCode) => new(Status.Warning, statusCode, null);
    public new static Result<T> Error(StatusCode statusCode, string message) => new(Status.Warning, statusCode, message, null);
    public new static Result<T> Error(StatusCode statusCode, Exception exception) => new(Status.Warning, statusCode, null);
}