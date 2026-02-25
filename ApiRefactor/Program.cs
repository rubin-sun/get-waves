using ApiRefactor.Application;
using ApiRefactor.Contracts;
using ApiRefactor.Infrastructure;
using ApiRefactor.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.SectionName));
builder.Services.AddScoped<ISqliteConnectionFactory, SqliteConnectionFactory>();
builder.Services.AddScoped<IWaveRepository, SqliteWaveRepository>();
builder.Services.AddScoped<IWaveService, WaveService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/wave", (IWaveService waveService) => waveService.GetWaves())
    .WithName("GetWaves")
    .WithOpenApi();

app.MapGet("/api/wave/{id}", (Guid id, IWaveService waveService) => waveService.GetWaveById(id))
    .WithName("GetWaveById")
    .WithOpenApi();

app.MapPost("/api/wave", (WaveUpsertRequest wave, IWaveService waveService) => { waveService.UpsertWave(wave); })
    .WithName("UpsertWave")
    .WithOpenApi();

app.Run();
