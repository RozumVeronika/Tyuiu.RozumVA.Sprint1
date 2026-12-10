using System;
using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.RozumVA.Sprint1.Task3.V4.Lib
{
    public class DataService : ISprint1Task3V4
    {
        public double PurchaseAmount(double priceNotebook, double priceCover, int quantity)
        {
            double res = (priceNotebook + priceCover) * quantity;
            return Math.Round(res, 3);
        }
    }
}