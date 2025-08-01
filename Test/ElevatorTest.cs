using Elevator_Core;
using Elevator_Core.Enum;
using Elevator_Core.Interfaces;

namespace Test
{
    public class ElevatorTest :IDisposable
    {
        private readonly Elevator _elevator;
        private readonly MockElevatorTimer _mockTimer;

        public ElevatorTest()
        {
            _mockTimer = new MockElevatorTimer();
            _elevator = new Elevator(_mockTimer);
        }

        public void Dispose()
        {
            // Limpiar el elevador después de cada prueba
            _elevator.GetType().GetMethod("ForceSetStateForTesting",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?
                .Invoke(_elevator, new object[] { ElevatorState.Stopped, 1, ElevatorDoorStatus.Closed });
        }

        #region Constructor Tests
        [Fact]
        public void Constructor_ShouldInitializeCorrectly()
        {
            Assert.Equal(1, _elevator.CurrentFloor);
            Assert.Equal(ElevatorDirection.None, _elevator.Direction);
            Assert.Equal(ElevatorState.Stopped, _elevator.State);
            Assert.Equal(ElevatorDoorStatus.Closed, _elevator.DoorStatus);
            Assert.Empty(_elevator.GetPendingUpRequests());
            Assert.Empty(_elevator.GetPendingDownRequests());
            Assert.Empty(_elevator.GetPendingFloorRequests());
        }
        #endregion

        #region RequestFloor Tests
        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void RequestFloor_ShouldThrow_WhenFloorOutOfRange(int invalidFloor)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _elevator.RequestFloor(invalidFloor));
        }

        [Fact]
        public void RequestFloor_ShouldAddRequest_WhenRequestingDifferentFloor()
        {
            // Act
            _elevator.RequestFloor(3);

            // Assert
            Assert.Contains(3, _elevator.GetPendingFloorRequests());
        }
        #endregion

        #region CallElevator Tests
        [Theory]
        [InlineData(0)]
        [InlineData(6)]
        public void CallElevator_ShouldThrow_WhenFloorOutOfRange(int invalidFloor)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                _elevator.CallElevator(invalidFloor, ElevatorDirection.Up));
        }


        [Fact]
        public void CallElevator_ShouldAddDownRequest_WhenDirectionIsDown()
        {
            // Act
            _elevator.CallElevator(2, ElevatorDirection.Down);

            // Assert
            Assert.Contains(2, _elevator.GetPendingDownRequests());
            Assert.DoesNotContain(2, _elevator.GetPendingUpRequests());
        }

        [Fact]
        public void CallElevator_ShouldNotAddRequest_WhenAtMaxFloorAndDirectionUp()
        {
            // Act
            _elevator.CallElevator(5, ElevatorDirection.Up);

            // Assert
            Assert.DoesNotContain(5, _elevator.GetPendingUpRequests());
        }

        [Fact]
        public void CallElevator_ShouldNotAddRequest_WhenAtMinFloorAndDirectionDown()
        {
            // Act
            _elevator.CallElevator(1, ElevatorDirection.Down);

            // Assert
            Assert.DoesNotContain(1, _elevator.GetPendingDownRequests());
        }
        #endregion


        #region Direction Logic Tests
        [Fact]
        public void DetermineDirection_ShouldPrioritizeCurrentDirection()
        {
            // Arrange
            _elevator.CallElevator(3, ElevatorDirection.Up);
            _elevator.CallElevator(2, ElevatorDirection.Down);

            // Act
            var direction = _elevator.Direction;

            // Assert
            Assert.Equal(ElevatorDirection.Up, direction);
        }


        [Fact]
        public void Doors_ShouldCloseAutomaticallyAfterTimeout()
        {
            // Arrange - Abrir puertas
            _elevator.RequestFloor(1); // Esto debería abrir las puertas

            // Simular que pasó el tiempo de apertura
            _mockTimer.TriggerElapsed(); // Completa apertura
            _mockTimer.TriggerElapsed(); // Completa cierre

            // Assert
            Assert.Equal(ElevatorDoorStatus.Closed, _elevator.DoorStatus);
            Assert.Equal(ElevatorState.Stopped, _elevator.State);
        }
        #endregion

        private void ForceCompleteOperations()
        {
            // Simular que todas las operaciones pendientes se completan
            while (_elevator.State != ElevatorState.Stopped ||
                  _elevator.DoorStatus != ElevatorDoorStatus.Closed)
            {
                var timerEvent = _elevator.GetType()
                    .GetField("_operationTimer",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    .GetValue(_elevator) as System.Timers.Timer;

                var elapsedEvent = _elevator.GetType()
                    .GetField("Elapsed",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    .GetValue(timerEvent) as System.Timers.ElapsedEventHandler;

                elapsedEvent?.Invoke(timerEvent, null);
            }
        }
        
    }

    public class MockElevatorTimer : IElevatorTimer
    {
        public event System.Timers.ElapsedEventHandler Elapsed;
        public double Interval { get; set; }

        public void Start()
        {
            // No hace nada en el mock
        }

        public void Stop()
        {
            // No hace nada en el mock
        }

        public void TriggerElapsed()
        {
            Elapsed?.Invoke(this, null);
        }
    }


}
