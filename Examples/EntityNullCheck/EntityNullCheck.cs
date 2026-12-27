using System;
using System.Threading.Tasks;

namespace Examples.EntityNullCheck;

public class EntityNullCheck
{
    public interface IUserRepository
    {
        User? Get(int id);
        User? FindById(int id);
        Task<User?> GetAsync(int id);
        bool Exists(int id);
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    private readonly IUserRepository _userRepository;

    public EntityNullCheck(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public void DirectComparison(int id)
    {
        if (_userRepository.Get(id) == null)
        {
            Console.WriteLine("User not found");
        }

        if (_userRepository.FindById(id) != null)
        {
            Console.WriteLine("User exists");
        }
    }

    public void PatternMatching(int id)
    {
        if (_userRepository.Get(id) is null)
        {
            Console.WriteLine("User not found");
        }

        if (_userRepository.Get(id) is not null)
        {
            Console.WriteLine("User exists");
        }

        if (_userRepository.Get(id) is { })
        {
            Console.WriteLine("User exists");
        }
    }

    public void StaticEqualsMethods(int id)
    {
        if (ReferenceEquals(_userRepository.Get(id), null))
        {
            Console.WriteLine("User not found");
        }

        if (Equals(_userRepository.Get(id), null))
        {
            Console.WriteLine("User not found");
        }
    }

    public bool VariableUsedOnlyForNullCheck(int id)
    {
        var user = _userRepository.Get(id);
        return user != null;
    }

    public async Task<bool> AsyncNullCheck(int id)
    {
        var user = await _userRepository.GetAsync(id);
        return user == null;
    }
}
