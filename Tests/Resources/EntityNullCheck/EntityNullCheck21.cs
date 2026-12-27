using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        if (repository.Get(id)?.Name == null)
        {
            Console.WriteLine("Not found");
        }
    }

    public class User
    {
        public string? Name { get; set; }
    }

    public class MyRepository
    {
        public User? Get(int id) => new User();
    }
}
