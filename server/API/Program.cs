using System.Threading.Channels;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.Configure<BuildingOptions>(builder.Configuration.GetSection("BuildingOptions"));

builder.Services.AddSingleton(_ =>
    Channel.CreateUnbounded<ElevatorCommand>(new UnboundedChannelOptions
    {
        SingleReader = true
    }));

builder.Services.AddSingleton(_ => new DispatcherEntity
{
    Id = Guid.NewGuid(),
    Elevators =
    [
        new ElevatorEntity { Id = Guid.NewGuid() },
        new ElevatorEntity { Id = Guid.NewGuid() },
        new ElevatorEntity { Id = Guid.NewGuid() }
    ]
});
builder.Services.AddSingleton<ElevatorService>(); 
builder.Services.AddSingleton<DispatcherService>();

builder.Services.AddHostedService<ElevatorWorker>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();
