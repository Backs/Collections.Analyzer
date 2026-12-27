using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        if (StaticRepository.Get(id) == null)
        {
            Console.WriteLine("Not found");
        }
    }

    public static class StaticRepository
    {
        public static string Get(int id) => id.ToString();
    }
}
