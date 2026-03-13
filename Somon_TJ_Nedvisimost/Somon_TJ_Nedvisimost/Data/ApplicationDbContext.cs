using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Somon_TJ_Nedvisimost.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
    : IdentityDbContext<User, IdentityRole<int>, int>(options)
{
    public DbSet<MainCategory> MainCategories { get; set; }
    public DbSet<Subcategory>  Subcategories { get; set; }
    public DbSet<Listing> Listings { get; set; }
    public DbSet<ReportLog> ReportLogs { get; set; }

}