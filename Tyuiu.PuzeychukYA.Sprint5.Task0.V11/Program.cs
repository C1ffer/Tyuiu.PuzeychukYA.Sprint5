
using System;
using System.IO;
using Tyuiu.PuzeychukYA.Sprint5.Task0.V11.Lib;

namespace Tyuiu.PuzeychukYA.Sprint5.Task0.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Пузейчук Я. А. | ПИН-26-1";

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* Спринт №5                                                            *");
            Console.WriteLine("* Тема: Класс File. Запись данных в текстовый файл                     *");
            Console.WriteLine("* Задание #0                                                           *");
            Console.WriteLine("* Вариант #11                                                          *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИН-26-1                       *");
            Console.WriteLine("************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                     *");
            Console.WriteLine("************************************************************************");

            int x = 3;

            Console.WriteLine($"Переменная x = {x}");

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                           *");
            Console.WriteLine("************************************************************************");

            string path = ds.SaveToFileTextData(x);
            string result = File.ReadAllText(path);

            Console.WriteLine("Значение выражения: " + result);
            Console.WriteLine("Файл: " + path);
            Console.WriteLine("Создан!");

            Console.ReadKey();
        }
    }
}
