
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Nguyen Huu Hiep ");
        Console.WriteLine("msv: 2415053122218");

        List<int> numbers = new List<int> { 1, 2, 2, 3, 3, 3, 4, 4, 5 };

        var result = numbers
            .GroupBy(n => n)                    // Nhóm theo chính giá trị
            .OrderByDescending(g => g.Count()) // Sắp xếp theo số lần xuất hiện
            .First();                          // Lấy nhóm đầu tiên

        Console.WriteLine("So xuat hien nhieu nhat: " + result.Key);
        Console.WriteLine("So lan xuat hien: " + result.Count());
    }
}