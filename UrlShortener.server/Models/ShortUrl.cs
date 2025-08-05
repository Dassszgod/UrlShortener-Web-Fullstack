namespace UrlShortener.server.Models
{
	public class ShortUrl
	{
		public int Id { get; set; }
		public string OriginalUrl { get; set; }
		public string ShortCode { get; set; }
		public DateTime CreatedData { get; set; }
		public string CreatedBy { get; set; }
	}
}
