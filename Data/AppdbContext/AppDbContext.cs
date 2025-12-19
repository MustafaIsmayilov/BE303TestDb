using BE303TestDbTask.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BE303TestDbTask.Data.AppdbContext;

public class AppDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=DESKTOP-5U193IM; Initial Catalog=BE303TestDb; Integrated Security = True;TrustServerCertificate=True;");
    }

    public DbSet<Student> Students { get; set; } = null!;
}
