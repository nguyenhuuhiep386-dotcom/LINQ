using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Nguyen Huu Hiep");
        Console.WriteLine("msv: 2415053122218");
        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

        var distinct = numbers.Distinct();
        Console.WriteLine("Danh sach so sau khi loai bo cac so trung:");
        Console.WriteLine(string.Join(",", distinct));
    }
}