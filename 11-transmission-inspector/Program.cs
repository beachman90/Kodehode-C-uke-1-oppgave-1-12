string transmission = "AB#CD##EF";
int interferenceCount = 0;

// TODO: Bruk foreach over transmission.

foreach (char c in transmission)
{
    if (c == '#')
    {
        interferenceCount++;
    }
}

Console.WriteLine($"Interference markers: {interferenceCount}");