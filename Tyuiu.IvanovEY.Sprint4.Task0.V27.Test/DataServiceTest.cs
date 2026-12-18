using Tyuiu.IvanovEY.Sprint4.Task0.V27.Lib;

namespace Tyuiu.IvanovEY.Sprint4.Task0.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            int[] numsArray = { 7, 4, 3, 2, 1, 5, 9, 8, 7, 4 };
            int expected = 6615;

            int res = ds.GetMultOddArrEl(numsArray);

            Assert.AreEqual(expected, res);
        }
    }
}
