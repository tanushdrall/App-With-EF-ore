using Microsoft.Identity.Client;

public class Book
{
    private string v3;

    public int Id {  get; set; }
    public string Title { get; private set; }
    public string Author { get; private set; }
    public int Year {  get; private set; }

 

    //Navigation Property 

    public ICollection<Order> Orders { get; set; }
    public string V1 { get; }
    public string V2 { get; }

    private Book() { }
    //public Book(string title, string author, int year);
public Book(string title, string author, int year)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException("Author cannot be empty", nameof(author));

        if (year < 2000 || year > DateTime.Now.Year)
            throw new ArgumentOutOfRangeException(nameof(year), "Year must be between 2000 and the current year");


        Title = title;
        Author = author;
        Year = year;
    }

    public Book(string v1, string v2, string v3)
    {
        V1 = v1;
        V2 = v2;
        this.v3 = v3;
    }
}
