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
            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7},
                new Student{Id=5, Name="Giang", Score=8.5},
                new Student{Id=6, Name="Hoa", Score=5.5}
            };

            var top3Students = students
                .OrderByDescending(s => s.Score) 
                .Take(3)                       
                .ToList();

            Console.WriteLine("======= TOP 3 SINH VIEN DIEM CAO NHAT =======");
            Console.WriteLine("{0,-5} {1,-10} {2,-5}", "STT", "Ho Ten", "Diem");
            Console.WriteLine("---------------------------------------------");

            int rank = 1;
            foreach (var s in top3Students)
            {
                Console.WriteLine($"{rank++,-5} {s.Name,-10} {s.Score,-5}");
            }

            Console.ReadLine();
        }
    }
}