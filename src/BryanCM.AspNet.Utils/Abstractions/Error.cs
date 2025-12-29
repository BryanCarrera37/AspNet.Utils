namespace BryanCM.AspNet.Utils.Abstractions
{
    /// <summary>
    /// Instance that represents a case of failure.
    /// </summary>
    /// <param name="Code">Value to identify from where and which is the error.</param>
    /// <param name="Description">Details about the error.</param>
    public sealed record Error(string Code, string? Description = null)
    {
        /// <summary>
        /// Non-Error
        /// </summary>
        public static readonly Error None = new(string.Empty);
    }
}
