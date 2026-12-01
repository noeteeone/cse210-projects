using System;

namespace Shapes
{
    public class Shape
    {
        // Attribute
        private string _color;

        // Constructor
        public Shape(string color)
        {
            _color = color;
        }

        // Getter and Setter for color
        public string GetColor()
        {
            return _color;
        }

        public void SetColor(string color)
        {
            _color = color;
        }

        // Virtual method to be overridden by derived classes
        public virtual double GetArea()
        {
            return 0.0;
        }
    }
}
