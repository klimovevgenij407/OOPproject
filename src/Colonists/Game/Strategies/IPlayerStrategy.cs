using Colonists.Domain;
using Colonists.Game.Actions;

namespace Colonists.Game.Strategies
{
	public interface IPlayerStrategy
	{
		string Name { get; }
		IGameAction ChooseAction(Game game, Player player);
	}
}
