using System.Collections.Generic;

namespace TT.Api.DTOs
{
	public class ExportBrandPageResult<T>
	{
		public int TotalCount { get; set; }
		public int Page { get; set; }
		public int PageSize { get; set; }
		public IEnumerable<T> Items { get; set; }
	}
}
