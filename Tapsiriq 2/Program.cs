Console.Write("Neçə element? ");
int n = Convert.ToInt32(Console.ReadLine()!);

int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}-ci element: ");
    arr[i] = Convert.ToInt32(Console.ReadLine()!);
}

int minIndex = 0;
for (int i = 1; i < n; i++)
{
    if (arr[i] < arr[minIndex])
        minIndex = i;
}

int[] yeni = new int[n - 1];
int k = 0;
for (int i = 0; i < n; i++)
{
    if (i != minIndex)
    {
        yeni[k] = arr[i];
        k++;
    }
}

Console.WriteLine("Nəticə: " + string.Join(" ", yeni));