public class Order
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public int BookId { get; set; }
    
    public int Quantity { get; set; }
    public Person Person { get; set; }
    public Book Book { get; set; }
    public DateTime OrderDate { get; set; }
    private Order() { } // EF Core needs this 

    public Order(int personId, int bookId, int quantity)
    {
        PersonId = personId;
        BookId = bookId;
        Quantity = quantity;
        OrderDate = DateTime.Now;
    }
}
    
