using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

public class Day_6_Nguyễn_Bá_QuốcContext(DbContextOptions<Day_6_Nguyễn_Bá_QuốcContext> options) : IdentityDbContext(options)
{
    public DbSet<Day_6_Nguyễn_Bá_Quốc.Models.Product> Product { get; set; } = default!;
    public DbSet<Day_6_Nguyễn_Bá_Quốc.Models.Genre> Genre { get; set; } = default!;
    public DbSet<Day_6_Nguyễn_Bá_Quốc.Models.Movie> Movie { get; set; } = default!;
}