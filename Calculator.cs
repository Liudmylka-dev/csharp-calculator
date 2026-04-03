using System;

public class Calculator
{
    public double Calculate(double a, double b, string op)
    {
        if (op == "+") return a + b;
        if (op == "-") return a - b;
        if (op == "*") return a * b;
        if (op == "/")
        {
            if (b == 0)
                throw new DivideByZeroException("Man kann nicht durch 0 teilen!");

            return a / b;
        }

        throw new ArgumentException("Ungültige Operation!");
    }

    public bool IsValidOperation(string? op)
    {
        return op == "+" || op == "-" || op == "*" || op == "/";
    }

    public bool IsYes(string? value)
    {
        value = value?.Trim().ToLower();
        return value == "j" || value == "ja";
    }

    public bool IsNo(string? value)
    {
        value = value?.Trim().ToLower();
        return value == "n" || value == "nein";
    }

    public bool LooksLikeYes(string? value)
    {
        value = value?.Trim().ToLower();
        return !string.IsNullOrEmpty(value) && value.StartsWith("j");
    }

    public bool LooksLikeNo(string? value)
    {
        value = value?.Trim().ToLower();
        return !string.IsNullOrEmpty(value) && value.StartsWith("n");
    }
}