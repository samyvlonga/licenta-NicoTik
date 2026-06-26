using System.Text.Json;

namespace NicoTik
{
    
    public static class SessionExtensions
    {
        
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        
        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }

   
    public class CosItem
    {
       
        public int ProdusId { get; set; }

        
        public string NumeProdus { get; set; } = string.Empty;

        
        public string UnitateMasura { get; set; } = string.Empty;

        
        public decimal PretUnitar { get; set; }

        
        public int Cantitate { get; set; } = 1;
    }
}
