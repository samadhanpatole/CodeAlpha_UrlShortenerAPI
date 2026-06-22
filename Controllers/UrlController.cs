using Microsoft.AspNetCore.Mvc;
using UrlShortenerAPI.Data;
using UrlShortenerAPI.Models;

namespace UrlShortenerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UrlController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UrlController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("shorten")]
        public IActionResult ShortenUrl([FromBody] string originalUrl)
        {
            string shortCode = Guid.NewGuid().ToString().Substring(0, 6);

            var shortUrl = new ShortUrl
            {
                OriginalUrl = originalUrl,
                ShortCode = shortCode
            };

            _context.ShortUrls.Add(shortUrl);
            _context.SaveChanges();

            return Ok(shortCode);
        }

        [HttpGet("{code}")]
        public IActionResult GetOriginalUrl(string code)
        {
            var url = _context.ShortUrls.FirstOrDefault(x => x.ShortCode == code);

            if (url == null)
            {
                return NotFound();
            }

            return Redirect(url.OriginalUrl!);
        }
    }
}