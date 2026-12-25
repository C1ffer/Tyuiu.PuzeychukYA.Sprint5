using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task2.V26.Lib
{
    public class DataService : ISprint5Task2V26
    {
        public DataService()
        {
        }

        public string SaveToFileTextData(int[,] matrix)
        {
            string fileName = "OutPutFileTask2V26_"
                + Guid.NewGuid().ToString() + ".csv";

            string path = Path.Combine(
                Path.GetTempPath(),
                fileName
            );

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                string[] values = new string[columns];

                for (int j = 0; j < columns; j++)
                {
                    int value = matrix[i, j];

                    if (value > 0)
                    {
                        value = 1;
                    }
                    else if (value < 0)
                    {
                        value = 0;
                    }

                    values[j] = value.ToString();
                }

                lines[i] = string.Join(";", values);
            }

            File.WriteAllText(
                path,
                string.Join(Environment.NewLine, lines)
            );

            return path;
        }
    }
}