using System.Text.Json.Serialization;

namespace ComponentApp.Web.Controllers
{
    public class YedekParcaInput
    {
        [JsonPropertyName("parcaId")]
        public int ParcaId { get; set; }

        [JsonPropertyName("parcaNo")]
        public string? ParcaNo { get; set; }

        [JsonPropertyName("parcaAd")]
        public string? ParcaAd { get; set; }

        [JsonPropertyName("adet")]
        public int Adet { get; set; }
    }
}
