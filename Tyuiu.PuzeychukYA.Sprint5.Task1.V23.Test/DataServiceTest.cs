
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.PuzeychukYA.Sprint5.Task1.V23.Lib;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task1.V23.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckExistFile()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(-5, 5);

            bool fileExist = File.Exists(path);
            bool wait = true;

            Assert.AreEqual(wait, fileExist);
        }

        [TestMethod]
        public void CheckCorrectValues()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(-5, 5);

            string[] res = File.ReadAllLines(path);

            string[] wait =
            {
                "15.19",
                "11.67",
                "9.00",
                "0.00",
                "4.08",
                "1.50",
                "-2.28",
                "-6.52",
                "-10.19",
                "-12.76",
                "-14.68"
            };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
