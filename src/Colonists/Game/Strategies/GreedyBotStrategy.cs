using Colonists.Domain;
using Colonists.Game.Actions;

namespace Colonists.Game.Strategies
{
	public sealed class GreedyBotStrategy : IPlayerStrategy
	{
		public string Name => "Жадный бот";

		public IGameAction ChooseAction(Game game, Player player)
		{
			ArgumentNullException.ThrowIfNull(game);
			ArgumentNullException.ThrowIfNull(player);

			List<UpgradeToCityAction> cityActions = player.Buildings
				.Where(building => building.Level == BuildingLevel.Settlement)
				.Select(building => new UpgradeToCityAction(building.NodeId))
				.Where(action => action.CanExecute(game))
				.OrderByDescending(action => StrategyHelper.ScoreNode(game, action.NodeId))
				.ToList();
			if (cityActions.Count > 0) return cityActions[0];

			List<BuildSettlementAction> settlementActions = game.Board.Nodes
				.Select(node => new BuildSettlementAction(node.Id))
				.Where(action => action.CanExecute(game))
				.OrderByDescending(action => StrategyHelper.ScoreNode(game, action.NodeId))
				.ToList();
			if (settlementActions.Count > 0) return settlementActions[0];

			bool hasConnectedSettlementSite = HasConnectedSettlementSite(game, player);
			if (!hasConnectedSettlementSite)
			{
				List<BuildRoadAction> roadActions = game.Board.GetEdges()
					.Select(edge => new BuildRoadAction(edge.FirstNodeId, edge.SecondNodeId))
					.Where(action => action.CanExecute(game))
					.OrderByDescending(action => ScoreRoad(game, player, action))
					.ToList();
				if (roadActions.Count > 0) return roadActions[0];
			}

			IGameAction? tradeAction = ChooseTradeAction(game, player, hasConnectedSettlementSite);
			if (tradeAction is not null) return tradeAction;

			return new PassAction();
		}

		private static bool HasConnectedSettlementSite(Game game, Player player)
		{
			foreach (BoardNode node in game.Board.Nodes)
			{
				if (game.GetBuildingAt(node.Id) is not null) continue;
				if (!player.Roads.Any(road => road.ConnectsToNode(node.Id))) continue;
				if (node.AdjacentNodeIds.Any(neighborId => game.GetBuildingAt(neighborId) is not null)) continue;
				return true;
			}
			return false;
		}

		private static bool CanExpandNetwork(Game game, Player player)
		{
			foreach ((string firstNodeId, string secondNodeId) in game.Board.GetEdges())
			{
				if (game.HasRoadOnEdge(firstNodeId, secondNodeId)) continue;
				bool connected = player.Buildings.Any(building => string.Equals(building.NodeId, firstNodeId, StringComparison.Ordinal) || string.Equals(building.NodeId, secondNodeId, StringComparison.Ordinal))
					|| player.Roads.Any(road => road.ConnectsToNode(firstNodeId) || road.ConnectsToNode(secondNodeId));
				if (connected) return true;
			}
			return false;
		}

		private static int ScoreRoad(Game game, Player player, BuildRoadAction action)
		{
			int score = 0;
			foreach (string nodeId in new[] { action.FirstNodeId, action.SecondNodeId })
			{
				if (game.GetBuildingAt(nodeId) is not null) continue;
				BoardNode node = game.Board.GetNode(nodeId);
				if (node.AdjacentNodeIds.Any(neighborId => game.GetBuildingAt(neighborId) is not null)) continue;
				score += StrategyHelper.ScoreNode(game, nodeId);
				if (!player.Roads.Any(road => road.ConnectsToNode(nodeId)))
				{
					score += 5;
				}
			}
			return score;
		}

		private static IGameAction? ChooseTradeAction(Game game, Player player, bool hasConnectedSettlementSite)
		{
			List<IReadOnlyDictionary<ResourceType, int>> goals = new List<IReadOnlyDictionary<ResourceType, int>>();
			if (hasConnectedSettlementSite)
			{
				goals.Add(ActionCosts.Settlement);
			}
			else if (CanExpandNetwork(game, player))
			{
				goals.Add(ActionCosts.Road);
			}
			if (player.Buildings.Any(building => building.Level == BuildingLevel.Settlement))
			{
				goals.Add(ActionCosts.City);
			}

			foreach (IReadOnlyDictionary<ResourceType, int> goal in goals)
			{
				foreach (ResourceType receive in Enum.GetValues<ResourceType>())
				{
					int required = goal.GetValueOrDefault(receive);
					if (required == 0 || player.GetResourceCount(receive) >= required) continue;
					foreach (ResourceType give in Enum.GetValues<ResourceType>())
					{
						if (give == receive) continue;
						int available = player.GetResourceCount(give);
						if (available < ActionCosts.TradeRate) continue;
						int reserve = goal.GetValueOrDefault(give);
						if (available - ActionCosts.TradeRate < reserve) continue;
						TradeAction action = new TradeAction(give, receive);
						if (action.CanExecute(game)) return action;
					}
				}
			}
			return null;
		}
	}
}
