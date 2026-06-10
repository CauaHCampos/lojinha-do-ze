using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.SetIsOriginAllowed(origin => true)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var usuarioUrl = builder.Configuration["services:usuario-api:http:0"]
    ?? builder.Configuration["services:usuario-api:https:0"]
    ?? "http://localhost:5132";

var produtoUrl = builder.Configuration["services:produto-api:http:0"]
    ?? builder.Configuration["services:produto-api:https:0"]
    ?? "http://localhost:5190";

var pedidoUrl = builder.Configuration["services:pedido-api:http:0"]
    ?? builder.Configuration["services:pedido-api:https:0"]
    ?? "http://localhost:5056";

var pagamentoUrl = builder.Configuration["services:pagamento-api:http:0"]
    ?? builder.Configuration["services:pagamento-api:https:0"]
    ?? "http://localhost:5257";

builder.Configuration["ReverseProxy:Clusters:usuario-api-cluster:Destinations:destination1:Address"] = usuarioUrl;
builder.Configuration["ReverseProxy:Clusters:produto-api-cluster:Destinations:destination1:Address"] = produtoUrl;
builder.Configuration["ReverseProxy:Clusters:pedido-api-cluster:Destinations:destination1:Address"] = pedidoUrl;
builder.Configuration["ReverseProxy:Clusters:pagamento-api-cluster:Destinations:destination1:Address"] = pagamentoUrl;
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

app.UseMiddleware<LojinhaDoZe.Gateway.GatewayErrorMiddleware>();

app.UseCors("AllowFrontend");

app.MapDefaultEndpoints();

app.MapReverseProxy();

app.Run();
