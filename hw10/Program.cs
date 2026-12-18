using System;
using System.Collections.Generic;

class Person
{
    public string Name { get; set; }
    public string Hobby { get; set; }
    public string Reaction { get; set; }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 2: Хобби и события");

        var people = new List<Person>
        {
            new Person { Name = "Иван", Hobby = "сериал", Reaction = "Ура, новый эпизод!" },
            new Person { Name = "Мария", Hobby = "концерт", Reaction = "Обязательно пойду!" },
            new Person { Name = "Алексей", Hobby = "футбол", Reaction = "Включаю матч!" }
        };

        Console.WriteLine("Доступные события: сериал, концерт, футбол, выставка");
        Console.Write("Введите событие: ");
        string ev = Console.ReadLine()?.ToLower() ?? "";

        bool found = false;
        foreach (var p in people)
        {
            if (p.Hobby.ToLower() == ev)
            {
                Console.WriteLine($"{p.Name}: {p.Reaction}");
                found = true;
            }
        }
        if (!found) Console.WriteLine("Ни у кого нет такого увлечения.");
    }
}