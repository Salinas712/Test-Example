using MAUI_Test.Models;
using Newtonsoft.Json;

namespace MAUI_Test.Services;

public class APiConnection
{
    private readonly HttpClient _client = new HttpClient();
    private const string ApiUrl = "https://jsonplaceholder.typicode.com/posts";

    public async Task<List<User>> GetAllData()
    {
        var result =  await _client.GetAsync(ApiUrl);
        if (result.IsSuccessStatusCode)
        {
            string json = result.Content.ReadAsStringAsync().Result;
            return JsonConvert.DeserializeObject<List<User>>(json);
        }
        return new List<User>();
    }

}