namespace BryanCM.AspNet.Utils.Helpers
{
    public class EnumHelper
    {
        /// <summary>
        /// Gets a Enum's value from a given string value.
        /// </summary>
        /// <typeparam name="T">Type or Enum from where the value will be obtained.</typeparam>
        /// <param name="value">Value to get from the specified Enum Type.</param>
        /// <returns>Enum's value previously obtained by a given value as a string.</returns>
        public static T GetFromString<T>(string value)
            => (T)Enum.Parse(typeof(T), value, true);

        /// <summary>
        /// Verifies if a given value is defined as a name within a Enum.
        /// </summary>
        /// <typeparam name="T">Enum from where the value (name) will be evaluated.</typeparam>
        /// <param name="name">Value to be evaluated so that determine if it's defined in the Enum provided.</param>
        /// <returns>True if the given name is defined in the provided Enum. Otherwise, false.</returns>
        public static bool IsInEnumNames<T>(string name)
            => Enum.GetNames(typeof(T)).FirstOrDefault(val => val.Equals(name, StringComparison.OrdinalIgnoreCase)) is not null;
    }
}
