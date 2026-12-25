using Tyuiu.PuzeychukYA.Sprint5.Task2.V26.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task2.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckExistFile()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { 2, -3, -3 },
                { -8, 8, 0 },
                { -6, 1, 0 }
            };

            string path = ds.SaveToFileTextData(matrix);

            Assert.IsTrue(File.Exists(path), "Файл не был создан.");
        }

        [TestMethod]
        public void CheckCorrectValues()
        {
            DataService ds = new DataService();

            int[,] matrix =
            {
                { 2, -3, -3 },
                { -8, 8, 0 },
                { -6, 1, 0 }
            };

            string path = ds.SaveToFileTextData(matrix);

            Assert.IsTrue(File.Exists(path), "Файл не был создан.");

            string[] res = File.ReadAllLines(path);

            string[] wait =
            {
                "1;0;0",
                "0;1;0",
                "0;1;0"
            };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}