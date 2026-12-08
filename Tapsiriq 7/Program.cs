Console.Write("Metn daxil edin: ");
string s = Console.ReadLine()!;

string yeni = "";
for (int i = 0; i < s.Length; i++)
{
    if (s[i] != ' ')
        yeni += s[i];
}

Console.WriteLine("Netice: " + yeni);
Console.ReadLine();