using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint1.Task2.V27.Lib;

namespace Tyuiu.RozumVA.Sprint1.Task2.V27.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidateExpression()
        {
            DataService ds = new DataService();
            int x = 5;
            var res = ds.CalculateSquarePerimetr(x);
            Assert.AreEqual(20, res);
        }
    }
}