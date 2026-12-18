namespace Colonists.Domain
{
	public sealed record Road(Player Owner, string FirstNodeId, string SecondNodeId)
	{
		public bool ConnectsToNode(string nodeId)
		{
			return string.Equals(FirstNodeId, nodeId, StringComparison.Ordinal)
				|| string.Equals(SecondNodeId, nodeId, StringComparison.Ordinal);
		}

		public bool ConnectsNodes(string firstNodeId, string secondNodeId)
		{
			return (string.Equals(FirstNodeId, firstNodeId, StringComparison.Ordinal) && string.Equals(SecondNodeId, secondNodeId, StringComparison.Ordinal))
				|| (string.Equals(FirstNodeId, secondNodeId, StringComparison.Ordinal) && string.Equals(SecondNodeId, firstNodeId, StringComparison.Ordinal));
		}
	}
}
