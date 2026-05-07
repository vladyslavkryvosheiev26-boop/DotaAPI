using DotaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DotaAPI.Data {
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) {

        public DbSet<Character> Characters => Set<Character>();

    }
}
