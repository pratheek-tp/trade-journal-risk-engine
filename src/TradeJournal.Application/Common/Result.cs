using System;
using System.Collections.Generic;
using System.Text;

namespace TradeJounal.Application.Common
{
    public sealed record Result<T>(bool IsSuccess, T? Value, string? Error, string? ErrorCode = null)
    {
        public static Result<T> Success(T value) => new(true, value, null);
        public static Result<T> Failure(string error, string errorCode = "VALIDATION_ERROR") => new(false, default, error, errorCode);
    }
}
