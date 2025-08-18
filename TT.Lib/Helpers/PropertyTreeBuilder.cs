using System.Collections.Generic;
using System.Linq;
using TT.Lib.Entities;

namespace TT.Lib.Helpers
{
	public static class PropertyTreeBuilder
	{
		public static List<PropertyNode> BuildPropertyTree(List<Property> properties)
		{
			var lookup = properties.ToDictionary(p => p.Id, p => new PropertyNode { Id = p.Id, Name = p.Name });

			foreach (var property in properties)
			{
				if (property.ParentId != 0 && lookup.ContainsKey(property.ParentId))
				{
					lookup[property.ParentId].Children.Add(lookup[property.Id]);
				}
			}

			return lookup.Values.Where(n => properties.First(p => p.Id == n.Id).ParentId == 0).ToList();
		}

		public static Dictionary<string, object> BuildDynamicProperties(
			PropertyNode node,
			Dictionary<int, string> productPropertyValues)
		{
			var result = new Dictionary<string, object>();

			foreach (var child in node.Children)
			{
				if (child.Children.Any())
				{
					result[child.Name] = BuildDynamicProperties(child, productPropertyValues);
				}
				else
				{
					if (productPropertyValues.TryGetValue(child.Id, out var value))
					{
						result[child.Name] = value;
					}
					else
					{
						result[child.Name] = new Dictionary<string, object>();
					}
				}
			}

			return result;
		}
	}

	public class PropertyNode
	{
		public PropertyNode()
		{
			Children = new List<PropertyNode>();
		}

		public int Id { get; set; }
		public string Name { get; set; }
		public List<PropertyNode> Children { get; set; }
	}
}
