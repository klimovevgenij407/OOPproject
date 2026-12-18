using System.Collections.ObjectModel;
using Colonists.Domain;

namespace Colonists.Game.Actions
{
	public static class ActionCosts
	{
		public const int TradeRate = 4;

		public static IReadOnlyDictionary<ResourceType, int> Road { get; } = new ReadOnlyDictionary<ResourceType, int>(new Dictionary<ResourceType, int>
		{
			{ ResourceType.Wood, 1 },
			{ ResourceType.Brick, 1 }
		});

		public static IReadOnlyDictionary<ResourceType, int> Settlement { get; } = new ReadOnlyDictionary<ResourceType, int>(new Dictionary<ResourceType, int>
		{
			{ ResourceType.Wood, 1 },
			{ ResourceType.Brick, 1 },
			{ ResourceType.Wool, 1 },
			{ ResourceType.Wheat, 1 }
		});

		public static IReadOnlyDictionary<ResourceType, int> City { get; } = new ReadOnlyDictionary<ResourceType, int>(new Dictionary<ResourceType, int>
		{
			{ ResourceType.Ore, 3 },
			{ ResourceType.Wheat, 2 }
		});
	}
}
