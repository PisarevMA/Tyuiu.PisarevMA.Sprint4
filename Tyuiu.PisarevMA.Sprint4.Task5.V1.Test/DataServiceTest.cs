using Tyuiu.PisarevMA.Sprint4.Task5.V1.Lib;
namespace Tyuiu.PisarevMA.Sprint4.Task5.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] mas2 = { { 1, 2, 3, 4, 5 }, { 6, 6, 1, 2, 6 }, { 2, 1, 2, 1, 6 }, { 6, 4, 1, 2, 3 }, { 1, 1, 1, 6, 4 } };

            int[,] res = ds.Calculate(mas2);

            int[,] wait = { { 1, 1, 1, 1, 1 }, { 1, 1, 1, 1, 1 }, { 1, 1, 1, 1, 1 }, { 1, 1, 1, 1, 1 }, { 1, 1, 1, 1, 1 } };


            CollectionAssert.AreEqual(wait, res);
        }
    }
}
