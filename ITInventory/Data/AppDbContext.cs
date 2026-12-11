using Microsoft.EntityFrameworkCore;
using ITInventory.Models;
namespace ITInventory.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Equipment> Equipments { get; set; }
		public DbSet<Loan> Loans { get; set; }
	}
}
