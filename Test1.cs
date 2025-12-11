namespace Test1
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
        }

        // Простой метод для поиска слова
        public static string FindShortest(string[] words)
        {
            if (words == null || words.Length == 0)
                return null;

            string shortest = words[0];

            for (int i = 1; i < words.Length; i++)
            {
                if (words[i].Length < shortest.Length)
                {
                    shortest = words[i];
                }
            }

            return shortest;
        }

        // Всего 3 основных теста:

        [TestMethod]
        public void Test1_Basic()
        {
            string[] words = { "дом", "машина", "кот", "солнце" };
            string result = FindShortest(words);
            Assert.AreEqual("дом", result);
        }

        [TestMethod]
        public void Test2_FirstOfEqual()
        {
            string[] words = { "нос", "рот", "глаз", "ухо" };
            string result = FindShortest(words);
            Assert.AreEqual("нос", result); // Все слова одинаковой длины, берем первое
        }

        [TestMethod]
        public void Test3_EmptyArray()
        {
            string[] words = { };
            string result = FindShortest(words);
            Assert.IsNull(result);
        }
    }
}