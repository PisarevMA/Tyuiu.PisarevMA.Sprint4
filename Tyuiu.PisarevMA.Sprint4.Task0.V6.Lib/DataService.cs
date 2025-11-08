using tyuiu.cources.programming.interfaces.Sprint4;
namespace Tyuiu.PisarevMA.Sprint4.Task0.V6.Lib
{
    public class DataService : ISprint4Task0V6

    {
        public int GetSumOddArrEl(int[] array)
        {
            int m = 0;
            for (int i = 0; i <= array.Length - 1; i++)
            {
                if (array[i] % 2 != 0)
                {
                    m += array[i];
                }
                    
            }

            return m;
        }
    }
}
