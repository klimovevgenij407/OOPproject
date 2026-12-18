using Colonists.Domain;
using Colonists.Game.Actions;

namespace Colonists.Game.Strategies
{
	public sealed class RandomBotStrategy : IPlayerStrategy
	{
		private readonly Random _random;
		public string Name => "Случайный бот";

		public RandomBotStrategy() : this(new Random())
		{
		}

		public RandomBotStrategy(Random random)
		{
			ArgumentNullException.ThrowIfNull(random);
			_random = random;
		}

		public IGameAction ChooseAction(Game game, Player player)
		{
			ArgumentNullException.ThrowIfNull(game);
			ArgumentNullException.ThrowIfNull(player);
			List<IGameAction> actions = StrategyHelper.GetLegalBuildActions(game, player).ToList();
			foreach (ResourceType give in Enum.GetValues<ResourceType>())
			{
				if (player.GetResourceCount(give) < ActionCosts.TradeRate) continue;
				ResourceType receive = GetRandomOtherResource(give);
				TradeAction tradeAction = new TradeAction(give, receive);
				if (tradeAction.CanExecute(game)) actions.Add(tradeAction);
			}
			if (actions.Count == 0) return new PassAction();
			return actions[_random.Next(actions.Count)];
		}

		private ResourceType GetRandomOtherResource(ResourceType excluded)
		{
			ResourceType[] resources = Enum.GetValues<ResourceType>().Where(resource => resource != excluded).ToArray();
			return resources[_random.Next(resources.Length)];
		}
	}
}
