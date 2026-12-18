namespace Colonists.Domain
{
	public class BuildingFactory
	{
		public static IBuilding CreateSettlement(Player owner, string nodeId) => new Settlement(owner, nodeId);
		public static IBuilding CreateCity(Player owner, string nodeId) => new City(owner, nodeId);
	}
}
