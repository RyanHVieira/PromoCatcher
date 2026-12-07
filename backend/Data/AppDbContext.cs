using Microsoft.EntityFrameworkCore;
using PromoCatcher.Models;

namespace PromoCatcher.Data;

public class ApplicationDbContext : DbContext{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options){
        
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Filter> Filters { get; set; }
    public DbSet<Tags> Tags { get; set; }
}