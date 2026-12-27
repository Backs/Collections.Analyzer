using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        if (repository.Get(id) is User u)
        {
            Console.WriteLine(u.Name);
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
