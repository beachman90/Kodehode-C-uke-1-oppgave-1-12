string transmission = "AB#CD##EF";
int interferenceCount = 0;

foreach (char c in transmission)
{
    if (c == '#')
    {
        interferenceCount++;
    }
}

Console.WriteLine($"Interference markers: {interferenceCount}");