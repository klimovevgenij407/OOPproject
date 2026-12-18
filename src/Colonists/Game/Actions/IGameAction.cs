namespace Colonists.Game.Actions
{
	public interface IGameAction
	{
		string Name { get; }
		bool CanExecute(Game game);
		string Execute(Game game);
	}
}
