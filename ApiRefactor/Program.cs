using ApiRefactor.Application;
using ApiRefactor.Contracts;
using ApiRefactor.Infrastructure;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddWaveDependencies(builder.Configuration);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/getwaves", (DateTime? lastWaveDate, int? lastWaveId, int limit, IWaveService waveService) =>
{
    if (limit <= 0)
        return Results.BadRequest("Limit must be greater than 0");

    var waves = waveService.GetWavesWithPagination(lastWaveDate, lastWaveId, limit);
    return Results.Ok(waves);
})
    .WithName("GetWavesWithPagination")
    .WithOpenApi();

app.MapGet("/api/wave/{id}", (Guid id, IWaveService waveService) => waveService.GetWaveById(id))
    .WithName("GetWaveById")
    .WithOpenApi();

app.MapPost("/api/wave", (WaveUpsertRequest wave, IWaveService waveService) => { waveService.UpsertWave(wave); })
    .WithName("UpsertWave")
    .WithOpenApi();

app.Run();
