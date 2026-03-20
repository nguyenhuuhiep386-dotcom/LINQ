using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Nguyen Huu Hiep");
        Console.WriteLine("msv: 2415053122218");

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11,12 };
        var check = numbers.Any(n => n >10 );

        Console.WriteLine("Co so lon hon 10 khong:");
        Console.WriteLine(check);
    }
}