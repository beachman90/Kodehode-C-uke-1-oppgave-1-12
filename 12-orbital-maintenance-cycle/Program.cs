using System.Runtime.CompilerServices;

for (int cycle = 1; cycle <= 30; cycle++)
{
    if (cycle % 4 == 0 && cycle % 6 == 0)
    {
        System.Console.WriteLine("FULL SERVICE");
    }
    else if (cycle % 4 == 0)
    {
        System.Console.WriteLine("FILTER CHECK");
    }
    else if (cycle % 6 == 0)
    {
        System.Console.WriteLine("THRUSTER CHECK");
    }
    else
    {
        System.Console.WriteLine(cycle);
    }
    // TODO: Skriv riktig resultat for cycle.
}