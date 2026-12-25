using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task3.V10.Lib
{
    public class DataService : ISprint5Task3V10
    {
        public DataService()
        {
        }

        public string SaveToFileTextData(int x)
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "OutPutFileTask3_" + Guid.NewGuid().ToString() + ".bin"
            );

            double res = Math.Round(
                -Math.Pow(x, 3) + 4 * Math.Pow(x, 2) - (3.0 / 2) * x,
                3
            );

            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create)))
            {
                writer.Write(res);
            }

            return path;
        }
    }
}