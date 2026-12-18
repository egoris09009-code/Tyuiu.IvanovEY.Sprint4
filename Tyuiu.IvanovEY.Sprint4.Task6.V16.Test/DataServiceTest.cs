using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.IvanovEY.Sprint4.Task6.V16.Lib;

namespace Tyuiu.IvanovEY.Sprint4.Task6.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            string[] array = { "Автомобиль", "Велосипед", "Самолет", "Поезд", "Трамвай", "Троллейбус", "Метро" };
            string[] expected = { "Самолет", "Трамвай" };

            string[] res = ds.Calculate(array);
            CollectionAssert.AreEqual(expected, res);
        }
    }
}