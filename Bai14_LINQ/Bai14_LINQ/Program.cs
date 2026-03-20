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
                new Student{Id=4, Name="Dung", Score=4}
            };

            bool hasFailedStudent = students.Any(s => s.Score < 5);
            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            Console.WriteLine("--- KIEM TRA KET QUA LOP HOC ---");
            if (hasFailedStudent)
            {
                Console.WriteLine("=> Canh bao: Co sinh vien bi rot mon (Diem < 5)!");

                // Bonus: In tên những bạn rớt nếu có
                var failedList = students.Where(s => s.Score < 5).Select(s => s.Name);
                Console.WriteLine("Danh sach ban rot: " + string.Join(", ", failedList));
            }
            else
            {
                Console.WriteLine("=> Tin vui: Khong co sinh vien nao bi rot mon.");
            }

            Console.ReadLine();
        }
    }
}