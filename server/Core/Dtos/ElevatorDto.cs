
public record ElevatorResponse(
    Guid Id,
    int CurrentFloor,
    Direction Direction,
    List<int> TargetFloors,
    ElevatorCondition State
);