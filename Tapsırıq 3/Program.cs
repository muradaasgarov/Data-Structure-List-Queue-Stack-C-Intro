Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.Write("Söz daxil edin: ");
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
    Console.WriteLine("Təkrarlanmayan simvol yoxdur.");

Console.ReadLine();