using System;
using System.Collections.Generic;
using System.Linq; // Thư viện bắt buộc để dùng Count()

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
            int passedCount = students.Count(s => s.Score >= 7);
            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            Console.WriteLine("--- KET QUA THONG KE ---");
            Console.WriteLine($"So luong sinh vien dat (Diem >= 7) la: {passedCount} ban.");

            var passedNames = students.Where(s => s.Score >= 7).Select(s => s.Name);
            Console.WriteLine($"Cac ban do la: {string.Join(", ", passedNames)}");

            Console.ReadLine();
        }
    }
}