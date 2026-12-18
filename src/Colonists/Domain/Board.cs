namespace Colonists.Domain
{
	public sealed class Board
	{
		private readonly Dictionary<string, Hex> _hexes;
		private readonly Dictionary<string, BoardNode> _nodes;

		public IReadOnlyCollection<Hex> Hexes => _hexes.Values;
		public IReadOnlyCollection<BoardNode> Nodes => _nodes.Values;

		public Board(IEnumerable<Hex> hexes, IEnumerable<BoardNode> nodes)
		{
			ArgumentNullException.ThrowIfNull(hexes);
			ArgumentNullException.ThrowIfNull(nodes);
			_hexes = hexes.ToDictionary(hex => hex.Id, StringComparer.Ordinal);
			_nodes = nodes.ToDictionary(nodes => nodes.Id, StringComparer.Ordinal);

			if (_hexes.Count == 0 || _nodes.Count == 0) throw new ArgumentException("Доска должна содержать хотя бы гекс и дорогу");

			foreach (BoardNode node in _nodes.Values)
			{
				if (node.AdjacentHexIds.Count == 0 || node.AdjacentNodeIds.Count == 0) throw new ArgumentException("Дорога должна иметь возле себя другую дорогу и гекс");


				foreach (string hexId in node.AdjacentHexIds)
				{
					if (!_hexes.ContainsKey(hexId)) throw new ArgumentException("Возле дороги несуществующий гекс");
				}

				foreach (string neighborId in node.AdjacentNodeIds)
				{
					if (node.Id == neighborId || !_nodes.TryGetValue(neighborId, out var neighbor) || !neighbor.AdjacentNodeIds.Contains(node.Id, StringComparer.Ordinal))
					{
						throw new ArgumentException("Дороги должны взаоимосвязаны");
					}
				}
			}
		}
		public BoardNode GetNode(string nodeId) => _nodes.TryGetValue(nodeId, out var node) ? node : throw new ArgumentException("Нет такой дороги");
		public Hex GetHex(string hexId) => _hexes.TryGetValue(hexId, out var hex) ? hex : throw new ArgumentException("Нет такого гекса");
		public bool HasNode(string nodeId) => nodeId is not null && _nodes.ContainsKey(nodeId);
		public bool HasHex(string hexId) => hexId is not null && _hexes.ContainsKey(hexId);

		public bool AreNeighbors(string firstNodeId, string secondNodeId) => _nodes.TryGetValue(firstNodeId, out var node) && node.AdjacentNodeIds.Contains(secondNodeId, StringComparer.Ordinal);
		public IEnumerable<Hex> GetAdjacentHexes(string nodeId) => GetNode(nodeId).AdjacentHexIds.Select(GetHex);

		public IEnumerable<(string FirstNodeId, string SecondNodeId)> GetEdges()
		{
			foreach (BoardNode node in _nodes.Values)
			{
				foreach (string neighborId in node.AdjacentNodeIds)
				{
					if (string.CompareOrdinal(node.Id, neighborId) < 0)
					{
						yield return (node.Id, neighborId);
					}
				}
			}
		}
	}
}
