using System;
using NUnit.Framework;

[TestFixture]
public class TestClass
{
    [Test]
    public void TestMethod()
    {
        var repository = new MyRepository();
        if (repository.Get(1) == null)
        {
            Console.WriteLine("Not found");
        }
    }

    public class MyRepository
    {
        public string Get(int id) => id.ToString();
    }
}
