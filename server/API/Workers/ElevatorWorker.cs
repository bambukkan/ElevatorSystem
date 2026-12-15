
using System.Threading.Channels;

public class ElevatorWorker : BackgroundService
{
    private readonly ChannelReader<ElevatorCommand> reader;
    private readonly DispatcherService dispatcherService;
    private readonly ElevatorService elevatorService;
    private readonly DispatcherEntity dispatcher;
    private readonly ILogger<ElevatorWorker> logger;

    public ElevatorWorker(Channel<ElevatorCommand> channel,
    DispatcherService _dispatcherService,
    ElevatorService _elevatorService,
    DispatcherEntity _dispatcher,
    ILogger<ElevatorWorker> _logger)
    {
        reader = channel.Reader;
        dispatcherService = _dispatcherService;
        elevatorService = _elevatorService;
        dispatcher = _dispatcher;
        logger = _logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

        while(await timer.WaitForNextTickAsync(stoppingToken))
        {
            lock(dispatcher.SyncLock){
                while(reader.TryRead(out var command))
                {
                    try{
                        switch (command)
                        {
                            case ChangeToMaintenance cmd:
                                var elevator = dispatcher.Elevators.FirstOrDefault(e => e.Id == cmd.ElevatorId);
                                if(elevator == null)
                                {
                                    throw new Exception("Лифта не существует");
                                }
                                elevatorService.ChangeToMaintenance(elevator);
                                break;
                            case ChangeFromMaintenance cmd:
                                elevator = dispatcher.Elevators.FirstOrDefault(e => e.Id == cmd.ElevatorId);
                                if(elevator == null)
                                {
                                    throw new Exception("Лифта не существует");
                                }
                                elevatorService.ChangeFromMaintenance(elevator);
                                break;
                            case CallElevator cmd:
                                dispatcherService.ElevatorSelection(dispatcher,cmd.CallFloor);
                                break;
                            case PickFloor cmd:
                                elevator = dispatcher.Elevators.FirstOrDefault(e => e.Id == cmd.ElevatorId);
                                if(elevator == null)
                                {
                                    throw new Exception("Лифта не существует");
                                }
                                elevatorService.PickFloor(elevator,cmd.Floor);
                                break;
                            default:
                                throw new Exception("Данной команды не существует");
                        }
                    }
                    catch(Exception ex)
                    {
                        logger.LogWarning(ex, "Ошибка при обработке {Command}", command);
                    }
                }
                foreach(var elevator in dispatcher.Elevators)
                {
                    elevatorService.Step(elevator);
                }
            }
        }
    }
}