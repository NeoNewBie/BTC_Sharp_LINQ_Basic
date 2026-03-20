using System;
using System.Collections.Generic;
using System.Linq; // Thư viện bắt buộc để dùng FirstOrDefault()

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

            var firstGoodStudent = students.FirstOrDefault(s => s.Score > 7);
            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            if (firstGoodStudent != null)
            {
                Console.WriteLine("--- SINH VIEN DAU TIEN CO DIEM > 7 ---");
                Console.WriteLine($"ID: {firstGoodStudent.Id} | Ten: {firstGoodStudent.Name} | Diem: {firstGoodStudent.Score}");
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien nao co diem > 7.");
            }

            Console.ReadLine();
        }
    }
}