using System;
using System.Collections.Generic;
using System.Text;

namespace TT.Lib.Entities
{
	public class Brand : BaseName, IId
	{
		public IEnumerable<Product> Products { get; set; }
	}
}
