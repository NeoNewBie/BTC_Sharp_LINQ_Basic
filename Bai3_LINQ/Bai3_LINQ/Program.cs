

Console.WriteLine("Lê Anh Quốc MSV: 2415053122234");
List<int> numbers = new List<int> { 8, 3, 1, 5, 2, 7, 4, 6 };
Console.WriteLine("Danh sach ban dau: " + string.Join(", ", numbers));


var sortedNumbers = numbers.OrderBy(n => n).ToList();
Console.WriteLine("Danh sach tang dan: " + string.Join(", ", sortedNumbers));

Console.ReadLine();
