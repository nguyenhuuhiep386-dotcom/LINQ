using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public String Name { get; set; }
    public Double Score { get; set; }
};

class Program
{
    static void Main()
    {
        Console.WriteLine("Nguyen Huu Hiep");
        Console.WriteLine("msv: 2415053122218");

        var student = new List<Student>
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
        };

        var result = student.Where(s  => s.Score >= 8 );
        Console.WriteLine("Nhung hoc sinh co diem tren 8");
        foreach(Student s in result)
            Console.WriteLine(s.Name);
    }
}
