using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.IvanovEY.Sprint4.Task4.V27.Lib;

namespace Tyuiu.IvanovEY.Sprint4.Task4.V27.Test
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
                { 4, 3, 9, 2, 2 },
                { 8, 4, 1, 4, 3 },
                { 3, 9, 2, 2, 5 },
                { 4, 6, 8, 5, 6 },
                { 1, 5, 2, 2, 5 }
            };
            int expected = 49;

            int res = ds.Calculate(matrix);
            Assert.AreEqual(expected, res);
        }
    }
}