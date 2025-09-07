using System;
using System.ComponentModel.Design;
using System.Globalization;

namespace DZ1_Arlachev_Alexey
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание №1\n\n");
            int number;
            bool Valid= false;
            while (!Valid)
            {
                Console.WriteLine("Введите число в диапазоне от 1 до 100:");
                string input = Console.ReadLine();
                if (int.TryParse(input, out number) && number >= 1 && number <= 100)
                {
                    Valid = true;
                    if (number % 3 == 0 && number % 5 == 0)
                    {
                        Console.WriteLine("Fizz Buzz\n\n");
                    }
                    else if (number % 5 == 0)
                    {
                        Console.WriteLine("Buzz\n\n");
                    }
                    else if (number % 3 == 0)
                    {
                        Console.WriteLine("Fizz\n\n");
                    }
                    else
                    {
                        Console.WriteLine("Ваше число " + number + " не кратно ни 3 ни 5\n\n");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка! \n\n");
                }
            }


            Console.WriteLine("Задание №2\n\n");
            double num, percent;
            Console.WriteLine("Введите число");
            num = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите процент");
            percent = double.Parse(Console.ReadLine());
            double per = num/100*percent;
            Console.WriteLine(percent +" процентов от числа " +num +" будет " +per +"\n\n");


            Console.WriteLine("Задание №3\n\n");
            bool dig = false;
            string digit1, digit2, digit3, digit4;
            Console.WriteLine("Введите четыре цифры от 1 до 9:");
            do
            {
                Console.Write("Цифра 1: ");
                digit1 = Console.ReadLine();
                if (digit1.Length != 1 || !char.IsDigit(digit1[0]))
                {
                    Console.WriteLine("Ошибка! ");
                    dig = false;
                }
                else
                {
                    dig = true;
                }
            }
            while (dig != true);
            do
            {
                Console.Write("Цифра 2: ");
                digit2 = Console.ReadLine();
                if (digit2.Length != 1 || !char.IsDigit(digit2[0]))
                {
                    Console.WriteLine("Ошибка! ");
                    dig = false;
                }
                else
                {
                    dig = true;
                }
            }
            while (dig != true);
            do
            {
                Console.Write("Цифра 3: ");
                digit3 = Console.ReadLine();
                if (digit3.Length != 1 || !char.IsDigit(digit3[0]))
                {
                    Console.WriteLine("Ошибка! ");
                    dig = false;
                }
                else
                {
                    dig = true;
                }
            }
            while (dig != true);
            do
            {
                Console.Write("Цифра 4: ");
                digit4 = Console.ReadLine();
                if (digit4.Length != 1 || !char.IsDigit(digit4[0]))
                {
                    Console.WriteLine("Ошибка! ");
                    dig = false;
                }
                else
                {
                    dig = true;
                }
            }
            while (dig != true);
            string alldigits = digit1 + digit2 + digit3 + digit4;
            int result = int.Parse(alldigits);
            Console.WriteLine($"Полученное число: {result}\n\n");


            Console.WriteLine("Задание №4\n\n");
            bool flag = false;
            string numberStr;
            int numb=0;
            do
            {
                Console.WriteLine("Введите шестизначное число:");
                numberStr = Console.ReadLine();

                if (numberStr.Length == 6 && int.TryParse(numberStr, out numb))
                {
                    flag = true; 
                }
                else
                {
                    Console.WriteLine("Ошибка! ");
                    flag = false;
                }
            }
            while (!flag);
            Console.WriteLine("Введите порядковый номера числа для обмена (от 1 до 6):");
            Console.Write("Первый номер: ");
            int position1;
            do
            {
                position1 = int.Parse(Console.ReadLine());
            }
            while (position1 < 1 || position1 > 6);
            Console.Write("Второй номер: ");
            int position2;
            do
            {
                position2 = int.Parse(Console.ReadLine());
            }
            while (position2 < 1 || position2 > 6);
            char[] digits = numberStr.ToCharArray();
            char temp = digits[position1 - 1];
            digits[position1 - 1] = digits[position2 - 1];
            digits[position2 - 1] = temp;
            string resultStr = new string(digits);
            int res = int.Parse(resultStr);
            Console.WriteLine($"Исходное число: {numb}");
            Console.WriteLine($"Результат: {res}\n\n");


            Console.WriteLine("Задание №5\n\n");
            Console.WriteLine("Введите дату в формате день.месяц.год (например, 22.12.2021):");
            string inpu = Console.ReadLine();
            if (DateTime.TryParseExact(inpu, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                string season;
                int month = date.Month;

                if (month == 12 || month == 1 || month == 2)
                    season = "Зима";
                else if (month == 3 || month == 4 || month == 5)
                    season = "Весна";
                else if (month == 6 || month == 7 || month == 8)
                    season = "Лето";
                else
                    season = "Осень";
                string dayOfWeek = date.ToString("dddd", new CultureInfo("ru-RU"));
                Console.WriteLine($"{season}, {dayOfWeek}\n\n");
            }
            else
            {
                Console.WriteLine("Неверный формат даты! Используйте формат: дд.мм.гггг");
            }

            Console.WriteLine("Задание №6\n\n");
            Console.WriteLine("Конвертер температуры");
            Console.WriteLine("1. Фаренгейт в Цельсий");
            Console.WriteLine("2. Цельсий в Фаренгейт");
            Console.Write("Выберите тип конвертации (1 или 2): ");
            bool chois = false;
            while(!chois)
            {int choise = int.Parse(Console.ReadLine());
                switch (choise)
                {
                    case 1:
                    {
                        Console.Write("Введите температуру в Фаренгейтах: ");
                        if (double.TryParse(Console.ReadLine(), out double fahrenheit))
                        {
                            double celsius = (fahrenheit - 32) * 5 / 9;
                            Console.WriteLine($"{fahrenheit}°F = {celsius}°C\n\n");
                            chois = true;
                        }
                        else
                        {
                            Console.WriteLine("Ошибка! Введите числовое значение.");
                        }
                        break;
                    }
                    case 2:
                    {
                        Console.Write("Введите температуру в Цельсиях: ");
                        if (double.TryParse(Console.ReadLine(), out double celsius))
                        {
                            double fahrenheit = (celsius * 9 / 5) + 32;
                            Console.WriteLine($"{celsius}°C = {fahrenheit}°F\n\n");
                            chois = true;
                        }
                        else
                        {
                            Console.WriteLine("Ошибка! Введите числовое значение.");
                        }
                        break;
                    }
                    default:
                    {
                        Console.WriteLine("Ошибка! Выберите 1 или 2.");
                    }
                    break;
                }
            }
            Console.WriteLine("Задание №7\n\n");
            Console.WriteLine("Введите два числа для определения диапазона:");
            Console.Write("Первое число: ");
            if (!int.TryParse(Console.ReadLine(), out int num1))
            {
                Console.WriteLine("Ошибка! Введите целое число.");
                return;
            }
            Console.Write("Второе число: ");
            if (!int.TryParse(Console.ReadLine(), out int num2))
            {
                Console.WriteLine("Ошибка! Введите целое число.");
                return;
            }
            int start, end;
            if (num1 < num2)
            {
                start = num1;
                end = num2;
            }
            else
            {
                {
                    start = num2;
                    end = num1;
                }
            }
                Console.WriteLine($"\nДиапазон после нормализации: от {start} до {end}");
            Console.WriteLine("Четные числа в диапазоне:");
            bool foundEven = false;
            for (int i = start; i <= end; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write(i + " ");
                    foundEven = true;
                }
            }
            if (!foundEven)
            {
                Console.WriteLine("В указанном диапазоне нет четных чисел.");
            }
        }
    }
}