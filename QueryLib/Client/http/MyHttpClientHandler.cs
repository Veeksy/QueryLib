using QueryLib.Query;
using QueryLib.Response;
using System.Text.Json;
using System.Text;
using QueryLib.Options;
using Microsoft.Extensions.Options;

namespace QueryLib.Client.http;

public class MyHttpClientHandler : IMyHttpClientHandler 
{
    private readonly HttpClient _httpClient;
    private readonly OptionConfiguration _options;

    public MyHttpClientHandler(HttpClient httpClient, IOptions<OptionConfiguration> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<CommandQueryResponse<T>> SendCommandAsync<T>(CommandQuery commandQuery, CancellationToken token) where T : class
    {
        try
        {
            var json = JsonSerializer.Serialize(commandQuery);

            var request = new HttpRequestMessage(HttpMethod.Post, _options.URL)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };

            string jsonResponse;

            if (_options.UseMock)
            {
                var mockPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MockDataResponse", $"{commandQuery.Command}.json");

                jsonResponse = await File.ReadAllTextAsync(mockPath);
            }
            else
            {
                var response = await _httpClient.SendAsync(request, token);

                jsonResponse = await response.Content.ReadAsStringAsync();
            }

            var menuData = JsonSerializer.Deserialize<CommandQueryResponse<T>>(jsonResponse);

            return menuData!;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
