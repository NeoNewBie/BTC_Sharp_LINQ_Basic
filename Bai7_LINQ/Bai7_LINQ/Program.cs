using System;
using System.Collections.Generic;
using System.Linq; // Thư viện để sử dụng Any()

namespace LinqExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11};
            Console.WriteLine("Danh sach: " + string.Join(", ", numbers));

            bool hasNumberGreaterThanTen = numbers.Any(n => n > 10);

            if (hasNumberGreaterThanTen)
            {
                Console.WriteLine("=> Co ton tai so lon hon 10.");
            }
            else
            {
                Console.WriteLine("=> Khong co so nao lon hon 10.");
            }

            Console.ReadLine();
        }
    }
}