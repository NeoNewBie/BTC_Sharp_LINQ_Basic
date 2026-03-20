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
            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
            Console.WriteLine("Danh sach ban dau: " + string.Join(" ", numbers));

            var uniqueNumbers = numbers.Distinct().ToList();

            Console.WriteLine("Danh sach sau khi loai trung: " + string.Join(" ", uniqueNumbers));

            Console.ReadLine();
        }
    }
}