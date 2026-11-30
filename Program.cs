// // Задание 1.1
// string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
// for (int i = days.Length - 1; i >= 0; i--)
// {
//     Console.WriteLine($"{i}: {days[i]}");
// }

// // Задание 1.2
// double[] temps = { -4.5, -1.0, 2.3, 0.0, -7.2, 1.5, -2.8 };
// foreach (double t in temps)
// {
//     Console.Write(t + " ");
// }
// Console.WriteLine();

// // Задание 2
// int[] prices = { 120, 45, 300, 80, 15, 210 };
// int sum = 0;
// int expensiveCount = 0;
// foreach (int price in prices)
// {
//     sum += price;
//     if (price > 100)
//     {
//         expensiveCount++;
//     }
// }
// double avgPrice = (double)sum / prices.Length;
// Console.WriteLine($"Сумма: {sum}, средняя цена: {avgPrice:F2}, дороже 100: {expensiveCount}");

// // Задание 3
// int[] prices3 = { 120, 45, 300, 80, 15, 210 };
// int minPrice = prices3[0];
// int maxIndex = 0;
// for (int i = 1; i < prices3.Length; i++)
// {
//     if (prices3[i] < minPrice)
//     {
//         minPrice = prices3[i];
//     }
//     if (prices3[i] > prices3[maxIndex])
//     {
//         maxIndex = i;
//     }
// }
// Console.WriteLine($"Минимум: {minPrice}, индекс самого дорогого: {maxIndex}");

// // Задание 4
// int[] balance = { 100, -50, 20, -5, 0, 75 };
// for (int i = 0; i < balance.Length; i++)
// {
//     if (balance[i] < 0)
//     {
//         balance[i] = 0;
//     }
// }
// foreach (int b in balance)
// {
//     Console.Write(b + " ");
// }
// Console.WriteLine();

// // Задание 5
// int[] userNumbers = new int[5];
// for (int i = 0; i < userNumbers.Length; i++)
// {
//     Console.Write($"Введите число {i + 1}: ");
//     userNumbers[i] = int.Parse(Console.ReadLine()!);
// }
// int evenCount = 0;
// Console.Write("В обратном порядке: ");
// for (int i = userNumbers.Length - 1; i >= 0; i--)
// {
//     Console.Write(userNumbers[i] + " ");
//     if (userNumbers[i] % 2 == 0)
//     {
//         evenCount++;
//     }
// }
// Console.WriteLine($"\nЧётных чисел: {evenCount}");

// // Задание 6
// string[] names = { "Анна", "Игорь", "Мария", "Олег", "Ольга" };
// Console.Write("Введите имя для поиска: ");
// string searchName = Console.ReadLine()!;
// int foundIndex = -1;
// for (int i = 0; i < names.Length; i++)
// {
//     if (names[i].Equals(searchName, StringComparison.OrdinalIgnoreCase))
//     {
//         foundIndex = i;
//         break;
//     }
// }
// if (foundIndex != -1)
//     Console.WriteLine($"Позиция в массиве (индекс): {foundIndex}");
// else
//     Console.WriteLine("Не найдено");

// Итоговая задача. «Журнал оценок»
int[] grades = { 5, 4, 5, 3, 4, 5, 5, 4 };

Console.Write("Все оценки: ");
foreach (int g in grades)
{
    Console.Write(g + " ");
}
Console.WriteLine();

int total = 0;
int maxGrade = grades[0];
int minGrade = grades[0];
int twos = 0;
int fives = 0;

for (int i = 0; i < grades.Length; i++)
{
    total += grades[i];
    if (grades[i] > maxGrade) maxGrade = grades[i];
    if (grades[i] < minGrade) minGrade = grades[i];
    if (grades[i] == 2) twos++;
    if (grades[i] == 5) fives++;
}

double averageGrade = (double)total / grades.Length;

Console.WriteLine($"Средняя оценка: {averageGrade:F2}");
Console.WriteLine($"Наибольшая оценка: {maxGrade}, наименьшая: {minGrade}");
Console.WriteLine($"Количество двоек: {twos}, количество пятёрок: {fives}");

if (averageGrade >= 4.5)
    Console.WriteLine("Статус: Отличник");
else if (averageGrade >= 3.5)
    Console.WriteLine("Статус: Хорошист");
else
    Console.WriteLine("Статус: Есть над чем поработать");

// // Дополнительное задание
// int[] arr = { 1, 2, 3, 4, 5, 6 };
// for (int i = 0; i < arr.Length / 2; i++)
// {
//     int temp = arr[i];
//     arr[i] = arr[arr.Length - 1 - i];
//     arr[arr.Length - 1 - i] = temp;
// }
// foreach (int x in arr)
// {
//     Console.Write(x + " ");
// }
