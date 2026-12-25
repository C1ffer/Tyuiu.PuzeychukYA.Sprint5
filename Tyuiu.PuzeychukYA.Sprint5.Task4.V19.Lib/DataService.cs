
using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Globalization;

namespace Tyuiu.PuzeychukYA.Sprint5.Task4.V19.Lib
{
    public class DataService : ISprint5Task4V19
    {
        public DataService()
        {
        }

        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path);

            double x = Convert.ToDouble(strX, CultureInfo.InvariantCulture);

            double res = Math.Round(Math.Pow(x / Math.Cos(x), 2), 3);

            return res;
        }
    }
}
