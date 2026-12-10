using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint1.Task5.V7.Lib;

namespace Tyuiu.RozumVA.Sprint1.Task5.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidateExpression()
        {
            DataService ds = new DataService();

            double f = 90;
            int wait = 3;

            var res = ds.AngleToHoursMinutes(f);
            Assert.AreEqual(wait, res);
        }
    }
}