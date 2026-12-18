using System;
using Tyuiu.IvanovEY.Sprint4.Task7.V28.Lib;

namespace Tyuiu.IvanovEY.Sprint4.Task7.V28
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            string value = "623351179845632";
            int n = 5;
            int m = 3;

            Console.Title = "Спринт #4 | Выполнил: Иванов Е.Ю. | ИСТНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #28                                                             *");
            Console.WriteLine("* Выполнил: Иванов Е.Ю. | ИСТНб-26-1                                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана строка из одноразрядных цифр \"623351179845632\". Преобразуйте ее    *");
            Console.WriteLine("* в матрицу 5 на 3 и подсчитайте произведение четных чисел.               *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("* Строка: " + value);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            int result = ds.Calculate(n, m, value);
            Console.WriteLine(result);
            Console.WriteLine("***************************************************************************");
            Console.ReadLine();
        }
    }
}