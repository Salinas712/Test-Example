using MAUI_Test.Models;
using Newtonsoft.Json;

namespace MAUI_Test.Services;

public class APiConnection
{
    private HttpClient _client = new HttpClient();
    private string URL_API = "https://jsonplaceholder.typicode.com/posts";

    public async Task<List<User>> GetAllData()
    {
        var result =  await _client.GetAsync(URL_API);

        if (result.IsSuccessStatusCode)
        {
            string json = result.Content.ReadAsStringAsync().Result;
            // [Json]
            return JsonConvert.DeserializeObject<List<User>>(json);//Error
            
        }
        return new List<User>();
    }

}