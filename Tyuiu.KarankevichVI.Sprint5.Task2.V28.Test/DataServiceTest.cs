using System.IO;
using Tyuiu.KarankevichVI.Sprint5.Task2.V28.Lib;

namespace Tyuiu.KarankevichVI.Sprint5.Task2.V28.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            int[,] mtrx = new int[3, 3] { { -5, -2, -5 },
                                          { 3, 1, -3 },
                                          { 9, -2, -9 } };

            DataService ds = new DataService();
            string path = ds.SaveToFileTextData(mtrx);

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}