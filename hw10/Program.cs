using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public string Group { get; set; }
    public bool IsAbsent { get; set; } 
}

class Event
{
    public string Name { get; set; }
    public DateTime Date { get; set; }
    public List<Student> Participants { get; set; } = new List<Student>();
}

class Program
{
    static readonly string StudentsFile = "students.txt";
    static readonly string EventsFile = "events.txt";

    static void Main()
    {
        if (!File.Exists(StudentsFile))
        {
            File.WriteAllLines(StudentsFile, new[] {
                "Иван;Группа1",
                "Петр;Группа1",
                "Анна;Группа2",
                "Ольга;Группа2"
            });
        }

        var students = File.ReadAllLines(StudentsFile)
            .Select(l => l.Split(';'))
            .Select(p => new Student { Name = p[0], Group = p[1] })
            .ToList();
        students[0].IsAbsent = true;

        Console.WriteLine("Задача 1: Мероприятия");
        Console.Write("Название мероприятия: ");
        string name = Console.ReadLine() ?? "Театральная постановка";
        Console.Write("Дата (дд.мм.гггг): ");
        DateTime date = DateTime.TryParse(Console.ReadLine(), out var d) ? d : DateTime.Now;
        var groups = students.GroupBy(s => s.Group);
        if (groups.Count() < 2)
        {
            Console.WriteLine("Нужно минимум 2 группы!");
            return;
        }

        var selected = new List<Student>();
        foreach (var g in groups)
        {
            selected.AddRange(g.Where(s => !s.IsAbsent).Take(3));
        }
        
        using (var sw = new StreamWriter(EventsFile, true))
        {
            sw.WriteLine($"{date:dd.MM.yyyy};{name};{string.Join(",", selected.Select(s => $"{s.Name}({s.Group})"))}");
        }

        Console.WriteLine("Мероприятие сохранено. Участники:");
        selected.ForEach(s => Console.WriteLine($"{s.Name} ({s.Group})"));
    }
}