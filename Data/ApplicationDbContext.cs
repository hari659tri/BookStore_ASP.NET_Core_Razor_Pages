using BookStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Book> Books { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Fiction"
                },
                new Category
                {
                    Id = 2,
                    Name = "Science"
                },
                new Category
                {
                    Id = 3,
                    Name = "History"
                },
                new Category
                {
                    Id = 4,
                    Name = "Technology"
                }
            );

            modelBuilder.Entity<Book>().HasData(

                new Book
                {
                    Id = 1,
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    Price = 299,
                    StockQuantity = 20,
                    Description = "A classic American novel.",
                    ImageUrl = "/images/default-book.jpg",
                    CategoryId = 1
                },

                new Book
                {
                    Id = 2,
                    Title = "A Brief History of Time",
                    Author = "Stephen Hawking",
                    Price = 499,
                    StockQuantity = 15,
                    Description = "Science made simple.",
                    ImageUrl = "/images/default-book.jpg",
                    CategoryId = 2
                },

                new Book
                {
                    Id = 3,
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Price = 599,
                    StockQuantity = 10,
                    Description = "Write better code.",
                    ImageUrl = "/images/default-book.jpg",
                    CategoryId = 4
                }

            );
        }
    }
}