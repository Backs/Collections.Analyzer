using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        var entity = {|CI0012:repository.Get(id)|};
        if (entity is not null)
        {
            Console.WriteLine("Found");
        }
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
    }
}
