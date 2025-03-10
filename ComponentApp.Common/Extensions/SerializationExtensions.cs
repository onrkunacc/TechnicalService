using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComponentApp.Common.Extensions
{
    public static class SerializationExtensions
    {
        //Json -> 
        public static string SerializeObject<T>(this T obj)
        {
            if(obj == null)
            {
                return string.Empty;
            }

            try
            {
                return JsonConvert.SerializeObject(obj);
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException($"Serialization hatası : {ex.Message}");
            }
        }

        public static T DeserializeObject<T>(this string json) 
        {
            if (string.IsNullOrEmpty(json))
            {
                return default(T);

            }

            try
            {
                return JsonConvert.DeserializeObject<T>(json);

            }
            catch(Exception ex)
            {
                throw new InvalidOperationException($"Deserialization hatası : {ex.Message}");
            }
        }
    }
}
