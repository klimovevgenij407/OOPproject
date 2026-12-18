namespace Colonists.Domain
{
	public interface IBuilding
	{
		Player Owner { get; }
		string NodeId { get; }
		BuildingLevel Level { get; }
		int VictoryPoints { get; }
		int ProductionAmount { get; }
	}

	public class Settlement : IBuilding
	{
		public Player Owner { get; }
		public string NodeId { get; }
		public BuildingLevel Level => BuildingLevel.Settlement;
		public int VictoryPoints => 1;
		public int ProductionAmount => 1;

		public Settlement(Player player, string id)
		{
			ArgumentNullException.ThrowIfNull(player);
			ArgumentException.ThrowIfNullOrWhiteSpace(id);
			Owner = player;
			NodeId = id;
		}
	}

	public class City : IBuilding
	{
		public Player Owner { get; }
		public string NodeId { get; }
		public BuildingLevel Level => BuildingLevel.City;
		public int VictoryPoints => 2;
		public int ProductionAmount => 2;

		public City(Player player, string id)
		{
			ArgumentNullException.ThrowIfNull(player);
			ArgumentException.ThrowIfNullOrWhiteSpace(id);
			Owner = player;
			NodeId = id;
		}
	}

	public abstract class BuildingDecorator : IBuilding
	{
		protected IBuilding building;
		public Player Owner => building.Owner;
		public string NodeId => building.NodeId;
		public BuildingLevel Level => building.Level;
		public int VictoryPoints => building.VictoryPoints;
		public abstract int ProductionAmount { get; }

		public BuildingDecorator(IBuilding building1)
		{
			ArgumentNullException.ThrowIfNull(building1);
			building = building1;
		}
	}

	public sealed class ProductionBonusDecorator : BuildingDecorator
	{
		private readonly int _bonus;
		public override int ProductionAmount => building.ProductionAmount + _bonus;

		public ProductionBonusDecorator(IBuilding building1, int bonus) : base(building1)
		{
			ArgumentNullException.ThrowIfNull(building1);
			if (bonus <= 0) throw new ArgumentOutOfRangeException("Бонус должен быть положительным");
			_bonus = bonus;
		}
	}
}
