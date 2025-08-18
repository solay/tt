using System.Collections.Generic;

namespace TT.Api.DTOs
{
	public class BrandExportDto
	{
		public BrandExportDto()
		{
			Properties = new Dictionary<string, object>();
		}

		public string Id { get; set; }
		public string Name { get; set; }
		public Dictionary<string, object> Properties { get; set; }
	}
}
