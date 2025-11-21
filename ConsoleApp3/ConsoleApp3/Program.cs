using System;

struct Uxxankyun
{
    public double erkarutyun;
    public double laynutyun;

    public double Makeres()
    {
        return erkarutyun * laynutyun;
    }
}

struct Etankyun
{
    public double himq;
    public double bardzrutyun;

    public double Makeres()
    {
        return 0.5 * himq * bardzrutyun;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("erkarutyun: ");
        double erkarutyun = double.Parse(Console.ReadLine());

        Console.Write("laynutyun: ");
        double laynutyun = double.Parse(Console.ReadLine());

        Uxxankyun uxxankyun = new Uxxankyun { erkarutyun = erkarutyun, laynutyun = laynutyun };

        Console.WriteLine("Uxxankyan makeres: " + uxxankyun.Makeres());

        Console.Write("himq: ");
        double himq = double.Parse(Console.ReadLine());

        Console.Write("bardzrutyun: ");
        double bardzrutyun = double.Parse(Console.ReadLine());

        Etankyun etankyun = new Etankyun { himq = himq, bardzrutyun = bardzrutyun };

        Console.WriteLine("Erankyan makeres: " + etankyun.Makeres());
    }
}
