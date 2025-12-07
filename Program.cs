using Bogus;

class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("List of People : ");
        foreach (var person in Data.GetNames())
        {
            Console.WriteLine($"Firstname : {person.FirstName}  - Lastname : {person.LastName} ");
        }
    }
}

class Data
{
    public static List<Person> GetNames()
    {
        var nameGen = new Faker<Person>()
            .RuleFor(x => x.FirstName, f => f.Person.FirstName)
            .RuleFor(x => x.LastName, f => f.Person.LastName);

        return nameGen.Generate(30);
    }
}

class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
}
