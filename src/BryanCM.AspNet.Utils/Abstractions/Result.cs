namespace BryanCM.AspNet.Utils.Abstractions
{
    /// <summary>
    /// Provides the necessary properties and methods to handle the Result Pattern.
    /// </summary>
    public class Result
    {
        /// <summary>
        /// Property to specify if the result was successful.
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// Property to specify if the result wasn't successful (failed).
        /// </summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>
        /// Error constructed to specify more details about the result's failure.
        /// </summary>
        public Error Error { get; }

        protected Result(bool isSuccess, Error error)
        {
            if (isSuccess && error != Error.None || !isSuccess && error == Error.None)
                throw new ArgumentException("Invalid error", nameof(error));

            IsSuccess = isSuccess;
            Error = error;
        }

        /// <summary>
        /// Method to construct a Success Result.
        /// </summary>
        /// <returns>Result with a status of success (No Errors).</returns>
        public static Result Success() => new(true, Error.None);

        /// <summary>
        /// Method to construct a Failure Result.
        /// </summary>
        /// <param name="error">Error to be set as the reason of the failure.</param>
        /// <returns>Result with a status of failure.</returns>
        public static Result Failure(Error error) => new(false, error);
    }

    /// <summary>
    /// Provides the necessary properties and methods to handle the Result Pattern with a generic data (operation's outcome).
    /// </summary>
    /// <typeparam name="T">Type of operation's outcome (Data)</typeparam>
    public sealed class Result<T> : Result
    {
        /// <summary>
        /// Object that represents the operation's outcome.
        /// </summary>
        public T? Data { get; }

        private Result(bool isSuccess, T? data, Error error) : base(isSuccess, error)
        {
            Data = data;
        }

        /// <summary>
        /// Method to construct a Success Result.
        /// </summary>
        /// <param name="data">Object that represents the operation's outcome.</param>
        /// <returns>Result with a status of success (No Errors) and the data as the operation's outcome.</returns>
        public static Result<T> Success(T data) => new(true, data, Error.None);

        /// <summary>
        /// Method to construct a Failure Result.
        /// </summary>
        /// <param name="error">Error to be set as the reason of the failure.</param>
        /// <returns>Result with a status of failure.</returns>
        public static new Result<T> Failure(Error error) => new(false, default, error);
    }
}
