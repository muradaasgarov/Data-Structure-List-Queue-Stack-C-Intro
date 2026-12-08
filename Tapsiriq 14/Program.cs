Console.Write("Tehsil novu: ");
string tehsil = Console.ReadLine()!;

switch (tehsil)
{
    case "programming":
        Console.WriteLine("400 saat");
        break;
    case "design":
        Console.WriteLine("250 saat");
        break;
    case "system":
        Console.WriteLine("200 saat");
        break;
    default:
        Console.WriteLine("tehsil novu yanlisdir");
        break;
}

Console.ReadLine();