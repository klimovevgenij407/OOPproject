namespace Colonists.Domain
{
	public static class ResourceNames
	{
		private static readonly IReadOnlyDictionary<ResourceType, string> _names = new Dictionary<ResourceType, string>
		{
			{ ResourceType.Wood, "древесина" },
			{ ResourceType.Brick, "кирпич" },
			{ ResourceType.Wool, "шерсть" },
			{ ResourceType.Ore, "руда" },
			{ ResourceType.Wheat, "пшеница" }
		};

		public static string GetName(ResourceType resource)
		{
			if (!_names.TryGetValue(resource, out string? name))
			{
				throw new ArgumentException("Неизвестный тип ресурса", nameof(resource));
			}
			return name;
		}
	}
}
