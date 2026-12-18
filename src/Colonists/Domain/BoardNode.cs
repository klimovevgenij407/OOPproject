namespace Colonists.Domain
{
	public sealed class BoardNode
	{
		public string Id { get; }
		public IReadOnlyList<string> AdjacentHexIds { get; }
		public IReadOnlyList<string> AdjacentNodeIds { get; }

		public BoardNode(string id, IEnumerable<string> adjacentHexes, IEnumerable<string> adjacentNodes)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(id);
			ArgumentNullException.ThrowIfNull(adjacentHexes);
			ArgumentNullException.ThrowIfNull(adjacentNodes);
			Id = id;
			AdjacentHexIds = new List<string>(adjacentHexes);
			AdjacentNodeIds = new List<string>(adjacentNodes);
		}


	}
}
