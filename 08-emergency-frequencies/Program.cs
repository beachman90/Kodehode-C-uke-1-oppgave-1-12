string signal = "CRIMSON";

switch (signal)
{
    case "RED":
    case "SCARLET":
    case "CRIMSON":
        Console.WriteLine("Evacuate deck");
        break;

    case "AMBER":
    case "YELLOW":
        Console.WriteLine("Prepare crew");
        break;

    case "GREEN":
        Console.WriteLine("No emergency");
        break;

    default:
        Console.WriteLine("Unknown signal");
        break;
}

// TODO: Lag switch med kombinerte case-labels.
