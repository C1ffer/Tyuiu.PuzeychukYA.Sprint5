
using Tyuiu.PuzeychukYA.Sprint5.Task5.V13.Lib;
using System;
using System.Globalization;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task5.V13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title =
                "Спринт #5 | Выполнил: Пузейчук Я. А. | ПИН-26-1";

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* Спринт №5                                                             *");
            Console.WriteLine("* Тема: Чтение набора данных из текстового файла                        *");
            Console.WriteLine("* Задание #5                                                            *");
            Console.WriteLine("* Вариант #13                                                           *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИН-26-1                        *");
            Console.WriteLine("************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                      *");
            Console.WriteLine("************************************************************************");

            string path = Path.Combine(
                @"C:\Users\Asus\source\repos\Tyuiu.PuzeychukYA.Sprint5",
                "InPutDataFileTask5V13.txt"
            );

            Console.WriteLine("Диапазон чисел: от -1.5 до 1.5");

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                            *");
            Console.WriteLine("************************************************************************");

            if (!File.Exists(path))
            {
                Console.WriteLine("Входной файл не найден!");
                Console.WriteLine(path);
                Console.ReadKey();
                return;
            }

            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("Файл: " + path);
            Console.WriteLine("Файл прочитан!");
            Console.WriteLine(
                "Среднее значение = " +
                res.ToString("F3", CultureInfo.InvariantCulture)
            );

            Console.WriteLine("************************************************************************");

            Console.ReadKey();
        }
    }
}
