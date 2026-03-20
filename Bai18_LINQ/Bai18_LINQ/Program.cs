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
                new Student{Id=1, Name="An", Score=8.5},
                new Student{Id=2, Name="Binh", Score=6.2},
                new Student{Id=3, Name="Chi", Score=9.0},
                new Student{Id=4, Name="Dung", Score=7.5},
                new Student{Id=5, Name="Giang", Score=5.0}
            };
            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            var groupedStudents = students.GroupBy(s => {
                if (s.Score >= 8) return "GIOI";
                if (s.Score >= 6) return "KHA";
                return "TRUNG BINH";
            });

            Console.WriteLine("--- KET QUA PHAN LOAI SINH VIEN ---");

            foreach (var group in groupedStudents)
            {
                Console.WriteLine($"\nNhom: {group.Key} ({group.Count()} sinh vien)");
                Console.WriteLine("-----------------------------------");

                foreach (var s in group)
                {
                    Console.WriteLine($"- {s.Name}: {s.Score} diem");
                }
            }

            Console.ReadLine();
        }
    }
}