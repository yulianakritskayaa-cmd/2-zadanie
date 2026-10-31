namespace Example
{
    class Program
    {
        static void Main()
        {
            Console.Write("Введите трехзначное число: ");

            int number = Math.Abs(int.Parse(Console.ReadLine()));
            Console.WriteLine("изменение для гитхаба");
            Console.WriteLine("изменение для гитхаба"); 
            Console.WriteLine("Изменение для фигмы."); Console.WriteLine("Изменение для фигмы."); Console.WriteLine("Изменение для фигмы."); Console.WriteLine("Изменение для фигмы."); Console.WriteLine("Изменение для фигмы.");
            // Разбиваем трехзначное число на отдельные цифры
            int digit1 = number / 100;         // Первая цифра 
            int digit2 = (number / 10) % 10;   // Вторая цифра 
            int digit3 = number % 10;          // Третья цифра 

            // Находим наибольшую цифру с помощью тернарного оператора
            int maxDigit = digit1 > digit2 ? digit1 : digit2;
            maxDigit = maxDigit > digit3 ? maxDigit : digit3;

            // Вывод результата
            Console.WriteLine($"Наибольшая цифра в числе: {maxDigit}");
        }
    }
}