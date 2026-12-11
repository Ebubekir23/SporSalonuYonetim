using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using SporSalonu.Core.Arayuzler;
using SporSalonu.Core.Istisnalar;

namespace SporSalonu.Business.YapayZeka
{
    // Google Gemini REST API (generateContent). Anahtar koda yazılmaz; appsettings.json'dan
    // (repoya yüklenmeyen dosya) veya SPORSALONU_Gemini__ApiKey ortam değişkeninden gelir.
    public class GeminiIstemcisi : IYapayZekaIstemcisi
    {
        private const string AdresKoku = "https://generativelanguage.googleapis.com/v1beta/";

        private readonly HttpClient http;
        private readonly string apiAnahtari;
        private readonly string model;
        private readonly TimeSpan zamanAsimi;

        public string Ad
        {
            get { return $"Google Gemini ({model})"; }
        }

        public GeminiIstemcisi(string? apiAnahtari, string? model = null, HttpClient? http = null, TimeSpan? zamanAsimi = null)
        {
            if (string.IsNullOrWhiteSpace(apiAnahtari) || apiAnahtari.Contains("BURAYA", StringComparison.OrdinalIgnoreCase))
                throw new YapayZekaHatasi("Gemini API anahtarı ayarlanmamış. appsettings.json dosyasındaki Gemini:ApiKey alanına anahtarınızı yazın.");

            this.apiAnahtari = apiAnahtari.Trim();
            this.model = string.IsNullOrWhiteSpace(model) ? "gemini-2.5-flash" : model.Trim();
            this.http = http ?? new HttpClient();
            this.http.BaseAddress ??= new Uri(AdresKoku);
            this.zamanAsimi = zamanAsimi ?? TimeSpan.FromSeconds(60);
        }

        public async Task<string> MetinUretAsync(string sistemTalimati, string istem, CancellationToken iptal = default)
        {
            JsonObject govde = new JsonObject
            {
                ["systemInstruction"] = new JsonObject { ["parts"] = new JsonArray(new JsonObject { ["text"] = sistemTalimati }) },
                ["contents"] = new JsonArray(new JsonObject
                {
                    ["role"] = "user",
                    ["parts"] = new JsonArray(new JsonObject { ["text"] = istem })
                }),
                ["generationConfig"] = new JsonObject { ["temperature"] = 0.7, ["maxOutputTokens"] = 4096 }
            };

            using HttpRequestMessage istek = new HttpRequestMessage(HttpMethod.Post, $"models/{model}:generateContent");
            istek.Headers.Add("x-goog-api-key", apiAnahtari); // anahtar adreste değil başlıkta gider
            istek.Content = new StringContent(govde.ToJsonString(), Encoding.UTF8, "application/json");

            using CancellationTokenSource sure = CancellationTokenSource.CreateLinkedTokenSource(iptal);
            sure.CancelAfter(zamanAsimi);

            string json;
            HttpStatusCode kod;
            try
            {
                using HttpResponseMessage cevap = await http.SendAsync(istek, sure.Token);
                kod = cevap.StatusCode;
                json = await cevap.Content.ReadAsStringAsync(sure.Token);
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException hata)
            {
                throw new YapayZekaHatasi($"Yapay zekâ {zamanAsimi.TotalSeconds:0} saniye içinde cevap vermedi. Tekrar deneyin.", hata);
            }
            catch (HttpRequestException hata)
            {
                throw new YapayZekaHatasi("Yapay zekâ servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", hata);
            }

            if (kod != HttpStatusCode.OK)
                throw new YapayZekaHatasi(HataMesaji(kod, json));

            return CevabiCozumle(json);
        }

        public static string CevabiCozumle(string json)
        {
            try
            {
                JsonNode? kok = JsonNode.Parse(json);

                string? engel = kok?["promptFeedback"]?["blockReason"]?.GetValue<string>();
                if (engel != null)
                    throw new YapayZekaHatasi($"Yapay zekâ bu isteği güvenlik nedeniyle yanıtlamadı ({engel}).");

                JsonNode? aday = kok?["candidates"]?[0];
                StringBuilder metin = new StringBuilder();
                foreach (JsonNode? parca in aday?["content"]?["parts"]?.AsArray() ?? new JsonArray())
                    metin.Append(parca?["text"]?.GetValue<string>());

                if (metin.Length == 0)
                {
                    string neden = aday?["finishReason"]?.GetValue<string>() ?? "bilinmiyor";
                    throw new YapayZekaHatasi($"Yapay zekâ boş bir cevap döndürdü (neden: {neden}). Tekrar deneyin.");
                }
                return metin.ToString().Trim();
            }
            catch (Exception hata) when (hata is JsonException or InvalidOperationException)
            {
                throw new YapayZekaHatasi("Yapay zekâ servisinden anlaşılamayan bir cevap geldi.", hata);
            }
        }

        private static string HataMesaji(HttpStatusCode kod, string json)
        {
            string servisMesaji = "";
            try
            {
                servisMesaji = JsonNode.Parse(json)?["error"]?["message"]?.GetValue<string>() ?? "";
            }
            catch (JsonException)
            {
            }

            if (kod == HttpStatusCode.TooManyRequests)
                return "Gemini kullanım sınırı doldu. Biraz bekleyip tekrar deneyin.";
            if (kod == HttpStatusCode.Forbidden || servisMesaji.Contains("API key", StringComparison.OrdinalIgnoreCase))
                return "Gemini API anahtarı geçersiz veya yetkisiz. appsettings.json dosyasındaki anahtarı kontrol edin.";
            if (kod == HttpStatusCode.NotFound)
                return "Ayarlardaki Gemini modeli bulunamadı. Gemini:Model değerini kontrol edin.";
            if ((int)kod >= 500)
                return "Gemini servisi şu an yanıt veremiyor. Daha sonra tekrar deneyin.";
            return $"Gemini isteği reddetti ({(int)kod}): {servisMesaji}";
        }
    }
}
