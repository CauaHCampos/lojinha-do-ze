var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImage("postgres", "latest")
    .WithHostPort(64527)
    .AddDatabase("lojinhadoze");

var rabbitmq = builder.AddRabbitMQ("rabbitmq")
    .WithManagementPlugin();

var usuarioApi = builder.AddProject("usuario-api", "../usuario-api/usuario.api/usuario.api.csproj")
    .WithReference(postgres);

var produtoApi = builder.AddProject("produto-api", "../produto-api/produto.api/produto.api.csproj")
    .WithReference(postgres)
    .WithReference(rabbitmq);

var pagamentoApi = builder.AddProject("pagamento-api", "../pagamento-api/pagamento.api/pagamento.api.csproj")
    .WithReference(postgres)
    .WithReference(rabbitmq);

var pedidoApi = builder.AddProject("pedido-api", "../pedido-api/pedido.api/pedido.api.csproj")
    .WithReference(postgres)
    .WithReference(rabbitmq);

var gateway = builder.AddProject("gateway", "../LojinhaDoZe.Gateway/LojinhaDoZe.Gateway.csproj")
    .WithReference(usuarioApi)
    .WithReference(produtoApi)
    .WithReference(pagamentoApi)
    .WithReference(pedidoApi);

builder.AddNpmApp("frontend", "../../lojinha-do-ze-frontend", "dev")
    .WithReference(gateway)
    .WithEnvironment("NEXT_PUBLIC_API_URL", gateway.GetEndpoint("https"))
    .WithHttpEndpoint(env: "PORT");

builder.Build().Run();
