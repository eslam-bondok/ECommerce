
using System.Data;

namespace ECommerce.Domain.Shared
{
    public class Result
    {
        private readonly Error _error;
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error => IsFailure ? _error : throw new InvalidOperationException("Trying to access an error while the result is successful");

        protected Result(bool isSuccess, Error error)
        {
            this.IsSuccess = isSuccess;
            this._error = error;
        }

        public static Result Success() => new Result(true, Error.None);
        public static Result Failure(Error error) => new Result(false, error);
    }


    public class Result<T> : Result
    {
        private T _value;
        public T Value => this.IsSuccess ? _value : throw new InvalidOperationException("Trying to access a value while the result is failure.");

        private Result(bool isSuccess, T value, Error error) : base (isSuccess, error)
        {
            this._value = value;
        }

        public static Result<T> Success(T value) => new Result<T>(true, value, Error.None);
        public static Result<T> Failure(Error error) => new Result<T>(false, default, error);
    }
}