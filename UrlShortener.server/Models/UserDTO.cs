using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace UrlShortener.server.Models
{
	public class UserDTO
	{
		[Key]
		public string? UserName { get; set; }
		public string? Password { get; set; }
	}
}
