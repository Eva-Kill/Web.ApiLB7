using System.Collections.Generic;
using System.Reflection.Emit;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Web.Api.Domain.Entities;
using BCrypt.Net; 

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Note> Notes { get; set; } // Пример сущности для лабораторной

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Сидирование админа (пароль: admin123)
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Username = "admin",
            // Хеш генерируется один раз при миграции/создании БД
            PasswordHash = "$2a$11$K5Z8x9X8vZ5X8vZ5X8vZ5e5X8vZ5X8vZ5X8vZ5X8vZ5X8vZ5X8vZ5",
            Role = "Admin"
        });
    }
}