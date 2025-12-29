namespace BryanCM.AspNet.Utils.Abstractions
{
    /// <summary>
    /// Abstract class to be used as the Super Class of Errors defined by developers within their applications.
    /// </summary>
    public abstract class BaseErrors
    {
        /// <summary>
        /// Constructs the Error instance and returns it.
        /// </summary>
        /// <param name="scope">A defined scope to identify from where the error is been thrown.</param>
        /// <param name="context">A defined context to specify which error is been thrown.</param>
        /// <param name="description">A description that gives more details about the error.</param>
        /// <returns>Instance of the error been constructed</returns>
        protected static Error GetError(string scope, string context, string description)
            => new(GetEntireCode(scope, context), description);

        /// <summary>
        /// Constructs a code to specify from where the error is been thrown but also which is that error.
        /// </summary>
        /// <param name="scope">A defined scope to identify from where the error is been thrown.</param>
        /// <param name="context">A defined context to specify which error is been thrown.</param>
        /// <returns>A value to specify from where the error is been thrown and which error is (e.g.: Notification.NotSent)</returns>
        protected static string GetEntireCode(string scope, string context)
            => $"{scope}.{context}";
    }
}
