using Microsoft.EntityFrameworkCore;

namespace UrlShortener.server.Models
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
		{

		}

		public DbSet<ShortUrl> ShortUrls { get; set; }
		public DbSet<UserDTO> UserDTOs { get; set; }
		public DbSet<UserModel> UserModels { get; set; }
	}
}
