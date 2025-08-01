using Elevator_Core;

var elevator = new Elevator();
var controller = new ElevatorController(elevator);

controller.DisplayWelcomeMessage();

while (true)
{
    Console.Write("> ");
    var input = Console.ReadLine()?.Trim();

    if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Exiting elevator control system...");
        break;
    }

    controller.ProcessCommand(input);
}


