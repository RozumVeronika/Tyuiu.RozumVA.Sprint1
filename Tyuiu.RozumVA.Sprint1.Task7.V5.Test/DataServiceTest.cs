using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint1.Task7.V5.Lib;

namespace Tyuiu.RozumVA.Sprint1.Task7.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidateExpression()
        {
            DataService ds = new DataService();

            double x = 1.0;
            double wait = -0.888;

            var res = ds.Calculate(x);

            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidateExpressionSecondValue()
        {
            DataService ds = new DataService();

            double x = 2.0;
            double wait = -0.545;

            var res = ds.Calculate(x);

            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidateExpressionZero()
        {
            DataService ds = new DataService();

            try
            {
                ds.Calculate(0);
                Assert.Fail("Ожидалось исключение");
            }
            catch (ArgumentException)
            {
            }
        }
    }
}