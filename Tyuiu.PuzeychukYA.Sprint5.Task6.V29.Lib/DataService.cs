
using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Tyuiu.PuzeychukYA.Sprint5.Task6.V29.Lib
{
    public class DataService : ISprint5Task6V29
    {
        public DataService()
        {
        }

        public int LoadFromDataFile(string path)
        {
            string str = File.ReadAllText(path);

            MatchCollection words = Regex.Matches(str, @"\p{L}+");

            int count = 0;

            foreach (Match word in words)
            {
                if (word.Value.Length == 7)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
