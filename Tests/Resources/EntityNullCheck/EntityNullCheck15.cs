using System;

public class TestClass
{
    public void TestMethod(int id)
    {
        var repository = new MyRepository();
        var entity = repository.Get(id);
        if (entity != null)
        {
            Process(entity);
        }
    }

    private void Process(string value)
    {
        Console.WriteLine(value);
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
    }
}
