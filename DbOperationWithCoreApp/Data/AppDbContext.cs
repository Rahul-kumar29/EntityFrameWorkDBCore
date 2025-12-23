using Microsoft.EntityFrameworkCore;
namespace DbOperationWithCoreApp.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Currency>().HasData(
                new Currency() { Id = 1, Title = "INR", Description = "Indian INR" },
                new Currency() { Id = 2, Title = "Dollar", Description = "Dollar" },
                new Currency() { Id = 3, Title = "EURO", Description = "Euro" },
                new Currency() { Id = 4, Title = "DINAR", Description = "Dinar" }
            );
            modelBuilder.Entity<Language>().HasData(
                new Language() { Id = 1, Title = "English", Description = "English" },
                new Language() { Id = 2, Title = "Hindi", Description = "Hindi" },
                new Language() { Id = 3, Title = "Tamil", Description = "Tamil" },
                new Language() { Id = 4, Title = "Gujarati", Description = "Gujarati" }
            );
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<Author> authors { get; set; }
        public DbSet<BookPrice> bookPrices { get; set; }
        public DbSet<Currency> currencies { get; set; }
    }
    //public class AppDbContext : DbContext
    //{
    //    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    //    {
            
    //    }

    //    protected override void OnModelCreating(ModelBuilder modelBuilder)
    //    {
    //        modelBuilder.Entity<Currency>().HasData(
    //            new Currency() {Id = 1, Title = "INR", Description = "Indian INR"},
    //            new Currency() {Id = 2, Title = "Dollar", Description = "Dollar"},
    //            new Currency() {Id = 3, Title = "EURO", Description = "Euro" },
    //            new Currency() {Id = 4, Title = "DINAR", Description = "Dinar" }
    //        );
    //        modelBuilder.Entity<Language>().HasData(
    //            new Language() { Id = 1, Title = "English", Description = "English" },
    //            new Language() { Id = 2, Title = "Hindi", Description = "Hindi" },
    //            new Language() { Id = 3, Title = "Tamil", Description = "Tamil" },
    //            new Language() { Id = 4, Title = "Gujarati", Description = "Gujarati" }
    //        );
    //    }

    //    public DbSet<Book> Books { get; set; }
    //    public DbSet<Language> Languages { get; set; }
    //    public DbSet<BookPrice> bookPrices { get; set; }
    //    public DbSet<Currency> currencies { get; set; }
    //}
}
