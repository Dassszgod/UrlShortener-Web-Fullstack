using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrlShortener.server.Models;

namespace UrlShortener.server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShortUrlController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShortUrlController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/ShortUrl
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShortUrl>>> GetShortUrls()
        {
            return await _context.ShortUrls.ToListAsync();
        }

        // GET: api/ShortUrl/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ShortUrl>> GetShortUrl(int id)
        {
            var shortUrl = await _context.ShortUrls.FindAsync(id);

            if (shortUrl == null)
            {
                return NotFound();
            }

            return shortUrl;
        }

        // PUT: api/ShortUrl/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutShortUrl(int id, ShortUrl shortUrl)
        {
            if (id != shortUrl.Id)
            {
                return BadRequest();
            }

            _context.Entry(shortUrl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ShortUrlExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

		[NonAction]
		public string GenerateShortCode(string url)
        {
			return url.Substring(0, url.Length / 2);
		}

		// POST: api/ShortUrl
		// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
		[HttpPost]
        public async Task<ActionResult<ShortUrl>> PostShortUrl(CreateShortUrlRequest request)
        {
            var shortUrl = new ShortUrl
            {
                OriginalUrl = request.OriginalUrl,
                CreatedBy = request.CreatedBy,
                CreatedData = DateTime.UtcNow,
                ShortCode = GenerateShortCode(request.OriginalUrl)
            };

            _context.ShortUrls.Add(shortUrl);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetShortUrl", new { id = shortUrl.Id }, shortUrl);
        }

        // DELETE: api/ShortUrl/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShortUrl(int id)
        {
            var shortUrl = await _context.ShortUrls.FindAsync(id);
            if (shortUrl == null)
            {
                return NotFound();
            }

            _context.ShortUrls.Remove(shortUrl);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ShortUrlExists(int id)
        {
            return _context.ShortUrls.Any(e => e.Id == id);
        }
    }
}
