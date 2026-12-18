using Colonists.Domain;

namespace Colonists.Game.Actions
{
	public sealed class PassAction : IGameAction
	{
		public string Name => "Пас";

		public bool CanExecute(Game game)
		{
			ArgumentNullException.ThrowIfNull(game);
			return game.ActivePlayer is not null;
		}

		public string Execute(Game game)
		{
			ArgumentNullException.ThrowIfNull(game);
			if (!CanExecute(game)) throw new InvalidOperationException("Нельзя пасовать вне хода игрока");
			Player player = game.ActivePlayer!;
			return $"{player.Name} пасует";
		}
	}
}
