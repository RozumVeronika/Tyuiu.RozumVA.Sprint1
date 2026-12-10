using System;
using System.Globalization;
using Tyuiu.RozumVA.Sprint1.Task3.V4.Lib;

namespace Tyuiu.RozumVA.Sprint1.Task3.V4
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #1 | Выполнила: Розум В. А. | ИСПб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #1                                                               *");
            Console.WriteLine("* Тема: Операторы составного присваивания                                 *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #4                                                              *");
            Console.WriteLine("* Выполнила: Розум ВЕроника Анлреевна | ИСПб-26-1                                                  *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу вычисления стоимости покупки, состоящей из нескольких   *");
            Console.WriteLine("* тетрадей и такого же количества обложек к ним. Ответ округлите до 3       *");
            Console.WriteLine("* знаков после запятой.                                                   *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            double priceNotebook, priceCover;
            int quantity;

            Console.WriteLine("Введите цену тетради (руб.):");
            priceNotebook = Convert.ToDouble(Console.ReadLine()!.Replace(',', '.'), CultureInfo.InvariantCulture);

            Console.WriteLine("Введите цену обложки (руб.):");
            priceCover = Convert.ToDouble(Console.ReadLine()!.Replace(',', '.'), CultureInfo.InvariantCulture);

            Console.WriteLine("Введите количество комплектов (шт.):");
            quantity = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.PurchaseAmount(priceNotebook, priceCover, quantity));

            Console.ReadKey();
        }
    }
}