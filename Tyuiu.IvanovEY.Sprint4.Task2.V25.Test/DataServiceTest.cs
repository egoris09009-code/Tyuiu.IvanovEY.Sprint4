using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.IvanovEY.Sprint4.Task2.V25.Lib;

namespace Tyuiu.IvanovEY.Sprint4.Task2.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[] array = { 3, 4, 5, 6, 7, 8, 9, 4, 6, 8, 4 };
            int expected = 147456;

            int res = ds.Calculate(array);
            Assert.AreEqual(expected, res);
        }
    }
}