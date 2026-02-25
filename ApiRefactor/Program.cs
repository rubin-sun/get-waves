using ApiRefactor.Application;
using ApiRefactor.Contracts;
using ApiRefactor.Infrastructure;
using ApiRefactor.Models;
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
        if (limit <= 0 || limit > 50)
            return Results.BadRequest("Limit must be greater than 0 and less than or equal to 50");

        var waves = waveService.GetWavesWithPagination(lastWaveDate, lastWaveId, limit);
        return Results.Ok(waves);
    })
    .WithName("GetWavesWithPagination")
    .WithOpenApi();

app.MapGet("/api/wave/{id}", (Guid id, IWaveService waveService) =>
        waveService.GetWaveById(id) ?? new Wave(Guid.Empty, null, default))
    .WithName("GetWaveById")
    .WithOpenApi();

app.MapPost("/api/wave", (WaveUpsertRequest wave, IWaveService waveService) => 
    {
        waveService.UpsertWave(new UpsertWaveCommand
        {
            Id = wave.Id,
            Name = wave.Name,
            WaveDate = wave.WaveDate
        });
    })
    .WithName("UpsertWave")
    .WithOpenApi();

app.Run();
