using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text.Json;

namespace EtAndHkIde.CLI.Zotero
{
    public class ZoteroLocalApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "http://localhost:23119/";
        private readonly string _serverId = "FHlmaoGARkwh";
        private readonly string _apiKey = "xoZHBnFuxpiDtHoJ4qjJdl2KyP4OWJzH";

        public ZoteroLocalApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(_baseUrl)
            };
#if DEBUG
            _httpClient.Timeout = TimeSpan.FromMinutes(10);
#endif
            _httpClient.DefaultRequestHeaders.Add("Zotero-Server-ID", _serverId);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Jamie/1.0");
        }

        public async Task<ZoteroCollection> GetCollectionAsync(string collectionKey)
        {
            using var response = await _httpClient.GetAsync($"api/users/0/collections/{collectionKey}");
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<ZoteroCollection>())!;
        }

        public async Task<List<ZoteroCollection>> GetSubCollectionsAsync(string collectionKey)
        {
            using var response = await _httpClient.GetAsync($"api/users/0/collections/{collectionKey}/collections");
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<List<ZoteroCollection>>())!;
        }

        public async Task<List<ZoteroItem>> GetItemsByCollectionAsync(string collectionKey)
        {
            using var response = await _httpClient.GetAsync($"api/users/0/collections/{collectionKey}/items");
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<List<ZoteroItem>>())!;
        }

        public async Task<List<ZoteroItem>> GetTopItemsByCollectionAsync(string collectionKey)
        {
            using var response = await _httpClient.GetAsync($"api/users/0/collections/{collectionKey}/items/top");
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync<List<ZoteroItem>>())!;
        }

        public async Task<IEnumerable<ZoteroItem>> GetChildrenByItemAsync(string itemKey)
        {
            using var response = await _httpClient.GetAsync($"api/users/0/items/{itemKey}/children");
            response.EnsureSuccessStatusCode();
            return (await response.Content.ReadFromJsonAsync <ZoteroItem[]>())!;
        } 

        public async Task<Dictionary<string, string>> GetItemTypesAsync()
        {
            using var response = await _httpClient.GetAsync($"api/itemTypes");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            return json.EnumerateArray()
                .ToDictionary(x => x.GetProperty("itemType").GetString()!, x => x.GetProperty("localized").GetString()!);
        }

        public async Task<Dictionary<string, string>> GetItemFieldsAsync()
        {
            using var response = await _httpClient.GetAsync($"api/itemFields");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            return json.EnumerateArray()
                .ToDictionary(x => x.GetProperty("field").GetString()!, x => x.GetProperty("localized").GetString()!);
        }

        public async Task<Dictionary<string, string>> GetItemTypeFieldsAsync(string itemType)
        {
            using var response = await _httpClient.GetAsync($"api/itemTypeFields?itemType={itemType}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            return json.EnumerateArray()
                .ToDictionary(x => x.GetProperty("field").GetString()!, x => x.GetProperty("localized").GetString()!);
        }

        public async Task CreateClippingItem(string title, string publicationTitle, string place, string date, string abstractNote, string collectionKey)
        {
            var item = new
            {
                itemType = "newspaperArticle",
                title,
                publicationTitle,
                date,
                place,
                abstractNote,
                collections = new[] { collectionKey },
                tags = new[]
                {
                    new
                    {
                        tag = "ict: Mention"
                    }
                },
                relations = new { }
            };

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, $"/api/users/0/items");
                request.Headers.Add("Zotero-API-Key", _apiKey);
                var json = JsonSerializer.Serialize(new[] { item });
                request.Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

    }
}
