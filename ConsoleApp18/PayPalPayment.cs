using System;

public class ZellalPayment : IPayment
{
    public void ProcessPayment()
    {
        Console.WriteLine("Processing zell payment");
    }
}
