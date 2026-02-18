using System;

class Program
{
    static void Main()
    {
        Shape shape1 = new Circle();
        Shape shape2 = new Rectangle();
        Shape shape3 = new Triangle();

        shape1.Draw();
        shape2.Draw();
        shape3.Draw();
    }
}
