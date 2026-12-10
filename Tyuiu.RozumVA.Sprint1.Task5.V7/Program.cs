using System;
using System.Globalization;
using Tyuiu.RozumVA.Sprint1.Task5.V7.Lib;

namespace Tyuiu.RozumVA.Sprint1.Task5.V7
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #1 | Выполнила: Розум В. А. | ИСПб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Преобразование типов и класс Convert                              *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #7                                                              *");
            Console.WriteLine("* Выполнила: Розум Вероника Андреевна | ИСПб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Определить h - полное количество часов прошедших от начала суток до того*");
            Console.WriteLine("* момента (в первой половине дня), когда часовая стрелка повернулась на f *");
            Console.WriteLine("* градусов (0<f<360, f - вещественное число).                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            double f;

            Console.WriteLine("Введите значение угла f (градусов):");
            f = Convert.ToDouble(Console.ReadLine()!.Replace(',', '.'), CultureInfo.InvariantCulture);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.AngleToHoursMinutes(f));

            Console.ReadKey();
        }
    }
}