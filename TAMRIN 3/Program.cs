//Armin akbarivand
//tamrin 3


int answer0 = 0;
int answer00 = 0;
int answer000 = 0;
int answer0000 = 0;

Console.WriteLine("Lotfan be soalate zire pasokh dahid:");

Console.WriteLine("Salam dokhtari? (1 baraye bale / 2 baraye kheir): ");
var answer1 = Console.ReadKey(true).KeyChar.ToString();
Console.WriteLine();
switch (answer1)
{
    case "1":
        Console.WriteLine(1);
        answer0 = 1;
        break;
    case "2":
        Console.WriteLine(2);
        answer0 = 2;
        break;
    default:
        Console.WriteLine("Pasokh eshtebah ast.");
        return;
}

Console.WriteLine("Aya single hasti? (1 baraye bale / 2 baraye kheir): ");
var answer2 = Console.ReadKey(true).KeyChar.ToString();
Console.WriteLine();
switch (answer2)
{
    case "1":
        Console.WriteLine(1);
        answer00 = answer0 * 10 + 1;
        break;
    case "2":
        Console.WriteLine(2);
        answer00 = answer0 * 10 + 2;
        break;
    default:
        Console.WriteLine("Pasokh eshtebah ast.");
        return;
}

Console.WriteLine("Aya heyvan khanegi dari? (1 baraye bale / 2 baraye kheir): ");
var answer3 = Console.ReadKey(true).KeyChar.ToString();
Console.WriteLine();
switch (answer3)
{
    case "1":
        Console.WriteLine(1);
        answer000 = answer00 * 10 + 1;
        break;
    case "2":
        Console.WriteLine(2);
        answer000 = answer00 * 10 + 2;
        break;
    default:
        Console.WriteLine("Pasokh eshtebah ast.");
        return;
}

Console.WriteLine("Aya sigar mikeshi? (1 baraye bale / 2 baraye kheir): ");
var answer4 = Console.ReadKey(true).KeyChar.ToString();
Console.WriteLine();
switch (answer4)
{
    case "1":
        Console.WriteLine(1);
        answer0000 = answer000 * 10 + 1;
        break;
    case "2":
        Console.WriteLine(2);
        answer0000 = answer000 * 10 + 2;
        break;
    default:
        Console.WriteLine("Pasokh eshtebah ast.");
        return;
}
if (answer0000 == 1111)
{
    Console.WriteLine("Natije: Shoma dokhtare single sigari hastid va heyvan khanegi darid.");
}
else if (answer0000 == 1121)
{
    Console.WriteLine("Natije: Shoma dokhtare single sigari hastid va heyvan khanegi nadarid.");
}
else if (answer0000 == 1211)
{
    Console.WriteLine("Natije: Shoma dokhtar hastid, single nistid, gheir sigari hastid va heyvan khanegi darid.");
}
else if (answer0000 == 1212)
{
    Console.WriteLine("Natije: Shoma dokhtar hastid, single nistid, gheir sigari hastid va heyvan khanegi nadarid.");
}
else if (answer0000 == 1221)
{
    Console.WriteLine("Natije: Shoma dokhtar hastid, single nistid, sigari hastid va heyvan khanegi darid.");
}
else if (answer0000 == 1222)
{
    Console.WriteLine("Natije: Shoma dokhtar hastid, single nistid, sigari hastid va heyvan khanegi nadarid.");
}
else if (answer0000 == 2111)
{
    Console.WriteLine("Natije: Shoma pesar single sigari hastid va heyvan khanegi darid.");
}
else if (answer0000 == 2112)
{
    Console.WriteLine("Natije: Shoma pesar single sigari hastid va heyvan khanegi nadarid.");
}
else if (answer0000 == 2121)
{
    Console.WriteLine("Natije: Shoma pesar single gheir sigari hastid va heyvan khanegi darid.");
}
else if (answer0000 == 2122)
{
    Console.WriteLine("Natije: Shoma pesar single gheir sigari hastid va heyvan khanegi nadarid.");
}
else if (answer0000 == 2211)
{
    Console.WriteLine("Natije: Shoma pesar single sigari hastid va heyvan khanegi darid.");
}
else if (answer0000 == 2212)
{
    Console.WriteLine("Natije: Shoma pesar single sigari hastid va heyvan khanegi nadarid.");
}
else if (answer0000 == 2221)
{
    Console.WriteLine("Natije: Shoma pesar single sigari hastid va heyvan khanegi darid.");
}
else if (answer0000 == 2222)
{
    Console.WriteLine("Natije: Shoma pesar single sigari hastid va heyvan khanegi nadarid.");
}
else
{
    Console.WriteLine("Pasokh na motbare.");
}
