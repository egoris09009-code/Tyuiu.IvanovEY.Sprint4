using System;
using Tyuiu.IvanovEY.Sprint4.Task6.V16.Lib;

namespace Tyuiu.IvanovEY.Sprint4.Task6.V16
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            string[] array = { "Автомобиль", "Велосипед", "Самолет", "Поезд", "Трамвай", "Троллейбус", "Метро" };

            Console.Title = "Спринт #4 | Выполнил: Иванов Е.Ю. | ИСТНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Класс Array                                                       *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #16                                                             *");
            Console.WriteLine("* Выполнил: Иванов Е.Ю. | ИСТНб-26-1                                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан строковый массив данных [\"Автомобиль\", \"Велосипед\", \"Самолет\",       *");
            Console.WriteLine("* \"Поезд\", \"Трамвай\", \"Троллейбус\", \"Метро\"], используя класс Array,       *");
            Console.WriteLine("* выведите элементы массива, длина которых равна 7 символам.              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("* Массив: Автомобиль, Велосипед, Самолет, Поезд, Трамвай, Троллейбус,     *");
            Console.WriteLine("* Метро                                                                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            string[] result = ds.Calculate(array);
            for (int i = 0; i < result.Length; i++)
            {
                Console.WriteLine("* " + result[i] + "                                                                 *");
            }

            Console.WriteLine("***************************************************************************");
            Console.ReadLine();
        }
    }
}