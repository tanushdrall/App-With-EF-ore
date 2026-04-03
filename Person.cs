using System.Runtime.CompilerServices;

public class Person
{
    public int Id { get; set; }
    public string Name { get; set; }   
    public int Age { get; set; }    

    //Place order Property 
    public ICollection<Order> Orders { get; set; }

    private Person() { }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;

    }
}
