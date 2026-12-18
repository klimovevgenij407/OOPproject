using Colonists.Domain;

namespace Colonists.Game.Actions
{
	public sealed class UpgradeToCityAction : IGameAction
	{
		public string NodeId { get; }
		public string Name => $"Улучшить поселение в узле {NodeId} до города";

		public UpgradeToCityAction(string nodeId)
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
			IBuilding? building = player.GetBuildingAt(NodeId);
			if (building is null || building.Level != BuildingLevel.Settlement) return false;
			return player.HasResources(ActionCosts.City);
		}

		public string Execute(Game game)
		{
			ArgumentNullException.ThrowIfNull(game);
			if (!CanExecute(game)) throw new InvalidOperationException("Нельзя улучшить поселение до города");
			Player player = game.ActivePlayer!;
			IBuilding building = player.GetBuildingAt(NodeId) ?? throw new InvalidOperationException("В узле нет постройки игрока");
			player.TrySpendResources(ActionCosts.City);
			IBuilding city = BuildingFactory.CreateCity(player, NodeId);
			player.ReplaceBuilding(building, city);
			int pointsDelta = city.VictoryPoints - building.VictoryPoints;
			if (pointsDelta > 0)
			{
				player.AddVictoryPoints(pointsDelta);
			}
			game.RecordBuild($"Раунд {game.Round}: {player.Name} — город в узле {NodeId} (улучшено поселение)");
			return $"{player.Name} улучшает поселение в узле {NodeId} до города";
		}
	}
}
