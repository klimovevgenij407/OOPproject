using Colonists.Domain;
using Colonists.Game.Actions;

namespace Colonists.Game.Strategies
{
	internal static class StrategyHelper
	{
		private static readonly IReadOnlyDictionary<int, int> _diceWeights = new Dictionary<int, int>
		{
			{ 2, 1 },
			{ 3, 2 },
			{ 4, 3 },
			{ 5, 4 },
			{ 6, 5 },
			{ 7, 6 },
			{ 8, 5 },
			{ 9, 4 },
			{ 10, 3 },
			{ 11, 2 },
			{ 12, 1 }
		};

		public static IReadOnlyList<IGameAction> GetLegalBuildActions(Game game, Player player)
		{
			List<IGameAction> actions = new List<IGameAction>();
			foreach (IBuilding building in player.Buildings)
			{
				if (building.Level != BuildingLevel.Settlement) continue;
				UpgradeToCityAction cityAction = new UpgradeToCityAction(building.NodeId);
				if (cityAction.CanExecute(game)) actions.Add(cityAction);
			}
			foreach (BoardNode node in game.Board.Nodes)
			{
				BuildSettlementAction settlementAction = new BuildSettlementAction(node.Id);
				if (settlementAction.CanExecute(game)) actions.Add(settlementAction);
			}
			foreach ((string firstNodeId, string secondNodeId) in game.Board.GetEdges())
			{
				BuildRoadAction roadAction = new BuildRoadAction(firstNodeId, secondNodeId);
				if (roadAction.CanExecute(game)) actions.Add(roadAction);
			}
			return actions;
		}

		public static int ScoreNode(Game game, string nodeId)
		{
			return game.Board.GetAdjacentHexes(nodeId).Sum(hex => _diceWeights.GetValueOrDefault(hex.Number));
		}
	}
}
