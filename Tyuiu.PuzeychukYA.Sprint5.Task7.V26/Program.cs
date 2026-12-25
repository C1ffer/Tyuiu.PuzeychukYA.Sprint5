
using Tyuiu.PuzeychukYA.Sprint5.Task7.V26.Lib;
using System;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task7.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Пузейчук Я. А. | ПИН-26-1";

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* Спринт №5                                                             *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту               *");
            Console.WriteLine("* Задание #7                                                            *");
            Console.WriteLine("* Вариант #26                                                           *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИН-26-1                        *");
            Console.WriteLine("************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                      *");
            Console.WriteLine("************************************************************************");

            string path = Path.Combine(@"C:\Users\Asus\source\repos\Tyuiu.PuzeychukYA.Sprint5\InPutDataFileTask7V26.txt");

            Console.WriteLine("Замена всех английских слов на слово word");

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                            *");
            Console.WriteLine("************************************************************************");

            string res = ds.LoadDataAndSave(path);

            string result = File.ReadAllText(res);

            Console.WriteLine("Полученный результат:");
            Console.WriteLine(result);

            Console.WriteLine("************************************************************************");
            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Создан!");

            Console.ReadKey();
        }
    }
}
