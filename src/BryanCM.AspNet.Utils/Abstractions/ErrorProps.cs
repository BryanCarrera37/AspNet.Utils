namespace BryanCM.AspNet.Utils.Abstractions
{
    public record ErrorProps(
        bool Retry,
        string? Reason = "");
}
