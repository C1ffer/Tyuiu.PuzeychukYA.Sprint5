
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.PuzeychukYA.Sprint5.Task0.V11.Lib;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task0.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckExistFile()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            bool fileExist = File.Exists(path);
            bool wait = true;

            Assert.AreEqual(wait, fileExist);
        }

        [TestMethod]
        public void CheckCorrectResult()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(3);

            string res = File.ReadAllText(path);
            string wait = "-2.556";

            Assert.AreEqual(wait, res);
        }
    }
}
