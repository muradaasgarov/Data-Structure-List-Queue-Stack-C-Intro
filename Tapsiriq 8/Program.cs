Console.Write("Nece soz olacaq? ");
int n = int.Parse(Console.ReadLine()!);

string[] yazilar = new string[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"{i + 1}-ci yazi: ");
    yazilar[i] = Console.ReadLine()!;
}

Console.Write("Axtarilan herf: ");
char herf = Console.ReadLine()![0];

int say = 0;
foreach (string yazi in yazilar)
    foreach (char c in yazi)
        if (c == herf) say++;

Console.WriteLine($"'{herf}' herfi {say} defe var");
Console.ReadLine();