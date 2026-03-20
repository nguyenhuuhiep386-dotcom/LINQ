using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Nguyen Huu Hiep");
        Console.WriteLine("msv : 2415053122218");
        List<int> numbers = new List<int> {2,1,5,4,7,9,3,8,6 };
        var asc = numbers.OrderBy(n => n);
        Console.WriteLine("So tu nhien sap xep tang dan là:");
        Console.WriteLine(string.Join(", ", asc));
    }
}