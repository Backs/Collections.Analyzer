using System.Linq;

class TestClass
{
    private readonly int[] _list2 = new[] { 1, 2, 3, 4 };

    public bool Check(int value)
    {
        return this._list2.Contains(value);
    }
}
