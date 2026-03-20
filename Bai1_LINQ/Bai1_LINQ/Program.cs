

            Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            Console.WriteLine("--- Danh sach ban dau ---");

            Console.WriteLine(string.Join(", ", numbers));

            Console.WriteLine();

            var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

            Console.WriteLine("--- Cac so chan (sau khi loc LINQ) ---");
            Console.WriteLine(string.Join(", ", evenNumbers));

            Console.WriteLine("\nNhan Enter de thoat...");
            Console.ReadLine();
