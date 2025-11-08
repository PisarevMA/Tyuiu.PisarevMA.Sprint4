using Tyuiu.PisarevMA.Sprint4.Task0.V6.Lib;
namespace Tyuiu.PisarevMA.Sprint4.Task0.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumOddArrEl()
        {
            DataService ds = new DataService();
            int[] array = { 1, 6, 3, 7, 5, 4, 2, 7, 8, 9 };
            int m = ds.GetSumOddArrEl(array);
            int wait = 32;
            Assert.AreEqual(m, wait);
        }
    }
}
