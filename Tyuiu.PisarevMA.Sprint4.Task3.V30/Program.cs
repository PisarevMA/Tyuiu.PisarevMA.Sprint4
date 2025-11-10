using Tyuiu.PisarevMA.Sprint4.Task3.V30.Lib;
DataService ds = new DataService();
Console.Title = "Спринт 4 | Выполнил: Писарев М. А. | АСОиУб-25-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт 4                                                                *");
Console.WriteLine("* Тема: Одномерные массивы (статический ввод)                             *");
Console.WriteLine("* Задание #3                                                              *");
Console.WriteLine("* Вариант #30                                                             *");
Console.WriteLine("* Выполнил: Писарев Максим Алексеевич | АСОиУб-25-1                       *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дан двумерный целочисленный массив 5 на 5 элементов, заполненный        *");
Console.WriteLine("* статическими значениями в диапазоне от 1 до 6. Найдите максимальный     *");
Console.WriteLine("* элемент в третьей строке массива.                                       *");
Console.WriteLine("***************************************************************************");

int[,] mtrx = new int[5, 5] { { 2, 4, 3, 5, 1 }, 
                              { 6, 6, 1, 2, 6 }, 
                              { 3, 3, 2, 1, 5 }, 
                              { 6, 4, 1, 3, 3 }, 
                              { 5, 1, 1, 6, 4 } };

int rows = mtrx.GetUpperBound(0) + 1;
int columns = mtrx.Length / rows;

Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

Console.WriteLine("Массив: ");
for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < columns; j++)
    {
        Console.Write($"{mtrx[i, j]} \t");
    }

    Console.WriteLine();
}

Console.WriteLine();


Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

int res = ds.Calculate(mtrx);
Console.WriteLine("Максимальный элемент в третьей строке массива = " + res);

Console.ReadKey();