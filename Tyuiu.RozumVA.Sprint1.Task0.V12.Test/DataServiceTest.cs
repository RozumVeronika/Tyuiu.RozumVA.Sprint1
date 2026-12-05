using Tyuiu.RozumVA.Sprint1.Task0.V12.Lib;
namespace Tyuiu.RozumVA.Sprint1.Task0.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckCalculateValid()
        {
            DataService ds = new DataService();
            var res = ds.Calculate();
            Assert.AreEqual(6.0, res);
        }
    }
}
