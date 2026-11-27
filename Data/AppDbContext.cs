using Day4WebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace Day4WebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}

// What does this do?
// - DbContext connects your application to the database through EF Core.
// - DbSet<TaskItem> represents the collection of tasks stored in the database.
// - EF Core will create a table for the task model when you apply the migration.