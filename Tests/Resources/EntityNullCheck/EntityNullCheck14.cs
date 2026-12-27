using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        var entity = repository.Get(id);
        if (entity == null)
        {
            Console.WriteLine("Not found");
            return;
        }

        Console.WriteLine(entity.Length);
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
    }
}
