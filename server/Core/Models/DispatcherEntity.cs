
public class DispatcherEntity
{
    public Guid Id {get;set;}
    public List<ElevatorEntity> Elevators {get;set;} = new(); 
    public Lock SyncLock { get; } = new();
}