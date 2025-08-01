using Elevator_Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elevator_Core.Interfaces
{
    public interface IElevator
    {
        int CurrentFloor { get; }
        ElevatorDirection Direction { get; }
        ElevatorState State { get; }
        ElevatorDoorStatus DoorStatus { get; }
        void RequestFloor(int floor);
        void CallElevator(int floor, ElevatorDirection direction);
        IEnumerable<int> GetPendingUpRequests();
        IEnumerable<int> GetPendingDownRequests();
        IEnumerable<int> GetPendingFloorRequests();
    }
}
