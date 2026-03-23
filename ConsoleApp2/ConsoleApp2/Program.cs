using System;
using System.Collections.Generic;

namespace GeometryApp
{
    public interface IAreaCalculable
    {
        double CalculateArea();
    }

    public interface IDrawable
    {
        void Draw();
    }

    public abstract class Shape : IAreaCalculable
    {
        public string Name { get; set; } 

        public Shape(string name)
        {
            Name = name;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Фигура: {Name}, Площадь: {CalculateArea():F2}");
        }

        public abstract double CalculateArea();
    }

    public class Circle : Shape, IDrawable
    {
        public double Radius { get; set; } 
        public ConsoleColor Color { get; set; } = ConsoleColor.White;


        public Circle(double radius, string name, ConsoleColor color = ConsoleColor.White) : base(name)
        {
            Radius = radius;
            Color = color;
        }

        // Переопределение площади: π * R²
        public override double CalculateArea() => Math.PI * Math.Pow(Radius, 2);

        // Отрисовка круга символами *
        public void Draw()
        {
            Console.ForegroundColor = Color; 
            double rIn = Radius - 0.4;
            double rOut = Radius + 0.4;

            for (double y = Radius; y >= -Radius; --y)
            {
                for (double x = -Radius; x <= Radius; x += 0.5)
                {
                    double value = x * x + y * y;
                    if (value >= rIn * rIn && value <= rOut * rOut)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }
    }


    public class Rectangle : Shape, IDrawable
    {
        public double Width { get; set; } // 
        public double Height { get; set; }
        public ConsoleColor Color { get; set; }

  
        public Rectangle(double width, double height, string name, ConsoleColor color = ConsoleColor.Gray) : base(name)
        {
            Width = width;
            Height = height;
            Color = color;
        }

        public override double CalculateArea() => Width * Height; 

        public void Scale() { Width += 10; Height += 10; }
        public void Scale(double factor) { Width *= factor; Height *= factor; }
        public void Scale(double widthFactor, double heightFactor) { Width *= widthFactor; Height *= heightFactor; }

        // Отрисовка прямоугольника символами #
        public void Draw()
        {
            Console.ForegroundColor = Color; 
            for (int i = 0; i < (int)Height; i++)
            {
                for (int j = 0; j < (int)Width; j++)
                {
                    Console.Write("#");
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }
    }


    public class TextShape : Shape, IDrawable
    {
        public string Text { get; set; } 
        private ConsoleColor _fg = ConsoleColor.White;
        private ConsoleColor _bg = ConsoleColor.Black;

        public TextShape(string text, string name) : base(name) { Text = text; }


        public override double CalculateArea() => Text.Length;
        public void SetStyle(ConsoleColor fg) { _fg = fg; }
        public void SetStyle(ConsoleColor fg, ConsoleColor bg) { _fg = fg; _bg = bg; }

        public void Draw()
        {
            Console.ForegroundColor = _fg;
            Console.BackgroundColor = _bg;
            Console.WriteLine($"[ {Text} ]");
            Console.ResetColor();
        }
    }

    class Program
    {
        static void Main()
        {
            List<Shape> shapes = new List<Shape>
            {
                new Circle(5, "Круг_1", ConsoleColor.Yellow),
                new Rectangle(10, 4, "Прямоугольник_1", ConsoleColor.Cyan),
                new TextShape("Hello C#!", "Текстовая_фигура_1")
            };

    
            if (shapes[2] is TextShape ts) ts.SetStyle(ConsoleColor.Black, ConsoleColor.White);

   
            foreach (var shape in shapes)
            {
                Console.WriteLine(new string('-', 30));
                shape.DisplayInfo(); 

                if (shape is IDrawable drawable)
                {
                    drawable.Draw();
                }
            }

            Console.WriteLine("\n--- Демонстрация масштабирования Rectangle ---");
            Rectangle rect = (Rectangle)shapes[1];
            rect.Scale(1.5);
            Console.WriteLine($"Новая площадь после Scale(1.5): {rect.CalculateArea()}");

            Console.ReadKey();
        }
    }
}