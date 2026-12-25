
using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Globalization;

namespace Tyuiu.PuzeychukYA.Sprint5.Task5.V13.Lib
{
    public class DataService : ISprint5Task5V13
    {
        public DataService()
        {
        }

        public double LoadFromDataFile(string path)
        {
            string str = File.ReadAllText(path);

            string[] numbers = str.Split(
                new char[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            );

            double sum = 0;
            int count = 0;

            foreach (string number in numbers)
            {
                double x = double.Parse(
                    number,
                    CultureInfo.InvariantCulture
                );

                if (x >= -1.5 && x <= 1.5)
                {
                    sum += x;
                    count++;
                }
            }

            if (count == 0)
            {
                return 0;
            }

            double res = Math.Round(sum / count, 3);

            return res;
        }
    }
}
