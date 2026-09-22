using System.ComponentModel.DataAnnotations;

namespace BryanCM.AspNet.Utils.Definitions
{
    public class CoreSettings
    {
        public static readonly string SectionName = "CoreSettings";

        [Required(ErrorMessage = "CoreSettings.Prefix must be configured.")]
        public string Prefix { get; init; } = string.Empty;

        [Required(ErrorMessage = "CoreSettings.Version must be configured.")]
        public string Version { get; init; } = string.Empty;
    }
}
