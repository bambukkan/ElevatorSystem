public abstract record ElevatorCommand();

public record ChangeToMaintenance(Guid ElevatorId) : ElevatorCommand;
public record ChangeFromMaintenance(Guid ElevatorId) : ElevatorCommand;
public record CallElevator(int CallFloor) : ElevatorCommand;
public record PickFloor(Guid ElevatorId,int Floor) : ElevatorCommand;