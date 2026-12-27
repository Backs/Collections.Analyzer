using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var service = new UserService();
        if ({|CI0012:service.Get(id)|} == null)
        {
            Console.WriteLine("Not found");
        }
    }

    public class UserService
    {
        public string Get(int id) => id.ToString();
    }
}
