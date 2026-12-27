using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        if (object.ReferenceEquals({|CI0012:repository.Get(id)|}, null))
        {
            Console.WriteLine("Not found");
        }

        if (Equals(null, {|CI0012:repository.Find(id)|}))
        {
            Console.WriteLine("Not found");
        }
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
        public string Find(int id) => id.ToString();
    }
}
