Console.Write("Metn daxil edin: ");
string s = Console.ReadLine()!;

bool var = false;
for (int i = 0; i < s.Length; i++)
{
    if (s[i] == 'A' || s[i] == 'a')
    {
        var = true;
        break;
    }
}

if (var)
    Console.WriteLine("A herfi var");
else
    Console.WriteLine("A herfi yoxdur");

Console.ReadLine();