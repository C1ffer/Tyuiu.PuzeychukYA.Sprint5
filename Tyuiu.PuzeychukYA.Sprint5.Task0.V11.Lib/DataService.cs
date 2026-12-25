using System;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.PuzeychukYA.Sprint5.Task0.V11.Lib
{
    public class DataService : ISprint5Task0V11
    {
        public DataService()
        {
        }

        public string SaveToFileTextData(int x)
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask0_" + Guid.NewGuid().ToString() + ".txt"
            );

            double res = Math.Round((4 - Math.Pow(x, 3)) / Math.Pow(x, 2), 3);

            File.WriteAllText(
                path,
                res.ToString("F3", CultureInfo.InvariantCulture)
            );

            return path;
        }
    }
}
