using Microsoft.Extensions.Options;

public class ElevatorServiceTests
{
    private static ElevatorService CreateService() =>
        new(Options.Create(new BuildingOptions { MinFloor = 1, MaxFloor = 16 }));

    [Fact]
    public void First_one_floor_called_then_second_floor()
    {
        var service = CreateService();
        var elevator = new ElevatorEntity(){ Id = Guid.NewGuid() };

        service.CallElevator(elevator,4);
        service.Step(elevator); 
        service.Step(elevator); 
        service.CallElevator(elevator,3);
        service.Step(elevator);

        Assert.Equal(ElevatorCondition.DoorsOpening,elevator.State);
        Assert.Equal(3,elevator.CurrentFloor);
    }
    [Fact]
    public void first_up_then_down()
    {
        var service = CreateService();
        var elevator = new ElevatorEntity(){ Id = Guid.NewGuid(),
        CurrentFloor = 3 };

        service.CallElevator(elevator,4);
        service.Step(elevator); 
        service.CallElevator(elevator,1);
        service.Step(elevator); // 4
        service.Step(elevator); // doorsopening
        service.Step(elevator); // doorsopen
        service.Step(elevator); // doorsclosing
        service.Step(elevator); 
        service.Step(elevator); 
        service.Step(elevator); 

        Assert.Equal(ElevatorCondition.DoorsOpening,elevator.State);
        Assert.Equal(1,elevator.CurrentFloor);
    }
    [Fact]
    public void DoorsOpeningAfterClosing()
    {
        var service = CreateService();
        var elevator = new ElevatorEntity(){ Id = Guid.NewGuid(),
        CurrentFloor = 3 };

        service.CallElevator(elevator,4);
        service.Step(elevator); 
        service.Step(elevator); // 4
        service.Step(elevator); 
        service.Step(elevator); //doorsclosing
        Assert.Equal(ElevatorCondition.DoorsClosing, elevator.State);
        service.CallElevator(elevator,4);
        service.Step(elevator); 

        Assert.Equal(ElevatorCondition.DoorsOpening,elevator.State);
        Assert.Equal(4,elevator.CurrentFloor);
    }
    [Fact]
    public void CallElevatorWhenStateMaintenance()
    {
        var service = CreateService();
        var elevator = new ElevatorEntity(){ Id = Guid.NewGuid(),
        State = ElevatorCondition.Maintenance };

        Assert.Throws<Exception>(() => service.CallElevator(elevator,3));
    }
}