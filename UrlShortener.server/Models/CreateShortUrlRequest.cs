namespace UrlShortener.server.Models
{
	public class CreateShortUrlRequest
	{
		public string OriginalUrl { get; set; }
		public string CreatedBy { get; set; }
	}
}
