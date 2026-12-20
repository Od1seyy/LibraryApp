using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.EF_CORE
{
    public class LibraryDB : DbContext
    {

        public DbSet<Author> Authors { get; set; }

        public DbSet<Book> Books { get; set; }

        public DbSet<Genre> Genres { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {

            //const string connectionString = $"Server=localhost;Port=3306;Database=library_app;User=root;Password=root;";
            const string connectionString = $"Server=library-app.cpaceaem8ec9.eu-north-1.rds.amazonaws.com;Port=3306;Database=library-app;User=admin;Password=$PASSWORD$;";
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Genre>().ToTable("genres");

            modelBuilder.Entity<Author>().ToTable("authors");

            modelBuilder.Entity<Book>().ToTable("books");

            modelBuilder.Entity<Author>().HasMany(a => a.Books).WithOne(b => b.Author).HasForeignKey(b => b.AuthorId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Genre>().HasMany(g => g.Books).WithOne(b => b.Genre).HasForeignKey(b => b.GenreId).OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<Author>().Property(a => a.FirstName).IsRequired().HasMaxLength(50);

            modelBuilder.Entity<Author>().Property(a => a.LastName).IsRequired().HasMaxLength(50);

            modelBuilder.Entity<Genre>().Property(g => g.Name).IsRequired().HasMaxLength(100);

            modelBuilder.Entity<Book>().Property(b => b.Title).IsRequired().HasMaxLength(100);


            modelBuilder.Entity<Author>().HasData(

                new Author { Id = 1, FirstName = "Леся", LastName = "Українка", BirthYear = 1870 },

                new Author { Id = 2, FirstName = "Іван", LastName = "Франко", BirthYear = 1875 }

            );

            modelBuilder.Entity<Genre>().HasData(

                new Genre { Id = 1, Name = "Поезія" },

                new Genre { Id = 2, Name = "Романи" },

                new Genre { Id = 3, Name = "Драма" }

            );


        }

    }
}
