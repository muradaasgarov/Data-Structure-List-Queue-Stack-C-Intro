
Console.Write("Metn daxil edin: ");
string s = Console.ReadLine()!;

char enCox = ' ';
int maxSay = 0;

for (int i = 0; i < s.Length; i++)
{
    if (s[i] == ' ')
        continue;

    int say = 0;
    for (int j = 0; j < s.Length; j++)
    {
        if (s[i] == s[j])
            say++;
    }

    if (say > maxSay)
    {
        maxSay = say;
        enCox = s[i];
    }
}

Console.WriteLine($"En çox tekrarlanan simvol: '{enCox}', {maxSay} defe");
