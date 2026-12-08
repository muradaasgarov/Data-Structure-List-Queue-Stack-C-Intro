Console.Write("Neçə element? ");
int n = Convert.ToInt32(Console.ReadLine()!);

long[] arr = new long[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}-ci element: ");
    arr[i] = Convert.ToInt32(Console.ReadLine()!);
}

for (int i = 0; i < n; i++)
{
    long faktorial = 1;
    for (int j = 1; j <= arr[i]; j++)
    {
        faktorial *= j;
    }
    arr[i] = faktorial;
}

Console.WriteLine("Nəticə: " + string.Join(" ", arr));
