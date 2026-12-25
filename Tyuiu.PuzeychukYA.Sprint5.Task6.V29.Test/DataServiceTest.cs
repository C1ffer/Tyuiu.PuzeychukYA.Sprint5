
using Tyuiu.PuzeychukYA.Sprint5.Task6.V29.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task6.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckExistFile()
        {
            string path = Path.Combine(
                @"C:\Users\Asus\source\repos\Tyuiu.PuzeychukYA.Sprint5",
                "InPutDataFileTask6V29.txt"
            );

            FileInfo fileInfo = new FileInfo(path);

            bool fileExist = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExist);
        }

        [TestMethod]
        public void CheckCorrectWordCount()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(
                    path,
                    "сильных, состоит из примеры! машина ученик"
                );

                int res = ds.LoadFromDataFile(path);

                int wait = 3;

                Assert.AreEqual(wait, res);
            }
            finally
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}
