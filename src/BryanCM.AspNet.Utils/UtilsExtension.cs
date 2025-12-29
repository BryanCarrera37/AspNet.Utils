using BryanCM.AspNet.Utils.Helpers;
using BryanCM.AspNet.Utils.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace BryanCM.AspNet.Utils
{
    /// <summary>
    /// Provides the necessary methods to configure useful functionalities (utilities) within the application's services.
    /// </summary>
    public static class UtilsExtension
    {
        /// <summary>
        /// Configures utilities that can be used across the application.
        /// </summary>
        /// <param name="services">ServiceCollection used by the application.</param>
        /// <returns>The ServiceCollection with the Utilities configured.</returns>
        public static IServiceCollection AddUtils(this IServiceCollection services)
        {
            services.AddSingleton<IJsonSerializationHelper, JsonSerializationHelper>();
            return services;
        }
    }
}
