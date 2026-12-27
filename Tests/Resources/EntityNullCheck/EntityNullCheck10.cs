using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        var entity = {|CI0012:repository.Get(id)|};
        if (entity == null)
        {
            Console.WriteLine("Not found");
        }
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
    }
}
