using System;

class SwapNumbers
{
    static void Main()
    {
        int a = 10;
        int b = 20;

        a = a + b;
        b = a - b;
        a = a - b;

        Console.WriteLine("After Swapping:");
        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);
    }
}
