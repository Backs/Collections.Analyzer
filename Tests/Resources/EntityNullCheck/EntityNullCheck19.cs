using System;
using System.Collections.Generic;

public class TestClass
{
    public void TestMethod(IEnumerable<int> ids)
    {
        var repository = new MyRepository();
        if (repository.GetBatch(ids) == null)
        {
            Console.WriteLine("Not found");
        }
    }

    public class MyRepository
    {
        public IEnumerable<string> GetBatch(IEnumerable<int> ids) => new[] { "1" };
    }
}
