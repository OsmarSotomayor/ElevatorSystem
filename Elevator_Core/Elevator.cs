using Elevator_Core.Enum;
using Elevator_Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Elevator_Core
{
    public class Elevator: IElevator
    {
        private const int MinFloor = 1;
        private const int MaxFloor = 5;
        private const int DoorOperationTime = 1000; 
        private const int MovingTimePerFloor = 2000; 
        private const int DoorOpenDuration = 3000; 

        public int CurrentFloor { get; private set; } = 1;
        public ElevatorDirection Direction { get; private set; } = ElevatorDirection.None;
        public ElevatorState State { get; private set; } = ElevatorState.Stopped;
        public ElevatorDoorStatus DoorStatus { get; private set; } = ElevatorDoorStatus.Closed;

        private readonly SortedSet<int> _upRequests = new();
        private readonly SortedSet<int> _downRequests = new();
        private readonly HashSet<int> _floorRequests = new();

        private readonly IElevatorTimer _operationTimer;

        public Elevator(IElevatorTimer timer = null)
        {
            _operationTimer = timer ?? new SystemElevatorTimer();
            _operationTimer.Elapsed += OnOperationCompleted;
        }

        public void RequestFloor(int floor)
        {
            ValidateFloor(floor);

            if (floor == CurrentFloor && State == ElevatorState.Stopped && DoorStatus == ElevatorDoorStatus.Closed)
            {
                OpenDoors();
                return;
            }

            _floorRequests.Add(floor);
            ProcessRequests();
        }

        public void CallElevator(int floor, ElevatorDirection direction)
        {
            ValidateFloor(floor);

            if (direction == ElevatorDirection.Up && floor != MaxFloor)
            {
                _upRequests.Add(floor);
            }
            else if (direction == ElevatorDirection.Down && floor != MinFloor)
            {
                _downRequests.Add(floor);
            }

            ProcessRequests();
        }

        private void ValidateFloor(int floor)
        {
            if (floor < MinFloor || floor > MaxFloor)
                throw new ArgumentOutOfRangeException(nameof(floor), $"Floor must be between {MinFloor} and {MaxFloor}");
        }

        private void ProcessRequests()
        {

            if (State != ElevatorState.Stopped && State != ElevatorState.DoorClosing)
                return;

            if (_floorRequests.Contains(CurrentFloor))
            {
                OpenDoors();
                _floorRequests.Remove(CurrentFloor);
                return;
            }

            DetermineDirection();

            if (Direction == ElevatorDirection.Up)
            {
                ProcessUpRequests();
            }
            else if (Direction == ElevatorDirection.Down)
            {
                ProcessDownRequests();
            }
            else if (_floorRequests.Count > 0)
            {
                MoveToFloor(GetNextFloorInDirection());
            }
        }

        private void ProcessUpRequests()
        {
            if (_upRequests.Count > 0 && _upRequests.Min > CurrentFloor)
            {
                MoveToFloor(_upRequests.Min);
                _upRequests.Remove(_upRequests.Min);
            }
            else if (_floorRequests.Any(f => f > CurrentFloor))
            {
                MoveToFloor(_floorRequests.Where(f => f > CurrentFloor).Min());
            }
            else if (_downRequests.Count > 0)
            {
                MoveToFloor(_downRequests.Max);
                _downRequests.Remove(_downRequests.Max);
            }
        }

        private void ProcessDownRequests()
        {
            if (_downRequests.Count > 0 && _downRequests.Max < CurrentFloor)
            {
                MoveToFloor(_downRequests.Max);
                _downRequests.Remove(_downRequests.Max);
            }
            else if (_floorRequests.Any(f => f < CurrentFloor))
            {
                MoveToFloor(_floorRequests.Where(f => f < CurrentFloor).Max());
            }
            else if (_upRequests.Count > 0)
            {
                MoveToFloor(_upRequests.Min);
                _upRequests.Remove(_upRequests.Min);
            }
        }

        private void DetermineDirection()
        {
            if (!HasPendingRequests())
            {
                Direction = ElevatorDirection.None;
                return;
            }

            if (Direction != ElevatorDirection.None && HasRequestsInCurrentDirection())
                return;

            bool hasUpRequests = HasRequestsAbove();
            bool hasDownRequests = HasRequestsBelow();

            if (hasUpRequests && hasDownRequests)
            {
                Direction = Direction != ElevatorDirection.None ? Direction : ElevatorDirection.Up;
            }
            else if (hasUpRequests)
            {
                Direction = ElevatorDirection.Up;
            }
            else if (hasDownRequests)
            {
                Direction = ElevatorDirection.Down;
            }
            else
            {
                Direction = ElevatorDirection.None;
            }
        }

        private bool HasPendingRequests()
        {
            return _upRequests.Count > 0 || _downRequests.Count > 0 || _floorRequests.Count > 0;
        }

        private bool HasRequestsInCurrentDirection()
        {
            return Direction == ElevatorDirection.Up ? HasRequestsAbove() : HasRequestsBelow();
        }

        private bool HasRequestsAbove()
        {
            return _upRequests.Any(f => f > CurrentFloor) || _floorRequests.Any(f => f > CurrentFloor);
        }

        private bool HasRequestsBelow()
        {
            return _downRequests.Any(f => f < CurrentFloor) || _floorRequests.Any(f => f < CurrentFloor);
        }

        private int GetNextFloorInDirection()
        {
            if (Direction == ElevatorDirection.Up)
            {
                return _floorRequests.Where(f => f > CurrentFloor).Min();
            }
            else if (Direction == ElevatorDirection.Down)
            {
                return _floorRequests.Where(f => f < CurrentFloor).Max();
            }

            var closestFloor = _floorRequests.OrderBy(f => Math.Abs(f - CurrentFloor)).First();
            Direction = closestFloor > CurrentFloor ? ElevatorDirection.Up : ElevatorDirection.Down;
            return closestFloor;
        }

        private void MoveToFloor(int targetFloor)
        {
            if (targetFloor == CurrentFloor)
            {
                OpenDoors();
                return;
            }

            Direction = targetFloor > CurrentFloor ? ElevatorDirection.Up : ElevatorDirection.Down;
            State = ElevatorState.Moving;

            int floorsToMove = Math.Abs(targetFloor - CurrentFloor);
            _operationTimer.Interval = floorsToMove * MovingTimePerFloor;
            _operationTimer.Start();

            Console.WriteLine($"Moving {Direction} from floor {CurrentFloor} to floor {targetFloor}...");
            CurrentFloor = targetFloor;
        }

        private void OpenDoors()
        {
            if (DoorStatus == ElevatorDoorStatus.Open || State == ElevatorState.DoorOpening) return;

            State = ElevatorState.DoorOpening;
            _operationTimer.Interval = DoorOperationTime;
            _operationTimer.Start();

            Console.WriteLine($"Opening doors at floor {CurrentFloor}...");
        }

        private void OnOperationCompleted(object sender, System.Timers.ElapsedEventArgs e)
        {
            switch (State)
            {
                case ElevatorState.DoorOpening:
                    CompleteDoorOpening();
                    break;

                case ElevatorState.DoorClosing:
                    CompleteDoorClosing();
                    break;

                case ElevatorState.Moving:
                    CompleteMoving();
                    break;
            }
        }

        private void CompleteDoorOpening()
        {
            DoorStatus = ElevatorDoorStatus.Open;
            State = ElevatorState.Stopped;
            Console.WriteLine($"Doors are now open at floor {CurrentFloor}");

            // Programar cierre automático de puertas
            _operationTimer.Interval = DoorOpenDuration;
            _operationTimer.Start();
            State = ElevatorState.DoorClosing;
        }

        private void CompleteDoorClosing()
        {
            DoorStatus = ElevatorDoorStatus.Closed;
            State = ElevatorState.Stopped;
            Console.WriteLine($"Doors are now closed at floor {CurrentFloor}");
            ProcessRequests();
        }

        private void CompleteMoving()
        {
            State = ElevatorState.Stopped;
            Console.WriteLine($"Arrived at floor {CurrentFloor}");
            OpenDoors();
        }

        public void DisplayStatus()
        {
            Console.WriteLine("\n=== ELEVATOR STATUS ===");
            Console.WriteLine($"Current Floor: {CurrentFloor}");
            Console.WriteLine($"State: {State}");
            Console.WriteLine($"Direction: {Direction}");
            Console.WriteLine($"Doors: {DoorStatus}");
            Console.WriteLine($"Up Requests: {string.Join(", ", _upRequests)}");
            Console.WriteLine($"Down Requests: {string.Join(", ", _downRequests)}");
            Console.WriteLine($"Floor Requests: {string.Join(", ", _floorRequests)}");
            Console.WriteLine("======================\n");
        }

        public IEnumerable<int> GetPendingUpRequests()
        {
            return new List<int>(_upRequests);
        }

        public IEnumerable<int> GetPendingDownRequests()
        {
            return new List<int>(_downRequests);
        }

        public IEnumerable<int> GetPendingFloorRequests()
        {
            return new List<int>(_floorRequests);
        }
    }
}
