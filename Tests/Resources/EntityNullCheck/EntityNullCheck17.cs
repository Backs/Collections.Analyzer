using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var helper = new MyHelper();
        if (helper.Get(id) == null)
        {
            Console.WriteLine("Not found");
        }
    }

    public class MyHelper
    {
        public string Get(int id) => id.ToString();
    }
}
