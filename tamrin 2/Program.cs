//Armin akbarivand
//tamrin 2 (6 sabegh)
using System;

class Program
{
    static bool isprime(int num)
    {
        if (num <= 1) return false;
        if (num == 2) return true;
        for (int g = 2; g <= Math.Sqrt(num); g++)
        {
            if (num % g == 0) return false;
        }
        return true;
    }

    static bool vorodi(string input, out int number)
    {
        bool isValid = int.TryParse(input, out number);
        if (!isValid)
        {
            Console.WriteLine("Bayad yek adad sahih vared konid.");
            return false;
        }
        if (number < 0)
        {
            Console.WriteLine("Adad bayad bozorgtar az sefr bashad.");
            return false;
        }

        return true;
    }

    static void testadad(int n, int m)
    {
        int adad_k = 0;
        int adad_b = 0;

        if (n == m)
        {
            Console.WriteLine("Adad ha nemitavanand barabar bashand.");
            return;
        }

        if (n < m)
        {
            adad_k = n;
            adad_b = m;
        }
        else
        {
            adad_k = m;
            adad_b = n;
        }

        for (int e = adad_k + 1; e < adad_b; e++)
        {
            if (isprime(e))
            {
                Console.Write(e + " ");
            }
        }

        Console.WriteLine();

        for (int e = adad_k + 1; e < adad_b; e++)
        {
            if (!isprime(e))
            {
                if (e % 2 == 0 && e > 2)
                {
                    for (int i = 2; i <= e / 2; i++)
                    {
                        if (isprime(i) && isprime(e - i))
                        {
                            Console.WriteLine($"Hads Goldbakh: {e} = {i} + {e - i}");
                        }
                    }
                }
                else if (e % 2 == 1 && e > 5)
                {
                    for (int i = 2; i <= e / 2; i++)
                    {
                        if (isprime(i) && isprime((e - i) / 2) && (e - i) % 2 == 0)
                        {
                            Console.WriteLine($"Hads Lemoine: {e} = {i} + 2 * {(e - i) / 2}");
                            break;
                        }
                    }
                }
            }
        }
    }

    static void Main(string[] args)
    {
        int n;
        int m;


        Console.WriteLine("Avalin adad ra vared konid:");
        string p = Console.ReadLine();
        Console.WriteLine("Dovomin adad ra vared konid:");
        string c = Console.ReadLine();

        bool isValid1 = vorodi(p, out n);
        bool isValid2 = vorodi(c, out m);

        if (isValid1 && isValid2)
        {
            testadad(n, m);
        }
    }
}
