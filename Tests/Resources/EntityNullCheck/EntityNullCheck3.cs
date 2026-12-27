using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        if (null == {|CI0012:repository.Get(id)|})
        {
            Console.WriteLine("Not found");
        }

        if (null != {|CI0012:repository.Find(id)|})
        {
            Console.WriteLine("Found");
        }
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
        public string Find(int id) => id.ToString();
    }
}
