using System;

public class TestClass
{
    public void TestMethod(IUserRepository repository, int id)
    {
        if ({|CI0012:repository.FindById(id)|} == null)
        {
            Console.WriteLine("Not found");
        }
    }
}

public interface IUserRepository
{
    string FindById(int id);
}
