using System;
using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.RozumVA.Sprint1.Task7.V5.Lib
{
    public class DataService : ISprint1Task7V5
    {
        public double Calculate(double x)
        {
            if (x == 0 || Math.Abs(Math.Cos(x)) < 1e-12)
            {
                throw new ArgumentException("Выражение не определено");
            }

            double z = Math.Log(Math.Abs(Math.Cos(x))) /
                       Math.Log(1 + x * x);

            return Math.Round(z, 3);
        }
    }
}