using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Nguyen Huu Hiep");
        Console.WriteLine("msv: 2415053122218");
        List<int> numbers = new List<int> { 1,2,3,4,5,6,7,8,9 };
        var result = numbers.Where(n => n > 5);
        Console.WriteLine("Cac so lon hon 5 la:");
        Console.Write(string.Join(", ", result));
    }
}