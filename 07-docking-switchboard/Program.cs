string dockingCode = "SERVICE";
string instruction;

switch (dockingCode)
{
    case "SERVICE":
        instruction = "Dock at maintenance bay";
        break;
    case "NORTH":
        instruction = "Dock at gate 1";
        break;
    case "EAST":
        instruction = "Dock at gate 2";
        break;
    case "CLOSED":
        instruction = "Hold position";
        break;
    default:
        instruction = "Unknown docking code";
        break;
}

// TODO: Bruk switch statement til å sette instruction.

Console.WriteLine(instruction);
