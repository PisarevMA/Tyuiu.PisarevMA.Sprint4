using Tyuiu.PisarevMA.Sprint4.Task2.V15.Lib;
namespace Tyuiu.PisarevMA.Sprint4.Task2.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[] numsarray = { 4, 0, 3, 12, 11 };

            int res = ds.Calculate(numsarray);
            int wait = 16;

            Assert.AreEqual(wait, res);
        }
    }
}
