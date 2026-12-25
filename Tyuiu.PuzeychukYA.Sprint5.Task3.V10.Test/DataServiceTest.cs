using Tyuiu.PuzeychukYA.Sprint5.Task3.V10.Lib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;

namespace Tyuiu.PuzeychukYA.Sprint5.Task3.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckExistFile()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(4);

            Assert.IsTrue(File.Exists(path));
        }

        [TestMethod]
        public void CheckCorrectResult()
        {
            DataService ds = new DataService();

            string path = ds.SaveToFileTextData(4);

            double res;

            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                res = reader.ReadDouble();
            }

            double wait = -6.0;

            Assert.AreEqual(wait, res, 0.001);
        }
    }
}