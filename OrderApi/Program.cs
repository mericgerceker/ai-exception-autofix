var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<OrderRepository>();
builder.Services.AddScoped<OrderService>();

builder.Services.AddSingleton(Channel.CreateUnbounded<ErrorContext>());
builder.Services.AddSingleton<ErrorContextBuilder>();
builder.Services.AddSingleton<AiFixClient>();
builder.Services.AddHostedService<AutoFixWorker>();
builder.Services.AddExceptionHandler<AiExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.MapGet("/orders/{id:int}", (int id, OrderService service) => service.GetSummary(id));

app.Run();
