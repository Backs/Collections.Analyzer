using System;
using System.Threading.Tasks;

public class TestClass
{
    public async Task TestMethod(int id)
    {
        var repository = new MyRepository();
        var entity = await {|CI0012:repository.GetAsync(id)|};
        if (entity is null)
        {
            Console.WriteLine("Not found");
        }
    }

    public class MyRepository
    {
        public Task<string> GetAsync(int id) => Task.FromResult(id.ToString());
    }
}
