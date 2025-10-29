using System;
using System.IO;
using System.Xml.Serialization;

[Serializable]
public class Circle
{
    public string FillColor { get; set; } = string.Empty;
    public string OutlineColor { get; set; } = string.Empty;
    public double Radius { get; set; }

    public Circle() { }

    public Circle(string fillColor, string outlineColor, double radius)
    {
        FillColor = fillColor;
        OutlineColor = outlineColor;
        Radius = radius;
    }

    public double GetArea()
    {
        return Math.PI * Radius * Radius;
    }

    public double GetCircumference()
    {
        return 2 * Math.PI * Radius;
    }

    public override string ToString()
    {
        return $"Коло (Радіус: {Radius}, Заливка: {FillColor}, Контур: {OutlineColor})";
    }

    public void SaveToBinary(BinaryWriter writer)
    {
        writer.Write(FillColor);
        writer.Write(OutlineColor);
        writer.Write(Radius);
    }

    public static Circle LoadFromBinary(BinaryReader reader)
    {
        string fill = reader.ReadString();
        string outline = reader.ReadString();
        double radius = reader.ReadDouble();
        return new Circle(fill, outline, radius);
    }
}