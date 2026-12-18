using Colonists.Domain;

namespace Colonists.Game.Config
{
	public sealed record PlayerConfiguration(string Name, string InitialNodeId);

	public sealed class GameConfiguration
	{
		public Board Board { get; }
		public IReadOnlyList<PlayerConfiguration> Players { get; }
		public int MaxRounds { get; }

		public GameConfiguration(Board board, IReadOnlyList<PlayerConfiguration> players, int maxRounds)
		{
			ArgumentNullException.ThrowIfNull(board);
			ArgumentNullException.ThrowIfNull(players);
			if (players.Count != 2) throw new ArgumentException("В конфигурации должно быть ровно два игрока", nameof(players));
			if (maxRounds <= 0) throw new ArgumentOutOfRangeException(nameof(maxRounds), "Количество раундов должно быть положительным");
			Board = board;
			Players = new List<PlayerConfiguration>(players);
			MaxRounds = maxRounds;
		}
	}
}
