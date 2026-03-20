using System;
using System.Collections.Generic;
using System.Linq; // Thư viện bắt buộc

namespace LinqExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            int evenCount = numbers.Count(n => n % 2 == 0);

            Console.WriteLine("Danh sach: " + string.Join(", ", numbers));
            Console.WriteLine($"So luong cac so chan la: {evenCount}");

            Console.ReadLine();
        }
    }
}