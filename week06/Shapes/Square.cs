using System;

namespace Shapes
{
    // Inherits from Shape
    public class Square : Shape
    {
        // Private member variable
        private double _side;

        // Constructor calling the base constructor
        public Square(string color, double side) : base(color)
        {
            _side = side;
        }

        // Overriding the GetArea method
        public override double GetArea()
        {
            return _side * _side;
        }
    }
}
