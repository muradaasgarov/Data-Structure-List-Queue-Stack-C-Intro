Console.Write("Birinci eded: ");
double a = double.Parse(Console.ReadLine()!);
Console.Write("Ikinci eded: ");
double b = double.Parse(Console.ReadLine()!);

Console.Write("Simvol (+, -, *, /): ");
string simvol = Console.ReadLine()!;

while (simvol != "+" && simvol != "-" && simvol != "*" && simvol != "/")
{
    Console.Write("Sehv simvol! Yeniden daxil edin (+, -, *, /): ");
    simvol = Console.ReadLine()!;
}

if (simvol == "+")
    Console.WriteLine("Netice: " + (a + b));
else if (simvol == "-")
    Console.WriteLine("Netice: " + (a - b));
else if (simvol == "*")
    Console.WriteLine("Netice: " + (a * b));
else if (b == 0)
    Console.WriteLine("Sifira bolmek olmaz!");
else
    Console.WriteLine("Netice: " + (a / b));

Console.ReadLine();