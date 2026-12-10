using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint1.Task6.V5.Lib;

namespace Tyuiu.RozumVA.Sprint1.Task6.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidateExpression()
        {
            DataService ds = new DataService();

            string input = "казак пошел в шалаш и увидел дом";
            string wait = "казак шалаш";

            var res = ds.CheckSymmetricalWords(input);
            Assert.AreEqual(wait, res);
        }
    }
}