using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        if (repository.Get(id) is { Name: "Alice" })
        {
            Console.WriteLine("Found");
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
