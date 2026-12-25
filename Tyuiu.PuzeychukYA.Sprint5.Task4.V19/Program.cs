
using Tyuiu.PuzeychukYA.Sprint5.Task4.V19.Lib;
using System;
using System.Globalization;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task4.V19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Пузейчук Я. А. | ПИН-26-1";

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* Спринт №5                                                             *");
            Console.WriteLine("* Тема: Чтение данных из текстового файла                               *");
            Console.WriteLine("* Задание #4                                                            *");
            Console.WriteLine("* Вариант #19                                                           *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИН-26-1                        *");
            Console.WriteLine("************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                      *");
            Console.WriteLine("************************************************************************");

            string path = (@"C:\Users\Asus\source\repos\Tyuiu.PuzeychukYA.Sprint5\InPutDataFileTask4V19.txt");

            string strX = File.ReadAllText(path);

            double x = Convert.ToDouble(strX, CultureInfo.InvariantCulture);

            Console.WriteLine($"Значение переменной X = {x}");

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                            *");
            Console.WriteLine("************************************************************************");

            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("Файл: " + path);
            Console.WriteLine("Файл прочитан!");
            Console.WriteLine("Значение выражения = " + res.ToString("F3", CultureInfo.InvariantCulture));

            Console.ReadKey();
        }
    }
}
