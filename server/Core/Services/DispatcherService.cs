
using Microsoft.Extensions.Options;

public class DispatcherService
{
    private readonly BuildingOptions buildingOptions;
    private readonly ElevatorService elevatorService;
    public DispatcherService(IOptions<BuildingOptions> _buildingOptions,
        ElevatorService _elevatorService)
    {
        buildingOptions = _buildingOptions.Value;
        elevatorService = _elevatorService;
    }
    public void ElevatorSelection(DispatcherEntity dispatcher, int targetFloor)
    {
        if(targetFloor > buildingOptions.MaxFloor ||  targetFloor < buildingOptions.MinFloor)
        {
            throw new Exception("Целевой этаж не находится в нужном диапазоне этажей");
        }
        int minCost = int.MaxValue;
        ElevatorEntity bestElevator = null!; 
        for(int i =0;i < dispatcher.Elevators.Count;i++)
        {
            var elevator = dispatcher.Elevators[i];
            if(elevator.State == ElevatorCondition.Maintenance){ continue; }
            var cost = int.MaxValue;
            if(elevator.TargetFloors.Count == 0 || elevator.Direction == Direction.Nowhere)
            {
                cost = Math.Abs(targetFloor - elevator.CurrentFloor);
            }
            else
            {
                if(elevator.Direction == Direction.Up)
                {
                    if(elevator.CurrentFloor < targetFloor)
                    {
                        cost = Math.Abs(targetFloor - elevator.CurrentFloor);
                    }
                    else
                    {
                        cost = elevator.TargetFloors.Max() - elevator.CurrentFloor  + elevator.TargetFloors.Max() - targetFloor;
                    }
                }
                if(elevator.Direction == Direction.Down)
                {
                    if(elevator.CurrentFloor > targetFloor)
                    {
                        cost = Math.Abs(targetFloor - elevator.CurrentFloor);
                    }
                    else
                    {
                        cost = elevator.CurrentFloor - elevator.TargetFloors.Min() + targetFloor - elevator.TargetFloors.Min();
                    }
                }

            }
            if(cost < minCost)
            {
                minCost = cost;
                bestElevator = elevator;
            }
            else if(cost == minCost)
            {
                if(elevator.State == ElevatorCondition.Idle && bestElevator.State != ElevatorCondition.Idle)
                {
                    bestElevator = elevator;
                }
            }
        }
        if(bestElevator == null)
        {
            throw new Exception("Все элеваторы находятся в ремонте");
        }
        elevatorService.CallElevator(bestElevator,targetFloor);
    }
}