namespace TT.Api.DTOs
{
	public class ExportBrandQueryParameters
	{
		public int Page { get; set; } = 1;
		public int PageSize { get; set; } = 5;

		public string? BrandName { get; set; }
		public string? ProductName { get; set; }
		public string? ProductKey { get; set; }
	}
}
