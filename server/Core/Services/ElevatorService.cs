
public class ElevatorService
{
    public void PickFloor(ElevatorEntity elevator,int pickFloor)
    {
        elevator.TargetFloors.Add(pickFloor);
        if(elevator.Direction == Direction.Nowhere) // тобишь случай когда не выбрали на какой этаж ехать
        {
            if(pickFloor > elevator.CurrentFloor)
            {
                elevator.Direction = Direction.Up;
            }
            else
            {
                elevator.Direction = Direction.Down;
                
            }    
        }
    }
    public void CallElevator(ElevatorEntity elevator, // это вызов лифта снаружи с какого то этажа
        int callFloor)
    {
        if(callFloor == elevator.CurrentFloor)
        {
            Arrived(elevator);
        }
        else
        {
            elevator.TargetFloors.Add(callFloor);
        }

    }

    public void Arrived(ElevatorEntity elevator) // что происходит когда прибыл лифт
    {
        elevator.State = ElevatorCondition.DoorsOpening;
        Thread.Sleep(1);
        elevator.State = ElevatorCondition.DoorsOpen;
        Thread.Sleep(1);
        elevator.State = ElevatorCondition.DoorsClosing;
        if (elevator.TargetFloors.Contains(elevator.CurrentFloor))
        {
            elevator.TargetFloors.Remove(elevator.CurrentFloor);
        }
    }
}
