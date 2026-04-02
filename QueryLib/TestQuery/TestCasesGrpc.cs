using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Moq;
using QueryLib.Client.gRPC;
using QueryLib.UseCases;
using Sms.Test;

namespace TestQuery;

public class TestCasesGrpc
{
    private readonly Mock<CallInvoker> _mockCallInvoker;
    private readonly SmsTestService.SmsTestServiceClient _grpcClient;
    private readonly IgRPCClientHandler _grpcClientHandler;
    private readonly ICommandQuerySend _commandQuerySend;

    public TestCasesGrpc()
    {
        _mockCallInvoker = new Mock<CallInvoker>(MockBehavior.Strict);

        _grpcClient = new SmsTestService.SmsTestServiceClient(_mockCallInvoker.Object);

        _grpcClientHandler = new gRPCClientHandler(_grpcClient);

        _commandQuerySend = new CommandQuerySend(null!, _grpcClientHandler);
    }

    [Fact]
    public async Task GetMenuGrpcAsync_Success_ReturnsMenu()
    {
        // Arrange
        var expectedMenuResponse = new GetMenuResponse
        {
            Success = true,
            ErrorMessage = "",
            MenuItems = {
                new MenuItem { Id = "1", Name = "Пицца", Price = 450, Article = "ART001" },
                new MenuItem { Id = "2", Name = "Суши", Price = 350, Article = "ART002" }
            }
        };

        _mockCallInvoker
            .Setup(x => x.AsyncUnaryCall(
                It.IsAny<Method<BoolValue, GetMenuResponse>>(),
                It.IsAny<string>(),
                It.IsAny<CallOptions>(),
                It.IsAny<BoolValue>()
            ))
            .Returns(new AsyncUnaryCall<GetMenuResponse>(
                Task.FromResult(expectedMenuResponse),
                Task.FromResult(new Metadata()),
                () => Status.DefaultSuccess,
                () => new Metadata(),
                () => { }
            ));

        // Act
        var result = await _commandQuerySend.GetMenuGrpcAsync(true, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal(2, result.MenuItems.Count);
        Assert.Equal("Пицца", result.MenuItems[0].Name);
        Assert.Equal(450, result.MenuItems[0].Price);
    }

    [Fact]
    public async Task GetMenuGrpcAsync_Failure_ReturnsError()
    {
        // Arrange
        var expectedErrorResponse = new GetMenuResponse
        {
            Success = false,
            ErrorMessage = "Failed to load menu",
            MenuItems = { }
        };

        _mockCallInvoker
            .Setup(x => x.AsyncUnaryCall(
                It.IsAny<Method<BoolValue, GetMenuResponse>>(),
                It.IsAny<string>(),
                It.IsAny<CallOptions>(),
                It.IsAny<BoolValue>()
            ))
            .Returns(new AsyncUnaryCall<GetMenuResponse>(
                Task.FromResult(expectedErrorResponse),
                Task.FromResult(new Metadata()),
                () => Status.DefaultSuccess,
                () => new Metadata(),
                () => { }
            ));

        // Act
        var result = await _commandQuerySend.GetMenuGrpcAsync(false, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Equal("Failed to load menu", result.ErrorMessage);
        Assert.Empty(result.MenuItems);
    }

    [Fact]
    public async Task SendOrderGrpcAsync_Success_ReturnsSuccess()
    {
        // Arrange
        var order = new Order
        {
            Id = "test-order-123",
            OrderItems = {
                new OrderItem { Id = "5979224", Quantity = 1 },
                new OrderItem { Id = "9084246", Quantity = 0.408 }
            }
        };

        var expectedResponse = new SendOrderResponse
        {
            Success = true,
            ErrorMessage = ""
        };

        _mockCallInvoker
            .Setup(x => x.AsyncUnaryCall(
                It.IsAny<Method<Order, SendOrderResponse>>(),
                It.IsAny<string>(),
                It.IsAny<CallOptions>(),
                It.IsAny<Order>()
            ))
            .Returns(new AsyncUnaryCall<SendOrderResponse>(
                Task.FromResult(expectedResponse),
                Task.FromResult(new Metadata()),
                () => Status.DefaultSuccess,
                () => new Metadata(),
                () => { }
            ));

        // Act
        var result = await _commandQuerySend.SendOrderGrpcAsync(order, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Empty(result.ErrorMessage);
    }

    [Fact]
    public async Task SendOrderGrpcAsync_Failure_ReturnsError()
    {
        // Arrange
        var order = new Order
        {
            Id = "test-order-456",
            OrderItems = { new OrderItem { Id = "1", Quantity = 10 } }
        };

        var expectedResponse = new SendOrderResponse
        {
            Success = false,
            ErrorMessage = "Order processing failed"
        };

        _mockCallInvoker
            .Setup(x => x.AsyncUnaryCall(
                It.IsAny<Method<Order, SendOrderResponse>>(),
                It.IsAny<string>(),
                It.IsAny<CallOptions>(),
                It.IsAny<Order>()
            ))
            .Returns(new AsyncUnaryCall<SendOrderResponse>(
                Task.FromResult(expectedResponse),
                Task.FromResult(new Metadata()),
                () => Status.DefaultSuccess,
                () => new Metadata(),
                () => { }
            ));

        // Act
        var result = await _commandQuerySend.SendOrderGrpcAsync(order, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.Success);
        Assert.Equal("Order processing failed", result.ErrorMessage);
    }

    [Fact]
    public async Task GetMenuGrpcAsync_WithRefreshCache_ReflectsInRequest()
    {
        // Arrange
        bool? passedRefreshValue = null;
        var expectedResponse = new GetMenuResponse { Success = true };

        _mockCallInvoker
            .Setup(x => x.AsyncUnaryCall(
                It.IsAny<Method<BoolValue, GetMenuResponse>>(),
                It.IsAny<string>(),
                It.IsAny<CallOptions>(),
                It.Is<BoolValue>(request => CheckRequest(request, out passedRefreshValue))
            ))
            .Returns(new AsyncUnaryCall<GetMenuResponse>(
                Task.FromResult(expectedResponse),
                Task.FromResult(new Metadata()),
                () => Status.DefaultSuccess,
                () => new Metadata(),
                () => { }
            ));

        // Act
        await _commandQuerySend.GetMenuGrpcAsync(true, CancellationToken.None);

        // Assert
        Assert.True(passedRefreshValue);
    }

    [Fact]
    public async Task SendOrderGrpcAsync_WithNullOrder_ShouldNotThrow()
    {
        // Arrange
        var expectedResponse = new SendOrderResponse { Success = false, ErrorMessage = "Order is null" };

        _mockCallInvoker
            .Setup(x => x.AsyncUnaryCall(
                It.IsAny<Method<Order, SendOrderResponse>>(),
                It.IsAny<string>(),
                It.IsAny<CallOptions>(),
                It.IsAny<Order>()
            ))
            .Returns(new AsyncUnaryCall<SendOrderResponse>(
                Task.FromResult(expectedResponse),
                Task.FromResult(new Metadata()),
                () => Status.DefaultSuccess,
                () => new Metadata(),
                () => { }
            ));

        // Act 
        var result = await _commandQuerySend.SendOrderGrpcAsync(null!, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.Success);
    }

    private static bool CheckRequest(BoolValue request, out bool? passedRefreshValue)
    {
        passedRefreshValue = request.Value;
        return true;
    }
}