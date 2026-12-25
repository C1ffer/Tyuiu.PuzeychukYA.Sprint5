
using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Text.RegularExpressions;

namespace Tyuiu.PuzeychukYA.Sprint5.Task7.V26.Lib
{
    public class DataService : ISprint5Task7V26

    {
        public DataService()
        {
        }

        public string LoadDataAndSave(string path)
        {
            string str = File.ReadAllText(path);

            str = Regex.Replace(
                str,
                @"\b[A-Za-z]+\b",
                "word"
            );

            string outPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V26.txt");

            File.WriteAllText(outPath, str);

            return outPath;
        }
    }
}
