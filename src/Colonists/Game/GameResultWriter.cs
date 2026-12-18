using Colonists.Domain;

namespace Colonists.Game
{
	public static class GameResultWriter
	{
		public static void Write(Game game, string path)
		{
			ArgumentNullException.ThrowIfNull(game);
			ArgumentException.ThrowIfNullOrWhiteSpace(path);

			List<string> lines = new List<string>();
			if (game.IsDraw)
			{
				lines.Add("Победитель: ничья");
			}
			else if (game.Winner is not null)
			{
				lines.Add($"Победитель: {game.Winner.Name}");
			}
			else
			{
				lines.Add("Победитель: не определён");
			}
			lines.Add($"Раундов сыграно: {game.Round}");
			lines.Add("Финальные очки:");
			foreach (Player player in game.Players)
			{
				lines.Add($"{player.Name}: {player.VictoryPoints}");
			}
			lines.Add("История построек:");
			if (game.BuildHistory.Count == 0)
			{
				lines.Add("Построек нет");
			}
			else
			{
				foreach (string entry in game.BuildHistory)
				{
					lines.Add(entry);
				}
			}
			File.WriteAllLines(path, lines);
		}
	}
}
