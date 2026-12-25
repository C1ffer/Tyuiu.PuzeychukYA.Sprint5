using Tyuiu.PuzeychukYA.Sprint5.Task4.V19.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task4.V19.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckExistFile()
        {
            string path = @"C:\Users\Asus\source\repos\Tyuiu.PuzeychukYA.Sprint5\InPutDataFileTask4V19.txt";

            FileInfo fileInfo = new FileInfo(path);

            bool fileExist = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExist);
        }

        [TestMethod]
        public void CheckCorrectResult()
        {
            DataService ds = new DataService();

            string path = @"C:\Users\Asus\source\repos\Tyuiu.PuzeychukYA.Sprint5\InPutDataFileTask4V19.txt";

            double res = ds.LoadFromDataFile(path);

            double wait = 8.983;

            Assert.AreEqual(wait, res, 0.0001);
        }
    }
}