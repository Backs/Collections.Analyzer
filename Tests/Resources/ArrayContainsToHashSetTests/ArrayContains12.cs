using System.Linq;

record TestRecord
{
    public int[] List3 { get; } = new[] { 1, 2, 3, 4 };

    public bool Check(int value)
    {
        return List3.Contains(value);
    }
}
