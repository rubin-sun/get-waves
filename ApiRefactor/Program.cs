using ApiRefactor.Application;
using ApiRefactor.Application.Commands.UpsertWave;
using ApiRefactor.Application.Queries.GetWaveById;
using ApiRefactor.Application.Queries.GetWaves;
using ApiRefactor.Contracts;
using ApiRefactor.Domain;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/api/getwaves", async (IGetWavesQueryHandler queryHandler, DateTime? lastWaveDate, Guid? lastWaveId, int limit) =>
    {
        if (limit <= 0 || limit > 50)
            return Results.BadRequest("Limit must be greater than 0 and less than or equal to 50");

        var waves = await queryHandler.Handle(new GetWavesQuery(lastWaveDate, lastWaveId, limit));
        return Results.Ok(waves);
    })
    .WithName("GetWavesWithPagination")
    .WithOpenApi();

app.MapGet("/api/wave/{id}", async (Guid id, IGetWaveByIdQueryHandler queryHandler) =>
        await queryHandler.Handle(new GetWaveByIdQuery(id)) ?? new Wave(Guid.Empty, null, default))
    .WithName("GetWaveById")
    .WithOpenApi();

app.MapPost("/api/wave", async (WaveUpsertRequest wave, IUpsertWaveCommandHandler commandHandler) =>
    {
        await commandHandler.Handle(new UpsertWaveCommand
        {
            Id = wave.Id,
            Name = wave.Name,
            WaveDate = wave.WaveDate
        });
    })
    .WithName("UpsertWave")
    .WithOpenApi();

app.Run();
