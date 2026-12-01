using System;

namespace Shapes
{
    // Inherits from Shape
    public class Circle : Shape
    {
        // Private member variable
        private double _radius;

        // Constructor calling the base constructor
        public Circle(string color, double radius) : base(color)
        {
            _radius = radius;
        }

        // Overriding the GetArea method
        public override double GetArea()
        {
            return Math.PI * _radius * _radius;
        }
    }
}
