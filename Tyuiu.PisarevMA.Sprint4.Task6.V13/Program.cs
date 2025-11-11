using Tyuiu.PisarevMA.Sprint4.Task6.V13.Lib;
DataService ds = new DataService();
Console.Title = "Спринт 4 | Выполнил: Писарев М. А. | АСОиУб-25-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт 4                                                                *");
Console.WriteLine("* Тема: Класс Array                                                       *");
Console.WriteLine("* Задание #6                                                              *");
Console.WriteLine("* Вариант #13                                                             *");
Console.WriteLine("* Выполнил: Писарев Максим Алексеевич | АСОиУб-25-1                       *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Дан строковый массив данных используя класс Array подсчитайте           *");
Console.WriteLine("* количество элементов, длина которых больше 4                            *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

var prog = new string[] { "Ford", "Toyota", "Honda", "Chevrolet", "Mercedes", "BMW", "Audi" };

Console.WriteLine("Исходный массив:");
for (int i = 0; i <= prog.Length - 1; i++)
{
    Console.WriteLine(prog[i]);
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine("Количество элементов длина которых больше 4: ");

int res = ds.Calculate(prog);

Console.WriteLine(res);

Console.ReadKey();
