using Newtonsoft.Json;

namespace MAUI_Test.Models;

public partial class User
{
    [JsonProperty("userId")]
    public string userId { get; set; }
    [JsonProperty("id")]
    public string id { get; set; }
    [JsonProperty("title")]
    public string title { get; set; }
    [JsonProperty("body")]
    public string body { get; set; }
}