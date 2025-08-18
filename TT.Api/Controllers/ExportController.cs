using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TT.Api.DTOs;
using TT.Api.Services;

namespace TT.Api.Controllers
{
	[Route("[controller]")]
	[ApiController]
	public class ExportController : ControllerBase
	{
		private readonly IExportService exportsService;

		public ExportController(IExportService exportService)
		{
			this.exportsService = exportService;
		}

		[HttpGet]
		[Route("[action]")]
		public async Task<IActionResult> Brand([FromQuery] ExportBrandQueryParameters input)

		{
			var result = await this.exportsService.ExportBrandsAsync(input);
			return Ok(result);
		}
	}
}
