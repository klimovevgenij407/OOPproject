using System.Collections.Generic;
namespace Colonists.Domain
{
	public class Player
	{
		private readonly Dictionary<ResourceType, int> _resources;
		private readonly List<IBuilding> _buildings;
		private readonly List<Road> _roads;
		public string Name { get; }
		public int VictoryPoints { get; private set; }
		public IReadOnlyDictionary<ResourceType, int> Resources => _resources;
		public IReadOnlyList<IBuilding> Buildings => _buildings;
		public IReadOnlyList<Road> Roads => _roads;

		public Player(string name)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(name);
			Name = name;
			VictoryPoints = 0;
			_resources = new Dictionary<ResourceType, int>();
			_buildings = new List<IBuilding>();
			_roads = new List<Road>();
		}

		public int GetResourceCount(ResourceType resource) => _resources.GetValueOrDefault(resource);

		public void AddResource(ResourceType resource, int count)
		{
			if (count <= 0)
			{
				throw new ArgumentOutOfRangeException(nameof(count), "Нельзя добавить неположительноче число ресурсов");
			}
			_resources[resource] = _resources.GetValueOrDefault(resource) + count;
		}

		public bool HasResources(IReadOnlyDictionary<ResourceType, int> cost)
		{
			ArgumentNullException.ThrowIfNull(cost);
			return cost.All(item => item.Value > 0 && GetResourceCount(item.Key) >= item.Value);
		}

		public bool TrySpendResources(IReadOnlyDictionary<ResourceType, int> cost)
		{
			if (!HasResources(cost)) return false;
			foreach ((ResourceType resource, int number) in cost)
			{
				_resources[resource] -= number;
			}
			return true;
		}

		public void AddVictoryPoints(int points)
		{
			if (points <= 0) throw new ArgumentOutOfRangeException(nameof(points), "Нельзя прибавить неположительное количество очков");
			VictoryPoints += points;
		}

		public IBuilding? GetBuildingAt(string nodeId)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(nodeId);
			return _buildings.FirstOrDefault(building => string.Equals(building.NodeId, nodeId, StringComparison.Ordinal));
		}

		public void AddBuilding(IBuilding building)
		{
			ArgumentNullException.ThrowIfNull(building);
			if (!ReferenceEquals(building.Owner, this)) throw new ArgumentException("Постройка должна принадлежать игроку", nameof(building));
			if (GetBuildingAt(building.NodeId) is not null) throw new ArgumentException("В узле уже есть постройка игрока", nameof(building));
			_buildings.Add(building);
		}

		public void ReplaceBuilding(IBuilding building, IBuilding replacement)
		{
			ArgumentNullException.ThrowIfNull(building);
			ArgumentNullException.ThrowIfNull(replacement);
			if (!ReferenceEquals(replacement.Owner, this)) throw new ArgumentException("Постройка должна принадлежать игроку", nameof(replacement));
			if (!string.Equals(building.NodeId, replacement.NodeId, StringComparison.Ordinal)) throw new ArgumentException("Замена должна находиться в том же узле", nameof(replacement));
			int index = _buildings.IndexOf(building);
			if (index < 0) throw new ArgumentException("У игрока нет такой постройки", nameof(building));
			_buildings[index] = replacement;
		}

		public void AddRoad(Road road)
		{
			ArgumentNullException.ThrowIfNull(road);
			if (!ReferenceEquals(road.Owner, this)) throw new ArgumentException("Дорога должна принадлежать игроку", nameof(road));
			if (_roads.Any(existing => existing.ConnectsNodes(road.FirstNodeId, road.SecondNodeId))) throw new ArgumentException("Дорога на этом ребре уже построена", nameof(road));
			_roads.Add(road);
		}
	}
}
