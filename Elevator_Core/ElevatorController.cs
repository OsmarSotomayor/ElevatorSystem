using Elevator_Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elevator_Core
{
    public class ElevatorController
    {
        private readonly Elevator _elevator;
        private readonly Dictionary<string, Action<string[]>> _commands;

        public ElevatorController(Elevator elevator)
        {
            _elevator = elevator;

            // Configuración de los comandos disponibles
            _commands = new Dictionary<string, Action<string[]>>(StringComparer.OrdinalIgnoreCase)
            {
                ["call"] = HandleCallCommand,
                ["go"] = HandleGoCommand,
                ["status"] = HandleStatusCommand,
                ["help"] = HandleHelpCommand
            };
        }

        public void ProcessCommand(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Please enter a command. Type 'help' for available commands.");
                return;
            }

            var parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var command = parts[0];

            if (_commands.TryGetValue(command, out var handler))
            {
                try
                {
                    handler(parts);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"Unknown command: {command}. Type 'help' for available commands.");
            }
        }

        private void HandleCallCommand(string[] args)
        {
            if (args.Length != 3)
            {
                Console.WriteLine("Invalid command format. Usage: call <floor> <up|down>");
                return;
            }

            if (!int.TryParse(args[1], out int floor))
            {
                Console.WriteLine("Invalid floor number.");
                return;
            }

            if (!System.Enum.TryParse<ElevatorDirection>(args[2], true, out var direction))
            {
                Console.WriteLine("Invalid direction. Use 'up' or 'down'.");
                return;
            }

            _elevator.CallElevator(floor, direction);
            Console.WriteLine($"Elevator called to floor {floor} going {direction}.");
        }

        private void HandleGoCommand(string[] args)
        {
            if (args.Length != 2)
            {
                Console.WriteLine("Invalid command format. Usage: go <floor>");
                return;
            }

            if (!int.TryParse(args[1], out int floor))
            {
                Console.WriteLine("Invalid floor number.");
                return;
            }

            _elevator.RequestFloor(floor);
            Console.WriteLine($"Requested to go to floor {floor}.");
        }

        private void HandleStatusCommand(string[] args)
        {
            Console.WriteLine("\n=== ELEVATOR STATUS ===");
            Console.WriteLine($"Current Floor: {_elevator.CurrentFloor}");
            Console.WriteLine($"State: {_elevator.State}");
            Console.WriteLine($"Direction: {_elevator.Direction}");
            Console.WriteLine($"Doors: {_elevator.DoorStatus}");
            Console.WriteLine("======================\n");
        }

        private void HandleHelpCommand(string[] args)
        {
            Console.WriteLine("\nAvailable commands:");
            Console.WriteLine("call <floor> <up|down> - Call elevator to floor (e.g., 'call 3 up')");
            Console.WriteLine("go <floor>            - Request elevator to go to floor (e.g., 'go 5')");
            Console.WriteLine("status                - Show current elevator status");
            Console.WriteLine("help                  - Show this help message");
            Console.WriteLine();
        }

        public void DisplayWelcomeMessage()
        {
            Console.WriteLine("=== ELEVATOR CONTROL SYSTEM ===");
            Console.WriteLine("Type 'help' for available commands.\n");
        }
    }
}
