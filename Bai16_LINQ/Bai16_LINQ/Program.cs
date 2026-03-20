using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            Console.WriteLine("Danh sach: " + string.Join(", ", numbers));

            int totalSum = numbers.Sum();

            Console.WriteLine($"Tong cac so trong danh sach la: {totalSum}");

            Console.ReadLine();
        }
    }
}