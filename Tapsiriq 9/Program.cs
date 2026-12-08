Console.Write("Metn daxil edin: ");
string s = Console.ReadLine()!;

string durgu = ".,?!:;";
string yeni = "";

for (int i = 0; i < s.Length; i++)
{
    if (s[i] == ' ' && (yeni == "" || i == s.Length - 1 || s[i + 1] == ' ' || durgu.Contains(s[i + 1])))
        continue;

    yeni += s[i];
}

Console.WriteLine("[" + yeni + "]");
Console.ReadLine();