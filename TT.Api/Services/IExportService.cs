using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TT.Api.DTOs;

namespace TT.Api.Services
{
	public interface IExportService
	{
		Task<IEnumerable<object>> ExportBrandsAsync(ExportBrandQueryParameters input);
	}
}
