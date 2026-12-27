using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        if ({|CI0012:repository.Get(id)|} is null)
        {
            Console.WriteLine("Not found");
        }
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
    }
}
