using System.Numerics;
using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.PisarevMA.Sprint4.Task3.V30.Lib
{
    public class DataService : ISprint4Task3V30
    {
        public int Calculate(int[,] array)
        {
            int rows = array.GetUpperBound(0) + 1;
            int columns = array.Length / rows;

            int m = array[2, 0];

            for (int j = 1; j < 5; j++)
            {
                if (array[2, j] > m)
                {
                    m = array[2, j];
                }
            }


            return m;
        }
    }
}
