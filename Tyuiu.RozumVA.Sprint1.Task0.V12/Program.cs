using Tyuiu.RozumVA.Sprint1.Task0.V12.Lib;

Console.Title = "Спринт #1 | Выполнила: Розум В.А. | ИСПб-26-1";

Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #1                                                               *");
Console.WriteLine("* Тема: Базовые навыки работы в C#                                        *");
Console.WriteLine("* Задание #0                                                              *");
Console.WriteLine("* Вариант #12                                                             *");
Console.WriteLine("* Выполнила: Розум Вероника Андреевна | ИСПб-26-1                     *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Написать программу, которая вычисляет выражение (5*2 - 2) / 4 * 3 и     *");
Console.WriteLine("* печатает результат на экране.                                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("Выражение: (5 * 2 - 2) / 4 * 3");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
Console.WriteLine(ds.Calculate());

Console.ReadKey();