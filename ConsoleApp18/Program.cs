
using System;

class Program
{
    static void Main()
    {
        IPayment payment1 = new CreditCardPayment();
        IPayment payment2 = new ZellalPayment();

        payment1.ProcessPayment();
        payment2.ProcessPayment();
    }
}
