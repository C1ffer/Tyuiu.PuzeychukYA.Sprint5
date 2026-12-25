
using Tyuiu.PuzeychukYA.Sprint5.Task2.V26.Lib;
using System;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task2.V26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matrix = new int[3, 3];

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Пузейчук Я. А. | ПИН-26-1";

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* Спринт №5                                                             *");
            Console.WriteLine("* Тема: Класс File. Запись структурированных данных в текстовый файл    *");
            Console.WriteLine("* Задание #2                                                            *");
            Console.WriteLine("* Вариант #26                                                           *");
            Console.WriteLine("* Выполнил: Пузейчук Ян Александрович | ПИН-26-1                        *");
            Console.WriteLine("************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                      *");
            Console.WriteLine("************************************************************************");

            Console.WriteLine("Введите элементы массива 3 на 3:");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"Элемент [{i + 1},{j + 1}]: ");

                    int value;

                    while (!int.TryParse(Console.ReadLine(), out value))
                    {
                        Console.Write("Ошибка! Введите целое число: ");
                    }

                    matrix[i, j] = value;
                }
            }

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* ИСХОДНЫЙ МАССИВ:                                                      *");
            Console.WriteLine("************************************************************************");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"{matrix[i, j]}\t");
                }

                Console.WriteLine();
            }

            string res = ds.SaveToFileTextData(matrix);

            Console.WriteLine("************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                            *");
            Console.WriteLine("************************************************************************");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"{matrix[i, j]}\t");
                }

                Console.WriteLine();
            }

            Console.WriteLine("************************************************************************");
            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Создан!");

            Console.ReadKey();
        }
    }
}
