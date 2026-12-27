using System;

public class TestClass
{
    public bool TestMethod(int id)
    {
        var repository = new MyRepository();
        var entity = {|CI0012:repository.Get(id)|};
        return entity != null;
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
    }
}
