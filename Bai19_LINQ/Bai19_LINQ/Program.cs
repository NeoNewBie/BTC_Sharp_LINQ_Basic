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
            List<int> numbers = new List<int> { 1, 2, 2, 3, 3, 3, 4, 4, 5 };
            Console.WriteLine("Danh sach: " + string.Join(" ", numbers));

            var mostFrequent = numbers
                .GroupBy(n => n)                     
                .OrderByDescending(g => g.Count())  
                .FirstOrDefault();                   

            if (mostFrequent != null)
            {
                Console.WriteLine($"\nSo xuat hien nhieu nhat la: {mostFrequent.Key}");
                Console.WriteLine($"So lan xuat hien: {mostFrequent.Count()} lan.");
            }

            Console.ReadLine();
        }
    }
}