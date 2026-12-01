using System;
using System.Collections.Generic;

namespace Shapes
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello World! This is the Shapes Project.");
    
            // --- Step 1: Testing individual classes ---
            Console.WriteLine("--- Testing Individual Shapes ---");
            
            Square testSquare = new Square("Red", 4);
            Console.WriteLine($"Square Color: {testSquare.GetColor()}, Area: {testSquare.GetArea()}");

            Rectangle testRect = new Rectangle("Blue", 5, 3);
            Console.WriteLine($"Rectangle Color: {testRect.GetColor()}, Area: {testRect.GetArea()}");

            Circle testCircle = new Circle("Green", 2);
            Console.WriteLine($"Circle Color: {testCircle.GetColor()}, Area: {testCircle.GetArea():F2}");
            
            Console.WriteLine();

            // --- Step 2: Building and iterating through a List ---
            Console.WriteLine("--- Testing Polymorphism with List<Shape> ---");
            
            // Create a list to hold Shape objects
            List<Shape> shapesList = new List<Shape>();

            // Add instances to the list
            shapesList.Add(new Square("Purple", 5));
            shapesList.Add(new Rectangle("Yellow", 6, 4));
            shapesList.Add(new Circle("Orange", 3));

            // Iterate through the list and display the color and area for each shape
            foreach (Shape shape in shapesList)
            {
                string color = shape.GetColor();
                double area = shape.GetArea();
                
                // Fetch the actual class type name dynamically for clean formatting
                string typeName = shape.GetType().Name; 

                Console.WriteLine($"The {color} {typeName} has an area of {area:F2}.");
            }
        }
    }
}
