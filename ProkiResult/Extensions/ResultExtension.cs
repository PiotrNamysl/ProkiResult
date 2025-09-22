using ProkiResult.Enums;
using ProkiResult.Models;

namespace ProkiResult.Extensions;

public static class ResultExtension
{
    /// <summary>
    /// Returns true when the Status is 'Success' and the StatusCode is 'Ok'.
    /// </summary>
    /// <returns>True if the result is a full success; otherwise, false.</returns>
    public static bool IsFullSuccess(this Result result) => result is { Status: Status.Success, StatusCode: StatusCode.Ok };

    /// <summary>
    /// Returns true when the result is not a complete success.
    /// This is a convenience method that returns the logical opposite of IsFullSuccess.
    /// </summary>
    /// <returns>True if the result is not a full success; otherwise, false.</returns>
    public static bool IsNotFullSuccess(this Result result) => !IsFullSuccess(result);

    /// <summary>
    /// Returns true when the Status is 'Success', StatusCode is 'Ok' and Data is not null.
    /// </summary>
    /// <typeparam name="T">The type of the data contained in the result.</typeparam>
    /// <returns>True if the result is a full success with valid data; otherwise, false.</returns>
    public static bool IsFullSuccessWithData<T>(this Result<T> result) where T : class => result.Status == Status.Success && result is { StatusCode: StatusCode.Ok, Data: not null };

    /// <summary>
    /// Returns true when the result is not a complete success or the data is null.
    /// This is the logical opposite of IsFullSuccessWithData.
    /// </summary>
    /// <typeparam name="T">The type of the data contained in the result.</typeparam>
    /// <returns>True if the result is not a full success or the data is null; otherwise, false.</returns>
    public static bool IsNotFullSuccessOrWithoutData<T>(this Result<T> result) where T : class => !IsFullSuccessWithData(result);
}