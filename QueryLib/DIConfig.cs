using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using QueryLib.Client.gRPC;
using QueryLib.Client.http;
using QueryLib.Options;
using QueryLib.UseCases;

namespace QueryLib;

public static class DIConfig
{
    public static void AddQueryLib(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OptionConfiguration>(configuration.GetSection(nameof(OptionConfiguration)));

        var option = configuration.GetSection(nameof(OptionConfiguration)).Get<OptionConfiguration>();

        services.AddHttpClient<IHttpClientHandler, Client.http.HttpClientHandler>(client =>
        {
            client.BaseAddress = new Uri(option?.URL ?? "default");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.Timeout = TimeSpan.FromSeconds(30);
        })
            .AddPolicyHandler(GetRetryPolicy()) 
            .AddPolicyHandler(GetCircuitBreakerPolicy());


        services.AddGrpcClient<Sms.Test.SmsTestService.SmsTestServiceClient>(options =>
        {
            var grpcUrl = option?.GrpcURL;
            options.Address = new Uri(grpcUrl ?? "default");
        });
        services.AddScoped<IgRPCClientHandler, gRPCClientHandler>();

        services.AddScoped<ICommandQuerySend, CommandQuerySend>();
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.NotFound)
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }

    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));
    }
}
