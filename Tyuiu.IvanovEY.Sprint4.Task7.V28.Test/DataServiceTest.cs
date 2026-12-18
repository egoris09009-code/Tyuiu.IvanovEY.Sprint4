using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.IvanovEY.Sprint4.Task7.V28.Lib;

namespace Tyuiu.IvanovEY.Sprint4.Task7.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            string value = "623351179845632";
            int n = 5;
            int m = 3;

            int expected = 4608;

            int res = ds.Calculate(n, m, value);
            Assert.AreEqual(expected, res);
        }
    }
}