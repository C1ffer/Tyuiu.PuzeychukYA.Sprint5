
using System;
using System.IO;
using Tyuiu.PuzeychukYA.Sprint5.Task1.V23.Lib;

namespace Tyuiu.PuzeychukYA.Sprint5.Task1.V23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Пузейчук Я. А. | ПИН-26-1";

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* Спринт №5                                                             *");
            Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл               *");
            Console.WriteLine("* Задание #1                                                            *");
            Console.WriteLine("* Вариант #23                                                           *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИН-26-1                        *");
            Console.WriteLine("************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                      *");
            Console.WriteLine("************************************************************************");

            int start = -5;
            int stop = 5;

            Console.WriteLine("Начало диапазона = " + start);
            Console.WriteLine("Конец диапазона = " + stop);
            Console.WriteLine("Шаг = 1");

            string way = ds.SaveToFileTextData(start, stop);

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                            *");
            Console.WriteLine("************************************************************************");

            string[] values = File.ReadAllLines(way);

            Console.WriteLine("---------------------");
            Console.WriteLine("|   x   |    F(x)   |");
            Console.WriteLine("---------------------");

            for (int i = 0; i < values.Length; i++)
            {
                int x = start + i;

                Console.WriteLine($"| {x,5} | {values[i],8} |");
            }

            Console.WriteLine("---------------------");

            Console.WriteLine("Файл: " + way);
            Console.WriteLine("Создан!");

            Console.ReadKey();
        }
    }
}
