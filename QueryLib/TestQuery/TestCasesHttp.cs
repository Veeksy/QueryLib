using Microsoft.Extensions.Options;
using Moq;
using QueryLib.Client.http;
using QueryLib.Options;
using QueryLib.Query;
using QueryLib.UseCases;

namespace TestQuery;

public class TestCasesHttp
{
    private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
    private readonly Mock<HttpMessageHandler> _handlerMock;

    private readonly IHttpClientHandler _clientHandler;
    private readonly ICommandQuerySend _commandQuerySend;

    public TestCasesHttp()
    {
        _handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
        _httpClientFactoryMock = new Mock<IHttpClientFactory>();

        var httpClient = new HttpClient(_handlerMock.Object)
        {
            BaseAddress = new Uri("http://localhost/")
        };

        _httpClientFactoryMock
            .Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(httpClient);

        var optionsMock = new Mock<IOptions<OptionConfiguration>>();
        optionsMock.Setup(x => x.Value).Returns(new OptionConfiguration
        {
            UseMock = true,
            URL = "testAddress"
        });

        _clientHandler = new QueryLib.Client.http.HttpClientHandler(_httpClientFactoryMock.Object, optionsMock.Object);

        _commandQuerySend = new CommandQuerySend(_clientHandler, null!);
    }

    [Fact]
    public async Task SendFirstQuerySuccess()
    {
        // Arrange - default value setup

        // Act

        var result = await _commandQuerySend.GetMenuHttpAsync(null!, CancellationToken.None);

        // Assert

        Assert.Equal("GetMenu", result.Command);
        Assert.NotEmpty(result.Data!.MenuItems!);
        Assert.True(result.Success);
    }

    [Fact]
    public async Task SendFirstQueryError()
    {
        // Arrange
        var command = new CommandQuery() { Command = "GetMenuError" };
        // Act

        var result = await _commandQuerySend.GetMenuHttpAsync(command, CancellationToken.None);

        // Assert

        Assert.Equal("GetMenu", result.Command);
        Assert.False(result.Success);
    }

    [Fact]
    public async Task SendSecondQuerySuccess()
    {
        // Arrange - default value setup

        // Act

        var result = await _commandQuerySend.SendOrderHttpAsync(null!, CancellationToken.None);

        // Assert

        Assert.Equal("SendOrder", result.Command);
        Assert.True(result.Success);
    }

    [Fact]
    public async Task SendSecondQueryError()
    {
        // Arrange 
        var command = new CommandQuery() { Command = "SendOrderError" };
        // Act

        var result = await _commandQuerySend.SendOrderHttpAsync(command, CancellationToken.None);

        // Assert

        Assert.Equal("SendOrder", result.Command);
        Assert.False(result.Success);
    }
}