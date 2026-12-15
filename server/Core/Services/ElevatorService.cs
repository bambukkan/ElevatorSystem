
using Microsoft.Extensions.Options;

public class ElevatorService
{
    private readonly BuildingOptions buildingOptions;
    public ElevatorService(IOptions<BuildingOptions> _buildingOptions)
    {
        buildingOptions = _buildingOptions.Value;
    }
    public void Step(ElevatorEntity elevator)
    {
        if(elevator.State != ElevatorCondition.Maintenance){
            if(elevator.State == ElevatorCondition.Idle)
            {
                if (elevator.TargetFloors.Contains(elevator.CurrentFloor))
                {
                    elevator.State = ElevatorCondition.DoorsOpening;
                    elevator.TargetFloors.Remove(elevator.CurrentFloor);
                }
                else if(elevator.TargetFloors.Count > 0)
                {
                    Run(elevator);
                }
            }
            else if(elevator.State == ElevatorCondition.Moving)
            {
                if(elevator.Direction == Direction.Up){elevator.CurrentFloor++;}
                if(elevator.Direction == Direction.Down){elevator.CurrentFloor--;}
                if (elevator.TargetFloors.Contains(elevator.CurrentFloor))
                {
                    elevator.State = ElevatorCondition.DoorsOpening;
                    elevator.TargetFloors.Remove(elevator.CurrentFloor);
                }
            }
            else if(elevator.State == ElevatorCondition.DoorsOpening)
            {
                elevator.State = ElevatorCondition.DoorsOpen;
            }
            else if(elevator.State == ElevatorCondition.DoorsOpen)
            {
                elevator.State = ElevatorCondition.DoorsClosing;
            }
            else if(elevator.State == ElevatorCondition.DoorsClosing)
            {
                if(elevator.TargetFloors.Count == 0)
                {
                    elevator.State = ElevatorCondition.Idle;
                    elevator.Direction = Direction.Nowhere;
                }
                else
                {
                    if (elevator.TargetFloors.Contains(elevator.CurrentFloor))
                    {
                        elevator.State = ElevatorCondition.DoorsOpening;
                        elevator.TargetFloors.Remove(elevator.CurrentFloor);
                    }
                    else{
                        Run(elevator);
                    }
                }
            }
        }
    }
    public void Run(ElevatorEntity elevator) // запуск лифта в движение
    {
        elevator.State = ElevatorCondition.Moving;
        if(elevator.Direction == Direction.Up)
        {
            if(!elevator.TargetFloors.Any(tf => tf > elevator.CurrentFloor))
            {
                elevator.Direction = Direction.Down;
            }
        }
        else if(elevator.Direction == Direction.Down)
        {
            if(!elevator.TargetFloors.Any(tf => tf < elevator.CurrentFloor))
            {
                elevator.Direction = Direction.Up;
            }
        }
        else
        {
            if(elevator.TargetFloors.FirstOrDefault() > elevator.CurrentFloor)
            {
                elevator.Direction = Direction.Up;
            }
            else
            {
                elevator.Direction = Direction.Down;
            }
        }
    }
    public void ChangeToMaintenance(ElevatorEntity elevator)
    {
        elevator.TargetFloors.Clear();
        if(elevator.State == ElevatorCondition.DoorsClosing ||
        elevator.State == ElevatorCondition.DoorsOpening ||
        elevator.State == ElevatorCondition.DoorsOpen)
        {      
            while(elevator.State != ElevatorCondition.Idle)
            {
                Step(elevator);
            }
           
        }
        elevator.State = ElevatorCondition.Maintenance;
        elevator.Direction = Direction.Nowhere;
    }
    public void ChangeFromMaintenance(ElevatorEntity elevator)
    {
        if(elevator.State == ElevatorCondition.Maintenance)
        {
            elevator.State = ElevatorCondition.Idle;
        }
        else
        {
            throw new("Лифт не в ремонте");
        }
    }
    public void CallElevator(ElevatorEntity elevator, // это вызов лифта снаружи с какого то этажа
        int callFloor)
    {
        AddTarget(elevator, callFloor);
    }
    public void PickFloor(ElevatorEntity elevator,int pickFloor)
    {
        AddTarget(elevator, pickFloor);
    }
    private void AddTarget(ElevatorEntity elevator,int floor)
    {
        if(elevator.State == ElevatorCondition.Maintenance)
        {
            throw new("Лифт в ремонте");
        }
        if(floor < buildingOptions.MinFloor || floor > buildingOptions.MaxFloor)
        {
            throw new(); // заглушка
        }
        elevator.TargetFloors.Add(floor);
    }
}
