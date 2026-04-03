public class Book
{
    public int Id {  get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year {  get; set; }

    //Navigation Property 

    public ICollection<Order> Orders { get; set; }
    private Book() { }
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

}