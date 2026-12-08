Console.Write("N: ");
int n = Convert.ToInt32(Console.ReadLine()!);
Console.Write("M: ");
int m = Convert.ToInt32(Console.ReadLine()!);

for (int i = n; i <= m; i++)
{
    int x = i;
    int ters = 0;

    while (x > 0)
    {
        ters = ters * 10 + x % 10;
        x /= 10;
    }

    if (ters == i)
        Console.Write(i + " ");
}

Console.ReadLine();