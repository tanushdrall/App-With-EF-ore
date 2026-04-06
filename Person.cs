using System;
using System.Linq.Expressions;

public class Person
{
    public int Id { get; set; }
    public string Name { get; set; }

    private int _age;
    public int Age  // ==== Validation Part ====
    {
        get => _age;
        set
        {
            if (value < 0 || value > 89)
                throw new InvalidAgeException("Invalid age entered", value);
            _age = value;
        }
    }

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    private Person() { } // EF Core needs this

    public Person(string name, int age)
    {
        if (age < 0)
            throw new InvalidAgeException("Age cannot be negative", age);
        Name = name;
        Age = age; // Validation runs here
    }
    
    
    // ===== Custom Exception =====
    public class InvalidAgeException : Exception
    {
        public int InvalidValue { get; }
        public InvalidAgeException(string message, int invalidValue) : base(message)
        {
            InvalidValue = invalidValue;
        }
    }
}
