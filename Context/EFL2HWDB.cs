using EF_Lesson_1___Homework.Entities;
using Microsoft.EntityFrameworkCore;

namespace EF_Lesson_1___Homework.Context;

internal class EFL2HWDB : DbContext
{
    public DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Data Source=LAPTOP-ARLQAJSU;" +
            "Initial Catalog=EFL2HWDB;" +
            "Integrated Security=True;" +
            "Connect Timeout=30;" +
            "Encrypt=True;" +
            "Trust Server Certificate=True;"
            );
    }
}
