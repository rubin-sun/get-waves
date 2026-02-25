namespace ApiRefactor.Application.Queries.GetWaves
{
    public sealed record GetWavesQuery(DateTime? lastWaveDate, Guid? lastWaveId, int limit);
}
