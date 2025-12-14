using System;
using GameStoreFull.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStoreFull.Data;

public class Database : DbContext
{
    public Database(DbContextOptions<Database> options)
                                        : base(options){}
    public DbSet<Game> Games => Set<Game>();

    public DbSet<Genre> Genres => Set<Genre>();

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Fighting" },
            new Genre { Id = 2, Name = "Roleplaying" },
            new Genre { Id = 3, Name = "Sports" },
            new Genre { Id = 4, Name = "Racing" },
            new Genre { Id = 5, Name = "Kinds and Family" },
            new Genre { Id = 6, Name = "FPS Shooter"}
        );
    }

}
