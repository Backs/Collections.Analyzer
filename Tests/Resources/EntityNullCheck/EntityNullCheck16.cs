using System;

public class TestClass
{
    public string TestMethod(int id)
    {
        var repository = new MyRepository();
        var entity = repository.Get(id);
        if (entity == null)
        {
            return "default";
        }

        return entity;
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
    }
}
