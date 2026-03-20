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
            Console.WriteLine("Danh sach ban dau:  " + string.Join(" ", numbers));

            var squares = numbers.Select(n => n * n).ToList();
            Console.WriteLine("Danh sach binh phuong: " + string.Join(" ", squares));

            Console.ReadLine();
        }
    }
}