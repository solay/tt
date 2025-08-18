using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TT.Api.DTOs;
using TT.Lib.DataAccess;
using TT.Lib.Entities;
using TT.Lib.Helpers;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace TT.Api.Services
{
	public class ExportService : IExportService
	{
		private readonly IProductPropertyService productPropertyService;
		private readonly IPropertyService propertyService;
		private readonly IBrandService brandService;

		public ExportService(
			IProductPropertyService productPropertyService,
			IPropertyService productService,
			IBrandService brandService)
		{
			this.productPropertyService = productPropertyService;
			this.propertyService = productService;
			this.brandService = brandService;
		}

		public async Task<IEnumerable<object>> ExportBrandsAsync(ExportBrandQueryParameters input)
		{
			var brandPageResult = await GetBrandsPageResult(input);

			var allProperties = (await this.propertyService.Query()).ToList();
			var propertyTree = PropertyTreeBuilder.BuildPropertyTree(allProperties);

			var result = brandPageResult.Items.Select(b => new
			{
				Brand = b.Name,
				Products = b.Products.Select(p =>
				{
					var values = p.Properties.ToDictionary(p => p.PropertyId, p => p.Value);

					var dynamicProps = new Dictionary<string, object>();
					foreach (var root in propertyTree)
					{
						dynamicProps[root.Name] = PropertyTreeBuilder.BuildDynamicProperties(root, values);
					}

					return new BrandExportDto
					{
						Id = p.Key,
						Name = p.Name,
						Properties = dynamicProps
					};
				}).ToList()
			});

			return result;
		}

		private async Task<ExportBrandPageResult<Brand>> GetBrandsPageResult(ExportBrandQueryParameters input)
		{
			IQueryable<Brand> brandsQuery = (await this.brandService.Query())
					.Include(x => x.Products)
					.ThenInclude(x => x.Properties);

			if (!string.IsNullOrEmpty(input.BrandName))
			{
				brandsQuery = brandsQuery.Where(b => b.Name.Contains(input.BrandName));
			}

			if (!string.IsNullOrEmpty(input.ProductName))
			{
				brandsQuery = brandsQuery
					.Select(b => new Brand
					{
						Id = b.Id,
						Name = b.Name,
						Products = b.Products
							.Where(p => p.Name.Contains(input.ProductName))
					});
			}

			if (!string.IsNullOrEmpty(input.ProductKey))
			{
				brandsQuery = brandsQuery
					.Select(b => new Brand
					{
						Id = b.Id,
						Name = b.Name,
						Products = b.Products
							.Where(p => p.Key.Contains(input.ProductKey))
					});
			}

			var totalCount = brandsQuery.Count();

			var result = brandsQuery
				.Skip((input.Page - 1) * input.PageSize)
				.Take(input.PageSize)
				.ToList();

			return new ExportBrandPageResult<Brand>
			{
				TotalCount = totalCount,
				Page = input.Page,
				PageSize = input.PageSize,
				Items = result
			};
		}
	}
}
