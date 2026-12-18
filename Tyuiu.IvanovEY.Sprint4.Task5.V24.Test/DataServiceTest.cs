using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.IvanovEY.Sprint4.Task5.V24.Lib;

namespace Tyuiu.IvanovEY.Sprint4.Task5.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[,] matrix = new int[5, 5]
            {
                { -3, 2, 0, 5, -1 },
                { 4, -2, 6, 0, 1 },
                { -7, 3, 2, -4, 5 },
                { 0, 1, -1, 2, 3 },
                { -5, 4, 2, -2, 0 }
            };
            int expected = 13;

            int res = ds.Calculate(matrix);
            Assert.AreEqual(expected, res);
        }
    }
}