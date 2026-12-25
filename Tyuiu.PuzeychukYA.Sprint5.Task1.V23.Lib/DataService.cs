using System;
using System.Globalization;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.PuzeychukYA.Sprint5.Task1.V23.Lib
{
    public class DataService : ISprint5Task1V23
    {
        public DataService()
        {
        }

        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask1V23_" + Guid.NewGuid().ToString() + ".txt"
            );

            StringBuilder result = new StringBuilder();

            for (int x = startValue; x <= stopValue; x++)
            {
                double y;

                if (x + 2 == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Cos(x) + Math.Cos(x) / (x + 2) - 3 * x;
                }

                y = Math.Round(y, 2);

                result.AppendLine(y.ToString("F2", CultureInfo.InvariantCulture));
            }

            File.WriteAllText(path, result.ToString());

            return path;
        }
    }
}