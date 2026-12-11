using System;
using Tyuiu.RozumVA.Sprint1.Task7.V5.Lib;

namespace Tyuiu.RozumVA.Sprint1.Task7.V5
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #1 | Выполнила: Розум В. А. | ИСПб-26-1";

            Console.WriteLine("****************************************************************");
            Console.WriteLine("* Спринт #1                                                    *");
            Console.WriteLine("* Тема: Вычисление математического выражения                   *");
            Console.WriteLine("* Задание #7                                                   *");
            Console.WriteLine("* Вариант #5                                                   *");
            Console.WriteLine("* Выполнила: Розум Вероника Андреевна | ИСПб-26-1              *");
            Console.WriteLine("****************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                     *");
            Console.WriteLine("* Вычислить математическое выражение по введенному значению X. *");
            Console.WriteLine("* Результат округлить до 3 знаков после запятой.               *");
            Console.WriteLine("****************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                             *");
            Console.WriteLine("****************************************************************");

            Console.WriteLine("Введите значение X:");
            double x = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("****************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                   *");
            Console.WriteLine("****************************************************************");

            try
            {
                Console.WriteLine("Z = " + ds.Calculate(x).ToString("F3"));
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}