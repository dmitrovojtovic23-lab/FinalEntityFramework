using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SQLitePCL;
using Microsoft.EntityFrameworkCore.Sqlite;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.SqlServer;
using System.Collections.Generic;
using ConsoleApp33.Entities;
namespace BookStoreApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
                if (!db.Books.Any())
                {
                    var author = new Author { FullName = "Mark Twain" };
                    var publisher = new Publisher { Name = "Kyiv Publishing House" };
                    var genre = new Genre { Name = "Adventure" };

                    var book = new Book
                    {
                        Title = "the Adventures of Tom Sawyer",
                        Pages = 320,
                        Year = 2020,
                        Price = 250,
                        Author = author,
                        Publisher = publisher,
                        Genre = genre
                    };
                    db.Books.Add(book);
                    db.SaveChanges();
                    Console.WriteLine("book with author, publisher and genre has been added!");
                }
                Console.WriteLine("\nbook catalog:");
                var books = db.Books
                    .Include(b => b.Author)
                    .Include(b => b.Publisher)
                    .Include(b => b.Genre)
                    .ToList();
                foreach (var b in books)
                {
                    Console.WriteLine($"{b.Id}. {b.Title} - {b.Author.FullName}, {b.Publisher.Name}, {b.Genre.Name}, {b.Year} y. [{b.Price} UAH]");
                }
                Console.WriteLine("\nsearch for books in 'Adventure' genre:");
                var adventureBooks = db.Books.Include(b => b.Genre).Where(b => b.Genre.Name == "Adventure").ToList();
                foreach (var ab in adventureBooks)
                {
                    Console.WriteLine($"{ab.Title} ({ab.Year})");
                }
                var firstBook = db.Books.FirstOrDefault();
                if (firstBook != null)
                {
                    firstBook.Price = 199;
                    db.SaveChanges();
                    Console.WriteLine($"\nupdated price for book '{firstBook.Title}' → {firstBook.Price} UAH");
                }
                var oldBook = db.Books.FirstOrDefault(b => b.Year < 2000);
                if (oldBook != null)
                {
                    db.Books.Remove(oldBook);
                    db.SaveChanges();
                    Console.WriteLine($"\ndeleted book '{oldBook.Title}'");
                }
            }
        }
    }
}