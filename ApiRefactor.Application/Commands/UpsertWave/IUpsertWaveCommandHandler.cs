namespace ApiRefactor.Application.Commands.UpsertWave
{
    public interface IUpsertWaveCommandHandler
    {
        Task Handle(UpsertWaveCommand command);
    }
}
