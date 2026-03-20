using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqExample
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Score { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };
            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            Console.WriteLine("--- DANH SACH SINH VIEN BAN DAU ---");
            Console.WriteLine("{0,-5} {1,-10} {2,-5}", "ID", "Ho Ten", "Diem"); // Tiêu đề cột
            Console.WriteLine("-----------------------------------");

            foreach (var s in students)
            {
                Console.WriteLine($"{s.Id,-5} {s.Name,-10} {s.Score,-5}");
            }

            Console.WriteLine();

            var goodStudents = students.Where(s => s.Score >= 8).ToList();
            Console.WriteLine("--- SINH VIEN GIOI (DIEM >= 8) ---");
            foreach (var s in goodStudents)
            {
                Console.WriteLine($"{s.Id,-5} {s.Name,-10} {s.Score,-5}");
            }

            Console.ReadLine();
        }
    }
}