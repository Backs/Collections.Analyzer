using System;

public class MyClass
{
    public void Foo()
    {
        int[] numbers = new[] { 1, 2, 3 };
        if (MemoryExtensions.Contains(numbers, 1))
        {
        }
    }
}
