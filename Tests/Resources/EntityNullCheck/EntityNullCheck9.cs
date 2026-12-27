using System;
using System.Threading.Tasks;

public class TestClass
{
    public async Task TestMethod(int id)
    {
        var repository = new MyRepository();
        if (await {|CI0012:repository.GetAsync(id)|} == null)
        {
            Console.WriteLine("Not found");
        }

        if (await {|CI0012:repository.FindAsync(id)|} is not null)
        {
            Console.WriteLine("Found");
        }
    }

    public class MyRepository
    {
        public Task<string> GetAsync(int id) => Task.FromResult(id.ToString());
        public Task<string> FindAsync(int id) => Task.FromResult(id.ToString());
    }
}
