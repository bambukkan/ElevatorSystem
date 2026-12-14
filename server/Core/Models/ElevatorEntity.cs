
public class ElevatorEntity
{
    public Guid Id {get;set;}
    public int CurrentFloor {get;set;} = 1;
    public Direction Direction {get;set;}
    public List<int> TargetFloors {get;set;} = new();
    public ElevatorCondition State {get;set;}
}
