int energy = 52;
string classification = "";
if (energy < 52)
{
    classification = "Too low";
}
else if (energy > 52)
{
    classification = "Too high";
}
else
{
    classification = "Perfect";
}
// TODO: Sett classification med if / else if / else.
Console.WriteLine($"Classification: {classification}");
