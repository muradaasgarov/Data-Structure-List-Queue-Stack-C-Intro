
Console.Write("Soz daxil edin: ");
string s = Console.ReadLine()!;

char netice = ' ';
bool tapildi = false;

for (int i = 0; i < s.Length; i++)
{
    int say = 0;
    for (int j = 0; j < s.Length; j++)
    {
        if (s[i] == s[j])
            say++;
    }

    if (say == 1)
    {
        netice = s[i];
        tapildi = true;
        break;
    }
}

if (tapildi)
    Console.WriteLine($"'{netice}'");
else
    Console.WriteLine("Tekrarlanmayan simvol yoxdur.");

Console.ReadLine();