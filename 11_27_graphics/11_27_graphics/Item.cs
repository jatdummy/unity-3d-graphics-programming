using System;

public class Item
{
    public string Name { get; private set; }
    public int Id { get; private set; }

    public Item(string name, int id)
    {
        Name = name;
        Id = id;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"이름: {Name} / ID : {Id}");
    }
}