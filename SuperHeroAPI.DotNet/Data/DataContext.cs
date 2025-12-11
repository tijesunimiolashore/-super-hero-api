using Microsoft.EntityFrameworkCore;

namespace SuperHeroAPI.DotNet.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

		}

        public DbSet<Controllers.Entities.SuperHero> SuperHeroes { get; set; }
	}
}
