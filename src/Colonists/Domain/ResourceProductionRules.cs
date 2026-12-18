namespace Colonists.Domain
{
	public sealed record ResourceProduction(Player Owner, ResourceType Resource, int Amount, string HexId);
	public static class ResourceProductionRules
	{
		public static IReadOnlyList<ResourceProduction> DistributeResources(Board board, IEnumerable<IBuilding> buildings, int diceRoll)
		{
			ArgumentNullException.ThrowIfNull(board);
			ArgumentNullException.ThrowIfNull(buildings);
			if (diceRoll < 2 || diceRoll > 12) throw new ArgumentOutOfRangeException(nameof(diceRoll));

			var produced = new List<ResourceProduction>();
			foreach (IBuilding building in buildings)
			{
				foreach (Hex hex in board.GetAdjacentHexes(building.NodeId))
				{
					if (hex.Number != diceRoll) continue;
					ResourceType resource = TerrainResourceMap.GetResourceForTerrain(hex.Terrain);
					building.Owner.AddResource(resource, building.ProductionAmount);
					produced.Add(new ResourceProduction(building.Owner, resource, building.ProductionAmount, hex.Id));
				}
			}

			return produced;
		}
	}
}
