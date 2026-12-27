using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        if ({|CI0012:repository.Fetch(id)|} == null)
        {
            Console.WriteLine("Not found");
        }
    }

    public class MyRepository
    {
        public string Fetch(int id) => id.ToString();
    }
}
