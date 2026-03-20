using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Nguyen Huu Hiep");
        Console.WriteLine("msv: 2415053122218");

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
        var even = numbers.Where(n => n % 2 == 0);
        Console.WriteLine("So tu nhien chan la:");
        Console.WriteLine(string.Join(",", even));
    }
}
