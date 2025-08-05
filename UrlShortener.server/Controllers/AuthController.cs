using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UrlShortener.server.Models;

namespace UrlShortener.server.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly ApplicationDbContext _context;
		private readonly IConfiguration _configuration;

		public AuthController(ApplicationDbContext context, IConfiguration configuration)
		{
			_context = context;
			_configuration = configuration;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody] UserDTO dto)
		{
			var userCheck = await _context.UserModels.FirstOrDefaultAsync(u => u.UserName == dto.UserName);
			if (userCheck != null)
			{
				return BadRequest("User with this name already registered!");
			}

			if (dto.Password == null || dto.Password.Length <= 8)
			{
				return BadRequest("Password must contain at least 8 chars!");
			}

			var user = new UserModel
			{
				UserName = dto.UserName,
				PasswordHash = PasswordHasher.Hash(dto.Password)
			};

			_context.UserModels.Add(user);
			await _context.SaveChangesAsync();

			return Ok(new { message = "User registered!" });
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] UserDTO dto)
		{
			var user = await _context.UserModels.FirstOrDefaultAsync(u => u.UserName == dto.UserName);

			if (user == null)
				return Unauthorized("User not found");

			if (dto.Password == null)
				return Unauthorized("Invalid credentials");

			if (user.PasswordHash != PasswordHasher.Hash(dto.Password))
				return Unauthorized("Invalid credentials");

			var token = GenerateJwtToken(user);

			return Ok(new { user.Id, user.UserName, token });
		}

		[Authorize]
		[HttpGet("me")]
		public IActionResult GetCurrentUser()
		{
			var userName = User.Identity?.Name;
			var id = User.FindFirst("id")?.Value;

			return Ok(new { userName, id });
		}
		private string GenerateJwtToken(UserModel user)
		{
			var jwtConfig = _configuration.GetSection("JwtConfig");

			var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig["Key"]!));
			var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

			var claims = new[]
			{
			new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
			new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
			new Claim("id", user.Id.ToString())
			};

			var token = new JwtSecurityToken(
				issuer: jwtConfig["Issuer"],
				audience: jwtConfig["Audience"],
				claims: claims,
				expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtConfig["TokenValidityMins"] ?? "30")),
				signingCredentials: credentials
			);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
