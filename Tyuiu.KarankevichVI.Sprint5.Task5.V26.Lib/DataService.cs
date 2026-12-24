using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.KarankevichVI.Sprint5.Task5.V26.Lib
{
    public class DataService : ISprint5Task5V26
    {
        public double LoadFromDataFile(string path)
        {
            double sumPos = 0;
            double sumNeg = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] nums = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    foreach (string s in nums)
                    {
                        if (s.Contains(',') || s.Contains('.'))
                        {
                            double num = Convert.ToDouble(s.Replace('.', ','));
                            if (num > 0)
                            {
                                sumPos += num;
                            }
                            else if (num < 0)
                            {
                                sumNeg += num;
                            }
                        }
                    }
                }
            }

            return Math.Round(sumPos - sumNeg, 3);
        }
    }
}
