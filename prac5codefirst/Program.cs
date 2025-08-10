using prac5codefirst.Models;

class Program
{
    static void Main()
    {
        using var db = new context();

        var animal = new Animal { name = "Dog", age = 3, active = true };
        var bird = new Bird { name = "Parrot", age = 2, active = true };

        db.animals.Add(animal);
        db.birds.Add(bird);
        db.SaveChanges();

        Console.WriteLine("Data inserted successfully!");

        
        var allAnimals = db.animals.ToList();
        Console.WriteLine("Animals in DB:");
        foreach (var a in allAnimals)
        {
            Console.WriteLine($"{a.name}, Age: {a.age}, Active: {a.active}");
        }
    }
}
