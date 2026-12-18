namespace Colonists.Domain
{
	public static class TerrainResourceMap
	{
		private static readonly IReadOnlyDictionary<TerrainType, ResourceType> _map = new Dictionary<TerrainType, ResourceType>
		{
			{TerrainType.Forest, ResourceType.Wood},
			{TerrainType.Pasture, ResourceType.Wool},
			{TerrainType.Fields, ResourceType.Wheat},
			{TerrainType.Mountains, ResourceType.Ore},
			{TerrainType.Hills, ResourceType.Brick}
		};

		public static ResourceType GetResourceForTerrain(TerrainType terrain)
		{
			if (!_map.TryGetValue(terrain, out var resource))
			{
				throw new ArgumentException("Неизвестный тип местности");
			}
			return resource;
		}
	}
}
