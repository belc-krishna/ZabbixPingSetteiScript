using System.Text;
using Newtonsoft.Json;

public class ZabbixClient
{
    private readonly HttpClient _client = new HttpClient();
    private readonly string _url;
    public string? AuthToken { get; private set; }

    public ZabbixClient(string url) => _url = url;

    public async Task<bool> Login(string user, string password)
    {
        var result = await SendRequest("user.login", new { user, password }, false);
        AuthToken = result?.ToString();
        return !string.IsNullOrEmpty(AuthToken);
    }

    public async Task<dynamic?> SendRequest(string method, object @params, bool useAuth = true)
    {
        var payload = new
        {
            jsonrpc = "2.0",
            method = method,
            @params = @params,
            id = 1,
            auth = useAuth ? AuthToken : null
        };

        var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json-rpc");
        var response = await _client.PostAsync(_url, content);
        var responseString = await response.Content.ReadAsStringAsync();
        dynamic result = JsonConvert.DeserializeObject(responseString)!;

        if (result.error != null) throw new Exception(result.error.data.ToString());
        return result.result;
    }
}