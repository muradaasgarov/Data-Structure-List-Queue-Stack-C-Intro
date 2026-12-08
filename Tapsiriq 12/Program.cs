Console.Write("Metn daxil edin: ");
string s = Console.ReadLine()!;

int say = 0;
for (int i = 0; i < s.Length; i++)
{
    if (s[i] == 'A' || s[i] == 'a')
        say++;
}

Console.WriteLine("A herfi " + say + " defe var");
Console.ReadLine();