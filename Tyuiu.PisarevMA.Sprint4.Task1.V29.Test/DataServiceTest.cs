using Tyuiu.PisarevMA.Sprint4.Task1.V29.Lib;
namespace Tyuiu.PisarevMA.Sprint4.Task1.V29.Test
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
            int wait = 14;

            Assert.AreEqual(wait, res);
        }
    }
}
