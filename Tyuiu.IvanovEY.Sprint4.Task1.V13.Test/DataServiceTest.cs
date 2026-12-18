using Tyuiu.IvanovEY.Sprint4.Task1.V13.Lib;

namespace Tyuiu.IvanovEY.Sprint4.Task1.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[] array = { 8, 1, 5, 4, 2, 1, 2, 7, 6, 1 };
            int expected = 22;

            int res = ds.Calculate(array);
            Assert.AreEqual(expected, res);
        }
    }
}