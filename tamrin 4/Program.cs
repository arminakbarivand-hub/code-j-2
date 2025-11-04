// Armin akbarivand
//tamrin 4

double x1 = 5;  double y1 = 9;
double x2 = 8; double y2 = 18;

Console.WriteLine($"p :  ({x1}, {y1})");
Console.WriteLine($"o :  ({x2}, {y2})");
double m = (y2 - y1) / (x2 - x1); //shib khat
Console.WriteLine((double)m);
double b = y1 - m * x2;  // arz az mabda
Console.WriteLine($"khat op : y = {m}x + {b}");  // moadele khat

double x3 = 8;   double y3 = 9;
Console.WriteLine($"f : ({x3}, {y3})");

if(y3 == (m * x3 )+ b)
{
    Console.WriteLine("noghteh roye khat ast");
}
else
{
    Console.WriteLine("noghteh roye khat nist");
}