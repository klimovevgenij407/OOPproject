using Colonists.Domain;

namespace Colonists.Game.Actions
{
	public sealed class BuildRoadAction : IGameAction
	{
		public string FirstNodeId { get; }
		public string SecondNodeId { get; }
		public string Name => $"Построить дорогу {FirstNodeId}-{SecondNodeId}";

		public BuildRoadAction(string firstNodeId, string secondNodeId)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(firstNodeId);
			ArgumentException.ThrowIfNullOrWhiteSpace(secondNodeId);
			FirstNodeId = firstNodeId;
			SecondNodeId = secondNodeId;
		}

		public bool CanExecute(Game game)
		{
			ArgumentNullException.ThrowIfNull(game);
			Player? player = game.ActivePlayer;
			if (player is null) return false;
			if (!game.Board.HasNode(FirstNodeId) || !game.Board.HasNode(SecondNodeId)) return false;
			if (!game.Board.AreNeighbors(FirstNodeId, SecondNodeId)) return false;
			if (game.HasRoadOnEdge(FirstNodeId, SecondNodeId)) return false;
			if (!player.HasResources(ActionCosts.Road)) return false;
			return IsConnectedToPlayerNetwork(player);
		}

		public string Execute(Game game)
		{
			ArgumentNullException.ThrowIfNull(game);
			if (!CanExecute(game)) throw new InvalidOperationException("Нельзя построить дорогу");
			Player player = game.ActivePlayer!;
			player.TrySpendResources(ActionCosts.Road);
			Road road = new Road(player, FirstNodeId, SecondNodeId);
			player.AddRoad(road);
			game.RecordBuild($"Раунд {game.Round}: {player.Name} — дорога {FirstNodeId}-{SecondNodeId}");
			return $"{player.Name} строит дорогу {FirstNodeId}-{SecondNodeId}";
		}

		private bool IsConnectedToPlayerNetwork(Player player)
		{
			return player.Buildings.Any(building => string.Equals(building.NodeId, FirstNodeId, StringComparison.Ordinal) || string.Equals(building.NodeId, SecondNodeId, StringComparison.Ordinal))
				|| player.Roads.Any(road => road.ConnectsToNode(FirstNodeId) || road.ConnectsToNode(SecondNodeId));
		}
	}
}
