using System;

namespace QuadraticEquationSolver.Models
{
    public class QuadraticEquation
    {
        public double A { get; }
        public double B { get; }
        public double C { get; }

        public QuadraticEquation(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }

        public string Solve()
        {
            double discriminant = B * B - 4 * A * C;

            if (discriminant > 0)
            {
                double x1 = (-B + Math.Sqrt(discriminant)) / (2 * A);
                double x2 = (-B - Math.Sqrt(discriminant)) / (2 * A);
                return $"Два корня:\nx₁ = {x1:F2}\nx₂ = {x2:F2}";
            }
            else if (Math.Abs(discriminant) < 0.000001)
            {
                double x = -B / (2 * A);
                return $"Один корень:\nx = {x:F2}";
            }
            else
            {
                return "Нет действительных корней.";
            }
        }
    }
}