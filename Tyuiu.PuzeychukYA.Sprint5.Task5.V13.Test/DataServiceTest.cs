
using Tyuiu.PuzeychukYA.Sprint5.Task5.V13.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task5.V13.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckExistFile()
        {
            string path = Path.Combine(
                @"C:\Users\Asus\source\repos\Tyuiu.PuzeychukYA.Sprint5",
                "InPutDataFileTask5V13.txt"
            );

            FileInfo fileInfo = new FileInfo(path);

            bool fileExist = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExist);
        }

        [TestMethod]
        public void CheckAverageValue()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(
                    path,
                    "-2 -1.5 -1 0 1.5 2"
                );

                double res = ds.LoadFromDataFile(path);
                double wait = -0.25;

                Assert.AreEqual(wait, res, 0.0001);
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

