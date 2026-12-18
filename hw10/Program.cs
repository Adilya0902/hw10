using System.Collections.Generic;

public class Building
{
    public int Id { get; private set; }
    public string Name { get; set; }
    internal Building(int id, string name) { Id = id; Name = name; }
}

public class Creator
{
    private static readonly Dictionary<int, Building> _buildings = new Dictionary<int, Building>();
    private static int _nextId = 1;

    private Creator() { } 

    public static Building CreateBuild(string name)
    {
        var b = new Building(_nextId++, name);
        _buildings[b.Id] = b;
        return b;
    }
    public static Building CreateBuild(int id, string name)
    {
        var b = new Building(id, name);
        _buildings[b.Id] = b;
        return b;
    }

    public static bool RemoveBuilding(int id) => _buildings.Remove(id);
}

class Program
{
    static void Main()
    {
        var b1 = Creator.CreateBuild("Дом 1");
        var b2 = Creator.CreateBuild(999, "Дом 2");
        System.Console.WriteLine($"Созданы: {b1.Name}, {b2.Name}");
        System.Console.WriteLine("Удаление: " + Creator.RemoveBuilding(b1.Id));
    }
}