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
            Console.WriteLine("{0,-10} {1,-20} {2,-10}", "MSSV", "Ho va Ten", "Diem So");
            Console.WriteLine("-------------------------------------------");

            foreach (var s in students)
            {
                Console.WriteLine("{0,-10} {1,-20} {2,-10}", s.Id, s.Name, s.Score);
            }

            Console.WriteLine("-------------------------------------------");

            Console.WriteLine($"Tong so sinh vien: {students.Count()}");
            Console.WriteLine($"Diem trung binh lop: {students.Average(s => s.Score):F2}");

            Console.ReadLine();
        }
    }
}