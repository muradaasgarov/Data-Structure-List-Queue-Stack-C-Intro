Console.Write("Musbet cut eded daxil edin: ");
int n = Convert.ToInt32(Console.ReadLine()!);

while (n <= 0 || n % 2 != 0)
{
    Console.Write("Sehv! Musbet cut eded daxil edin: ");
    n = Convert.ToInt32(Console.ReadLine()!);
}

long kvadrat = (long)n * n;

Console.WriteLine("Kvadrati: " + kvadrat);
Console.ReadLine();