
using Tyuiu.PuzeychukYA.Sprint5.Task7.V26.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task7.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckExistFile()
        {
            string path = Path.Combine(
                @"C:\Users\Asus\source\repos\Tyuiu.PuzeychukYA.Sprint5",
                "InPutDataFileTask7V26.txt"
            );

            Assert.IsTrue(
                File.Exists(path),
                "Входной файл InPutDataFileTask7V26.txt не найден!"
            );
        }

        [TestMethod]
        public void CheckReplaceEnglishWords()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            string outPath = Path.Combine(
                Path.GetTempPath(),
                "OutPutDataFileTask7V26.txt"
            );

            try
            {
                File.WriteAllText(
                    path,
                    "Hello world! Привет, programming CSharp."
                );

                string resultPath = ds.LoadDataAndSave(path);

                string res = File.ReadAllText(resultPath);

                string expected = "word word! Привет, word word.";

                Assert.AreEqual(expected, res);
                Assert.IsTrue(File.Exists(outPath));
            }
            finally
            {
                if (File.Exists(path))
                    File.Delete(path);

                if (File.Exists(outPath))
                    File.Delete(outPath);
            }
        }
    }
}
