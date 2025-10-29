using System;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;
using System.Collections.Generic;

public class Part1_Program
{
    public static void Main(string[] args)
    {
        Circle[] circles = new Circle[]
        {
            new Circle("Червоний", "Чорний", 10.5),
            new Circle("Синій", "Жовтий", 5.0),
            new Circle("Зелений", "Чорний", 8.2),
            new Circle("Білий", "Сірий", 1.5),
            new Circle("Фіолетовий", "Білий", 7.0),
            new Circle("Оранжевий", "Чорний", 3.3)
        };

        Console.WriteLine("--- JSON Серіалізація ---");
        string jsonPath = "circles.json";
        string jsonString = JsonSerializer.Serialize(circles, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, jsonString);
        Console.WriteLine($"Масив серіалізовано в {jsonPath}");

        Console.WriteLine("\n--- XML Серіалізація ---");
        string xmlPath = "circles.xml";
        XmlSerializer xmlSerializer = new XmlSerializer(typeof(Circle[]));
        using (FileStream fs = new FileStream(xmlPath, FileMode.Create))
        {
            xmlSerializer.Serialize(fs, circles);
        }
        Console.WriteLine($"Масив серіалізовано в {xmlPath}");


        Console.WriteLine("\n--- Бінарна (BinaryWriter) Серіалізація ---");
        string binPath = "circles.dat";
        
        try
        {
            using (FileStream fs = new FileStream(binPath, FileMode.Create))
            using (BinaryWriter writer = new BinaryWriter(fs))
            {
              
                writer.Write(circles.Length); 
                foreach (var circle in circles)
                {}
            }
            Console.WriteLine($"Масив серіалізовано в {binPath}");
        }
        catch (Exception ex)
        {
             Console.WriteLine($"Помилка бінарного запису: {ex.Message}");
        }


        Console.WriteLine("\n--- ДЕСЕРІАЛІЗАЦІЯ ---");

        string jsonFromFile = File.ReadAllText(jsonPath);
        Circle[] circlesFromJson = JsonSerializer.Deserialize<Circle[]>(jsonFromFile)!;
        Console.WriteLine($"Відновлено {circlesFromJson.Length} об'єктів з JSON:");
        foreach (var c in circlesFromJson) Console.WriteLine(c.ToString());

        Circle[] circlesFromXml;
        using (FileStream fs = new FileStream(xmlPath, FileMode.Open))
        {
            circlesFromXml = (Circle[])xmlSerializer.Deserialize(fs)!;
        }
        Console.WriteLine($"\nВідновлено {circlesFromXml.Length} об'єктів з XML.");

        Console.WriteLine("\n--- Бінарна (BinaryReader) Десеріалізація ---");
        List<Circle> circlesFromBinary = new List<Circle>();
        try
        {
            using (FileStream fs = new FileStream(binPath, FileMode.Open))
            using (BinaryReader reader = new BinaryReader(fs))
            {
                
                int count = reader.ReadInt32();
                
                for (int i = 0; i < count; i++)
                {
                    circlesFromBinary.Add(Circle.LoadFromBinary(reader));
                }
            }
            Console.WriteLine($"Відновлено {circlesFromBinary.Count} об'єктів з Binary:");
            foreach (var c in circlesFromBinary) Console.WriteLine(c.ToString());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка бінарного читання: {ex.Message}");
        }


        Console.WriteLine("\n--- Тест з List<Circle> ---");
        List<Circle> circleList = new List<Circle>
        {
            new Circle("Чорний", "Білий", 1.0),
            new Circle("Жовтий", "Синій", 2.0)
        };

        string jsonListString = JsonSerializer.Serialize(circleList);
        File.WriteAllText("circles_list.json", jsonListString);

        string jsonListFromFile = File.ReadAllText("circles_list.json");
        List<Circle> listFromJson = JsonSerializer.Deserialize<List<Circle>>(jsonListFromFile)!;

        Console.WriteLine($"Відновлено список з {listFromJson.Count} елементів.");
    }
}