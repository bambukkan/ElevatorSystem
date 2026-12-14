
public class ElevatorEntity
{
    public Guid Id {get;set;}
    public int CurrentFloor {get;set;} = 1;
    public Direction Direction {get;set;} = Direction.Nowhere;
    public HashSet<int> TargetFloors {get;set;} = new();
    public ElevatorCondition State {get;set;} = ElevatorCondition.Idle;
}
