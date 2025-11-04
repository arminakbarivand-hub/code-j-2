// Armin akbarivand
// tamrin 1
static bool main(string input , out int number)
{
    
   bool isvalid = int.TryParse(input, out number);
    if (isvalid == false)
    {
        Console.WriteLine("bayad yek adad sahih vared konid.");
        return false ;
    }
    if (number < 1 ||  number > 1000000000)
    {
        Console.WriteLine("adad bayad beine 1 va 1 milyard bashad");
        return false;
    }

    return true ;

}
int n;
int m;
    Console.WriteLine("avalin adad ra vared konid");
    string a = Console.ReadLine();
    Console.WriteLine("dovomin adad ra vared konid");
    string b = Console.ReadLine();
    bool isvalid1 = main(a, out n);
    bool isvalid2 = main(b, out m);

int adad_k = 0;
int adad_b = 0;

    if (isvalid1 && isvalid2 )
    {
        if (n > m)
        {
            adad_k = m; adad_b = n;
        }
        if (m > n)
        {
            adad_b = m; adad_k = n;
        }
        if (n == m)
    {
        Console.WriteLine("adad ha nabayad barabar bashand");
        return;
    }

    }
    else if (!isvalid1 || !isvalid2)
    {
        return;
    }
Console.WriteLine("lotfan shomare amaliate morede nazar khod ra vared konid");
Console.WriteLine("adad haye zog mian do adad dadeh shode : 1");
    Console.WriteLine("adad haye fard mian do adad dadeh shode : 2");
Console.WriteLine("adad haye aval mian do adad dadeh shode : 3");
Console.WriteLine("adad haye kamel mian do adad dadeh shode : 4");
Console.WriteLine("adad haye ayneh ey mian do adad dadeh shode : 5");
string choice = Console.ReadLine();
switch (choice)
{
    case "1":
        Console.WriteLine("adad haye zog:");
        for (int i = adad_k + 1; i < adad_b; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write(i + " ");
            }
        }

        break;
    case "2":
        Console.WriteLine("adad haye fard:");
        for (int j = adad_k + 1; j < adad_b; j++)
            if (j % 2 != 0)
            {
                Console.Write(j + " ");
            }

        break;
    case "3":
        Console.WriteLine("adad haye aval:");
        static bool isprime(int num)
        {
            if (num <= 1) return false;
            for (int g = 2; g <= Math.Sqrt(num); g++)
            {
                if (num % g == 0) return false;
            }
            return true;
        }
        for (int e = adad_k + 1; e < adad_b; e++)
        {
            if (isprime(e))
            {
                Console.Write(e + " ");
            }
        }

        break;
    case "4":
        Console.WriteLine("adad haye kamel:");
        static bool isadadkamel(int adad)
        {
            if (adad <= 1) return false;
            int sum = 0;
            for (int p = 1; p <= adad / 2; p++)
            {
                if (adad % p == 0)
                {
                    sum += p;
                }
            }
            return sum == adad;
        }
        for (int y = adad_k + 1; y <= adad_b; y++)
        {
            if (isadadkamel(y))
            {
                Console.Write(y + " ");
            }
        }

        break;
    case "5":
        Console.WriteLine("adad haye ayneh ey:");
        static bool isadadayneii(int numm)
        {
            int copy_numm = numm;
            int makos = 0;
            while (numm > 0)
            {
                int yekan = numm % 10;
                makos = makos * 10 + yekan;
                numm /= 10;
            }
            return makos == copy_numm;
        }
        for (int h = adad_k + 1; h < adad_b; h++)
        {

      
        if (isadadayneii(h))
        {
            Console.Write(h + " ");
        }
}
            break;
}