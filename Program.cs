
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
        var binhphuong = numbers.Select(n => n*n);

        Console.WriteLine("Binh phuong cac so tu nhien la:");
        Console.WriteLine(string.Join(", ", binhphuong));
    }
}
