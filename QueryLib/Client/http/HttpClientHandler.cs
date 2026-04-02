using QueryLib.Query;
using QueryLib.Response;
using System.Text.Json;
using System.Text;
using QueryLib.Options;
using Microsoft.Extensions.Options;

namespace QueryLib.Client.http;

public class HttpClientHandler : IHttpClientHandler
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly OptionConfiguration _options;

    public HttpClientHandler(IHttpClientFactory httpClientFactory, IOptions<OptionConfiguration> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public async Task<CommandQueryResponse> SendCommandAsync(CommandQuery commandQuery, CancellationToken token)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();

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
                var response = await client.SendAsync(request, token);

                jsonResponse = await response.Content.ReadAsStringAsync();
            }

            var menuData = JsonSerializer.Deserialize<CommandQueryResponse>(jsonResponse);

            return menuData!;
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
