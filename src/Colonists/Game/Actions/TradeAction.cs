using Colonists.Domain;

namespace Colonists.Game.Actions
{
	public sealed class TradeAction : IGameAction
	{
		public ResourceType GiveResource { get; }
		public ResourceType ReceiveResource { get; }
		public string Name => $"Обменять {ActionCosts.TradeRate} {ResourceNames.GetName(GiveResource)} на 1 {ResourceNames.GetName(ReceiveResource)}";

		public TradeAction(ResourceType giveResource, ResourceType receiveResource)
		{
			if (!Enum.IsDefined(giveResource)) throw new ArgumentOutOfRangeException(nameof(giveResource), "Неизвестный тип ресурса");
			if (!Enum.IsDefined(receiveResource)) throw new ArgumentOutOfRangeException(nameof(receiveResource), "Неизвестный тип ресурса");
			GiveResource = giveResource;
			ReceiveResource = receiveResource;
		}

		public bool CanExecute(Game game)
		{
			ArgumentNullException.ThrowIfNull(game);
			Player? player = game.ActivePlayer;
			if (player is null) return false;
			if (GiveResource == ReceiveResource) return false;
			return player.GetResourceCount(GiveResource) >= ActionCosts.TradeRate;
		}

		public string Execute(Game game)
		{
			ArgumentNullException.ThrowIfNull(game);
			if (!CanExecute(game)) throw new InvalidOperationException("Нельзя выполнить обмен");
			Player player = game.ActivePlayer!;
			Dictionary<ResourceType, int> cost = new Dictionary<ResourceType, int>
			{
				{ GiveResource, ActionCosts.TradeRate }
			};
			if (!player.TrySpendResources(cost)) throw new InvalidOperationException("Недостаточно ресурсов для обмена");
			player.AddResource(ReceiveResource, 1);
			return $"{player.Name} обменивает {ActionCosts.TradeRate} {ResourceNames.GetName(GiveResource)} на 1 {ResourceNames.GetName(ReceiveResource)}";
		}
	}
}
