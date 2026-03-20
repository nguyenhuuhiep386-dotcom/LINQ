
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string Khoa { get; set; } 
    public double GPA { get; set; }     
    public int Namhoc { get; set; }      
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Nguyen Huu Hiep");
        Console.WriteLine("msv: 2415053122218");

        Random rand = new Random();

        List<string> names = new List<string> { "An", "Binh", "Chi", "Dung", "Huy", "Lan", "Mai", "Nam", "Phuc", "Trang" };
        List<string> khoa = new List<string> { "Cong nghe so", "Kinh te", "Ngoai ngu" };

        List<Student> students = new List<Student>();

        for (int i = 1; i <= 20; i++)
        {
            students.Add(new Student
            {
                Id = i,
                Name = names[rand.Next(names.Count)],
                Age = rand.Next(18, 25),
                Khoa = khoa[rand.Next(khoa.Count)],
                GPA = Math.Round(rand.NextDouble() * 4, 2),
                Namhoc = rand.Next(1, 5) 
            });
        }

        int maxAge = students.Max(s => s.Age);
        int minAge = students.Min(s => s.Age);
        Console.WriteLine($"Tuoi lon nhat: {maxAge}");
        Console.WriteLine($"Tuoi nho nhat: {minAge}");

        bool hasCNTT = students.Any(s => s.Khoa == "Cong nghe so");

        Console.WriteLine("\nCo sinh vien khoa Cong nghe so? " + hasCNTT);

        var top10CNTT = students
            .Where(s => s.Khoa == "Cong nghe so")
            .OrderByDescending(s => s.GPA)
            .Take(10);

        Console.WriteLine("\nTop 10 sinh vien GPA cao nhat khoa Cong nghe so:");
        foreach (var s in top10CNTT)
        {
            Console.WriteLine($"{s.Name} - GPA: {s.GPA}");
        }

        var notFinalYear = students
            .Where(s => s.Namhoc != 4);

        Console.WriteLine("\nDanh sach sinh vien KHONG phai nam cuoi:");
        foreach (var s in notFinalYear)
        {
            Console.WriteLine($"{s.Name} - Nam {s.Namhoc}");
        }
    }
}