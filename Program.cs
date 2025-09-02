// See https://aka.ms/new-console-template for more information

// Write a abstract base class: ‘Shape’ and add properties like id, name and color and method ‘calculate area’ .

// Inherit circle shape from base class and add properties like radius. override calculate area logic for circle.

// Inherit square class from shape and change the calculate area logic. Add property like side of square.

// Take the input from user to select circle or square and display the calculated area . no hard coded values!

using System;

// Base class
public abstract class Shape
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Color { get; set; }

    // Virtual method instead of abstract
    public virtual double CalculateArea()
    {
        return 0; 
    }
}

// Circle inherits from Shape
public class Circle : Shape
{
    public double Radius { get; set; }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

// Square inherits from Shape
public class Square : Shape
{
    public double Side { get; set; }

    public override double CalculateArea()
    {
        return Side * Side;
    }
}

// Program
class Program
{
    static void Main()
    {
        Console.WriteLine("Choose a shape:");
        Console.WriteLine("1. Circle");
        Console.WriteLine("2. Square");
        Console.Write("\nEnter choice (1 or 2): ");
        int choice = int.Parse(Console.ReadLine());

        Shape shape; // Will hold either Circle or Square

        if (choice == 1)
        {
            Circle circle = new Circle();
            circle.Id = 1;
            circle.Name = "Circle";

            Console.Write("Enter color: ");
            circle.Color = Console.ReadLine();

            Console.Write("Enter radius: ");
            circle.Radius = double.Parse(Console.ReadLine());

            shape = circle;
        }
        else if (choice == 2)
        {
            Square square = new Square();
            square.Id = 2;
            square.Name = "Square";

            Console.Write("Enter color: ");
            square.Color = Console.ReadLine();

            Console.Write("Enter side length: ");
            square.Side = double.Parse(Console.ReadLine());

            shape = square;
        }
        else
        {
            Console.WriteLine("Invalid choice!");
            return;
        }

        Console.WriteLine($"\nShape: {shape.Name}");
        Console.WriteLine($"Color: {shape.Color}");
        Console.WriteLine($"Area: {shape.CalculateArea()}");
    }
}
