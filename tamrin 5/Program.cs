 //Armiin akbarivand
 // tamrin 5

        Console.WriteLine("Tedad vorudi ha ra vared konid:");
        int n = int.Parse(Console.ReadLine());

        double jam = 0;
        double zarayeb = 0; 
        for (int i = 1; i <= n; i++)
        {
            Console.WriteLine($"Vorudi {i}:");
            Console.Write("Adad ra vared konid: ");
            double adad = double.Parse(Console.ReadLine());

            Console.Write("Zarib ra vared konid: ");
            double zarib = double.Parse(Console.ReadLine());

        jam += adad * zarib; 
        zarayeb += zarib;
        }

        if (zarayeb != 0)
        {
            double miangin = jam / zarayeb;
            Console.WriteLine($"Miyangin vazni ba ehtesab zarayeb: {miangin}");
        }
        else
        {
            Console.WriteLine("majmoe zarayeb be dorosti vared nashode");
        return;
        }