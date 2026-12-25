
using Tyuiu.PuzeychukYA.Sprint5.Task6.V29.Lib;
using System;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task6.V29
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
            Console.WriteLine("* Тема: Обработка текстовых файлов                                     *");
            Console.WriteLine("* Задание #6                                                            *");
            Console.WriteLine("* Вариант #29                                                           *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИН-26-1                        *");
            Console.WriteLine("************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                      *");
            Console.WriteLine("************************************************************************");

            string path = Path.Combine(
                @"C:\Users\Asus\source\repos\Tyuiu.PuzeychukYA.Sprint5",
                "InPutDataFileTask6V29.txt"
            );

            Console.WriteLine("Длина искомых слов = 7 символов");

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                            *");
            Console.WriteLine("************************************************************************");

            if (!File.Exists(path))
            {
                Console.WriteLine("Ошибка: входной файл не найден!");
                Console.WriteLine("Путь: " + path);
                Console.ReadKey();
                return;
            }

            int res = ds.LoadFromDataFile(path);

            Console.WriteLine("Файл: " + path);
            Console.WriteLine("Файл прочитан!");
            Console.WriteLine(
                $"Количество слов длиной семь символов = {res}"
            );

            Console.WriteLine("************************************************************************");

            Console.ReadKey();
        }
    }
}
