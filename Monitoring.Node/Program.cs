using Monitoring.Contracts.Interfaces;
using Monitoring.Node.Hubs;
using Monitoring.Node.Services;
using Monitoring.Node.Stores;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
    {
        options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.PayloadSerializerOptions.WriteIndented = builder.Environment.IsDevelopment();
    });

builder.Services.AddSingleton<INodeStateStore, NodeStateStore>();
builder.Services.AddSingleton<RemoteNodeClient>();
builder.Services.AddSingleton<IRemoteNodeClient>(sp => sp.GetRequiredService<RemoteNodeClient>());

builder.Services.AddHostedService<SignalRClientWorker>();
builder.Services.AddHostedService<SensorService>();


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // 1. Запазва оригиналните имена на свойствата (PascalCase вместо camelCase)
        options.JsonSerializerOptions.PropertyNamingPolicy = null;

        // 2. Сериализира Enum стойностите като текст вместо числа (напр. "Active" вместо 1)
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());

        // 3. Игнорира свойства със стойност null, за да не пълни отговора
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

        // 4. Предпазва от безкраен цикъл при релации между обекти (Parent -> Child -> Parent)
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

        // 5. Форматира JSON-а с нови редове и отстъпи (полезно за четене при разработка)
        options.JsonSerializerOptions.WriteIndented = builder.Environment.IsDevelopment();
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.MapHub<MonitoringHub>("/monitoring");

app.MapControllers();

app.Run();
