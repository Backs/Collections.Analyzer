using System.Linq;

struct TestStruct
{
    private readonly int[] _list2 = new[] { 1, 2, 3, 4 };

    public TestStruct() { }

    public bool Check(int value)
    {
        return _list2.Contains(value);
    }
}
