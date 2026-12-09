using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint1.Task1.V10.Lib;

namespace Tyuiu.RozumVA.Sprint1.Task1.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidateExpression()
        {
            DataService ds = new DataService();

            double x = 2;
            double y = 4;

            var res = ds.Calculate(x, y);

            Assert.AreEqual(2.0, res);
        }
    }
}