using Colonists.Domain;

namespace Colonists.Game.Actions
{
	public sealed class BuildSettlementAction : IGameAction
	{
		public string NodeId { get; }
		public string Name => $"Построить поселение в узле {NodeId}";

		public BuildSettlementAction(string nodeId)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(nodeId);
			NodeId = nodeId;
		}

		public bool CanExecute(Game game)
		{
			ArgumentNullException.ThrowIfNull(game);
			Player? player = game.ActivePlayer;
			if (player is null) return false;
			if (!game.Board.HasNode(NodeId)) return false;
			if (game.GetBuildingAt(NodeId) is not null) return false;
			BoardNode node = game.Board.GetNode(NodeId);
			if (node.AdjacentNodeIds.Any(neighborId => game.GetBuildingAt(neighborId) is not null)) return false;
			if (!player.HasResources(ActionCosts.Settlement)) return false;
			return player.Roads.Any(road => road.ConnectsToNode(NodeId));
		}

		public string Execute(Game game)
		{
			ArgumentNullException.ThrowIfNull(game);
			if (!CanExecute(game)) throw new InvalidOperationException("Нельзя построить поселение");
			Player player = game.ActivePlayer!;
			player.TrySpendResources(ActionCosts.Settlement);
			IBuilding building = BuildingFactory.CreateSettlement(player, NodeId);
			player.AddBuilding(building);
			player.AddVictoryPoints(building.VictoryPoints);
			game.RecordBuild($"Раунд {game.Round}: {player.Name} — поселение в узле {NodeId}");
			return $"{player.Name} строит поселение в узле {NodeId}";
		}
	}
}
