int charge = 23;
int drainPerCycle = 5;


while (charge > 0)
{
    System.Console.WriteLine($"Charge remaining: {charge}");
    charge -= drainPerCycle;
}

Console.WriteLine("Power cell offline.");


