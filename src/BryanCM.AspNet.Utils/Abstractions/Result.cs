namespace BryanCM.AspNet.Utils.Abstractions
{
    /// <summary>
    /// Object that represents a Operation's Outcome.
    /// </summary>
    public record Result
    {
        /// <summary>
        /// Property that specifies if the Operation was successful.
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// Property that specifies if the Operation has failed.
        /// </summary>
        public bool IsFailure { get => !IsSuccess; }

        /// <summary>
        /// Object that represents the error related with the Operation that has failed.
        /// </summary>
        public Error? Error { get; }

        /// <summary>
        /// Properties that can be used to handle specific scenarios or situations when the <see cref="Error"/> is shown.
        /// </summary>
        public ErrorProps? ErrorProps { get; }

        /// <summary>
        /// Constructor that can be used for those classes that inherit from this one and want to implement their own logic and properties.
        /// </summary>
        /// <param name="isSuccess">Boolean value that determines if the Operation was executed successfully.</param>
        /// <param name="error">Optional param to specify a specific error related with the Operation executed.</param>
        /// <param name="errorProps">Additional props with the error being thrown.</param>
        /// <exception cref="ArgumentException">Thrown when passing an error different to <see cref="Error.None"/> when passing <see cref="true"/> for isSuccess.</exception>
        protected Result(bool isSuccess, Error? error, ErrorProps? errorProps)
        {
            if (isSuccess && error != Error.None || !isSuccess && error == Error.None)
                throw new ArgumentException("Invalid error", nameof(error));

            IsSuccess = isSuccess;
            Error = error;
            ErrorProps = errorProps;
        }

        /// <summary>
        /// Creates an instance of <see cref="Result"/> specifying that the Operation was successful.
        /// </summary>
        /// <returns>Object that represents a Success Outcome.</returns>
        public static Result Success() => new(true, Error.None, null);

        /// <summary>
        /// Creates an instance of <see cref="Result"/> specifying that the Operation has failed.
        /// </summary>
        /// <param name="error">Object that represents the error related with the Operation that has failed.</param>
        /// <param name="errorProps">Properties that can be used to handle specific scenarios or situations when the <see cref="Error"/> is shown.</param>
        /// <returns>Object that represents an Outcome for the Operation that has failed.</returns>
        public static Result Failure(Error error, ErrorProps? errorProps = null) => new(false, error, errorProps);

        public static implicit operator Result(Error error) =>
            Failure(error, new(Retry: false, Reason: "No Specified."));
    }

    /// <summary>
    /// Object that represents a Operation's Outcome with a data related.
    /// </summary>
    /// <typeparam name="T">Type of the Operation's Data or Outcome obtained after a specific Operation.</typeparam>
    public sealed record Result<T> : Result
    {
        /// <summary>
        /// Value or Object obtained after the Operation was executed successfully.
        /// </summary>
        public T? Data { get; }

        private Result(
            bool isSuccess,
            T? data,
            Error error,
            ErrorProps? errorProps) : base(isSuccess, error, errorProps)
        {
            Data = data;
        }

        /// <summary>
        /// Creates an instance of <see cref="Result"/> specifying that the Operation was successful.
        /// </summary>
        /// <param name="data"></param>
        /// <returns>Object that represents a Success Outcome.</returns>
        public static Result<T> Success(T data) => new(true, data, Error.None, null);

        /// <summary>
        /// Creates an instance of <see cref="Result"/> specifying that the Operation has failed.
        /// </summary>
        /// <param name="error">Object that represents the error related with the Operation that has failed.</param>
        /// <param name="errorProps">Properties that can be used to handle specific scenarios or situations when the <see cref="Error"/> is shown.</param>
        /// <returns>Object that represents an Outcome for the Operation that has failed.</returns>
        public static new Result<T> Failure(Error error, ErrorProps? errorProps = null) =>
            new(false, default, error, errorProps);
    }
}
