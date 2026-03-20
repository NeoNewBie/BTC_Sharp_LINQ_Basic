using System;
using System.Collections.Generic;
using System.Linq; // Thư viện LINQ quan trọng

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
            double maxScore = students.Max(s => s.Score);
            Console.WriteLine($"Diem cao nhat trong lop la: {maxScore}");

            var topStudent = students.OrderByDescending(s => s.Score).FirstOrDefault();
            if (topStudent != null)
            {
                Console.WriteLine("\n--- THONG TIN SINH VIEN THU KHOA ---");
                Console.WriteLine($"ID: {topStudent.Id}");
                Console.WriteLine($"Ten: {topStudent.Name}");
                Console.WriteLine($"Diem: {topStudent.Score}");
            }

            Console.ReadLine();
        }
    }
}