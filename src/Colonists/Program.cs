using Colonists.Domain;
using Colonists.Game;
using Colonists.Game.Config;
using Colonists.Game.Strategies;

try
{
	if (args.Length > 2)
	{
		Console.Error.WriteLine("Использование: Colonists [путь к board.json] [сид]");
		return 1;
	}

	string configPath = args.Length > 0 ? args[0] : ResolveDefaultConfigPath();
	int? requestedSeed = null;
	if (args.Length > 1)
	{
		if (!int.TryParse(args[1], out int parsedSeed))
		{
			Console.Error.WriteLine("Сид должен быть целым числом");
			return 1;
		}
		requestedSeed = parsedSeed;
	}

	GameConfiguration configuration = GameConfigLoader.Load(configPath);
	int seed = requestedSeed ?? Random.Shared.Next();
	Console.WriteLine($"Сид: {seed}");

	DiceRoller diceRoller = new DiceRoller(new Random(seed));
	List<Player> players = configuration.Players.Select(player => new Player(player.Name)).ToList();
	List<IPlayerStrategy> strategies = new List<IPlayerStrategy>
	{
		new GreedyBotStrategy(),
		new RandomBotStrategy(new Random(seed + 1))
	};
	Game game = new Game(configuration.Board, players, strategies, diceRoller, configuration.MaxRounds);
	for (int index = 0; index < players.Count; index++)
	{
		game.PlaceInitialSettlement(players[index], configuration.Players[index].InitialNodeId);
	}
	game.Run();

	string resultPath = Path.Combine(Directory.GetCurrentDirectory(), "game_result.txt");
	GameResultWriter.Write(game, resultPath);
	Console.WriteLine($"Результат записан в {resultPath}");
	return 0;
}
catch (Exception ex)
{
	Console.Error.WriteLine($"Ошибка: {ex.Message}");
	return 1;
}

static string ResolveDefaultConfigPath()
{
	string[] candidates =
	{
		Path.Combine(Directory.GetCurrentDirectory(), "config", "board.json"),
		Path.Combine(Directory.GetCurrentDirectory(), "src", "Colonists", "config", "board.json"),
		Path.Combine(AppContext.BaseDirectory, "config", "board.json")
	};
	foreach (string candidate in candidates)
	{
		if (File.Exists(candidate)) return candidate;
	}
	return candidates[0];
}
