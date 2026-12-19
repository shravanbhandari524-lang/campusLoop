using CampusLoop.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusLoop.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{

    public DbSet<User> Users => Set<User>();
}