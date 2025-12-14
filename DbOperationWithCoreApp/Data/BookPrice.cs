namespace DbOperationWithCoreApp.Data
{
    public class BookPrice
    {
        public int Id { get; set; }
        public int Amount { get; set; }

        public int CurrencyId { get; set;}
        public int BookId { get; set; }

        public Book book { get; set; }
        public Currency currency { get; set; }
    }
}
