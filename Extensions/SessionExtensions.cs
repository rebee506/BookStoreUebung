using System.Text.Json;

namespace BookStore.Extensions
{
    /// <summary>
    /// Hilfsmethoden zum Speichern und Laden Objekte in der Session
    /// </summary>
    public static class SessionExtensions
    {
        /// <summary>
        /// speichert ein Objekt als JSON in der Session
        /// </summary>
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        /// <summary>
        /// liest JSON-Objekt aus der Session und wandelt es um
        /// </summary>
        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            //Wert aus session holen
            var value = session.GetString(key);

            if (value == null)
            {
                return default;
            }

            //in Objekt umwandeln
            return JsonSerializer.Deserialize<T>(value);
        }
    }
}