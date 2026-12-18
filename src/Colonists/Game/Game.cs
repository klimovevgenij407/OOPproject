using System.Collections.ObjectModel;
using Colonists.Domain;
using Colonists.Game.Actions;
using Colonists.Game.Strategies;

namespace Colonists.Game
{
	public sealed class Game
	{
		public const int VictoryPointsToWin = 10;
		private readonly Board _board;
		private readonly IReadOnlyList<Player> _players;
		private readonly IReadOnlyDictionary<Player, IPlayerStrategy> _strategies;
		private readonly DiceRoller _diceRoller;
		private readonly List<string> _buildHistory;
		private readonly List<string> _actionHistory;
		private readonly List<string> _logEntries;

		public Board Board => _board;
		public IReadOnlyList<Player> Players => _players;
		public IReadOnlyList<string> BuildHistory => _buildHistory;
		public IReadOnlyList<string> ActionHistory => _actionHistory;
		public IReadOnlyList<string> LogEntries => _logEntries;
		public int MaxRounds { get; }
		public int Round { get; private set; }
		public Player? ActivePlayer { get; private set; }
		public Player? Winner { get; private set; }
		public bool IsDraw { get; private set; }
		public bool IsFinished { get; private set; }

		public Game(Board board, IEnumerable<Player> players, IEnumerable<IPlayerStrategy> strategies, DiceRoller diceRoller, int maxRounds = 100)
		{
			ArgumentNullException.ThrowIfNull(board);
			ArgumentNullException.ThrowIfNull(players);
			ArgumentNullException.ThrowIfNull(strategies);
			ArgumentNullException.ThrowIfNull(diceRoller);
			if (maxRounds <= 0) throw new ArgumentOutOfRangeException(nameof(maxRounds), "Количество раундов должно быть положительным");

			List<Player> playerList = players.ToList();
			if (playerList.Count != 2) throw new ArgumentException("В игре должно быть ровно два игрока", nameof(players));
			if (playerList.Any(player => player is null)) throw new ArgumentException("Список игроков содержит пустое значение", nameof(players));
			if (playerList.Select(player => player.Name).Distinct(StringComparer.Ordinal).Count() != playerList.Count)
			{
				throw new ArgumentException("Имена игроков должны различаться", nameof(players));
			}

			List<IPlayerStrategy> strategyList = strategies.ToList();
			if (strategyList.Count != playerList.Count) throw new ArgumentException("Количество стратегий должно совпадать с количеством игроков", nameof(strategies));
			if (strategyList.Any(strategy => strategy is null)) throw new ArgumentException("Список стратегий содержит пустое значение", nameof(strategies));

			_board = board;
			_players = new ReadOnlyCollection<Player>(playerList);
			Dictionary<Player, IPlayerStrategy> strategyMap = new Dictionary<Player, IPlayerStrategy>();
			for (int index = 0; index < playerList.Count; index++)
			{
				strategyMap[playerList[index]] = strategyList[index];
			}
			_strategies = new ReadOnlyDictionary<Player, IPlayerStrategy>(strategyMap);
			_diceRoller = diceRoller;
			MaxRounds = maxRounds;
			_buildHistory = new List<string>();
			_actionHistory = new List<string>();
			_logEntries = new List<string>();
		}

		public void PlaceInitialSettlement(Player player, string nodeId)
		{
			ArgumentNullException.ThrowIfNull(player);
			ArgumentException.ThrowIfNullOrWhiteSpace(nodeId);
			if (ActivePlayer is not null || Round != 0) throw new InvalidOperationException("Начальные поселения размещаются до начала игры");
			if (!_players.Contains(player)) throw new ArgumentException("Игрок не участвует в игре", nameof(player));
			if (!_board.HasNode(nodeId)) throw new ArgumentException("Нет такого узла", nameof(nodeId));
			if (player.Buildings.Count > 0) throw new InvalidOperationException("У игрока уже есть начальное поселение");
			if (GetBuildingAt(nodeId) is not null) throw new InvalidOperationException("Узел уже занят постройкой");

			IBuilding settlement = BuildingFactory.CreateSettlement(player, nodeId);
			player.AddBuilding(settlement);
			player.AddVictoryPoints(settlement.VictoryPoints);
			string message = $"Подготовка: {player.Name} — начальное поселение в узле {nodeId}";
			_buildHistory.Add(message);
			Log(message);
			foreach (Hex hex in _board.GetAdjacentHexes(nodeId))
			{
				ResourceType resource = TerrainResourceMap.GetResourceForTerrain(hex.Terrain);
				player.AddResource(resource, 1);
				Log($"  {player.Name} получает 1 x {ResourceNames.GetName(resource)} с гекса {hex.Id}");
			}
		}

		public void Run()
		{
			if (IsFinished) throw new InvalidOperationException("Игра уже завершена");
			if (Round != 0) throw new InvalidOperationException("Игра уже запускалась");

			Log("=== Симуляция начинается ===");
			int round = 1;
			while (round <= MaxRounds && !IsFinished)
			{
				Round = round;
				Log($"--- Раунд {round} ---");
				foreach (Player player in _players)
				{
					if (IsFinished) break;
					PlayTurn(player);
				}
				round++;
			}
			if (!IsFinished)
			{
				FinishByPoints();
			}
			ActivePlayer = null;
			Log($"=== Игра завершена на раунде {Round} ===");
		}

		public bool TryExecuteAction(IGameAction action)
		{
			ArgumentNullException.ThrowIfNull(action);
			if (ActivePlayer is null) throw new InvalidOperationException("Сейчас не ход игрока");
			if (!action.CanExecute(this)) return false;

			Player currentPlayer = ActivePlayer;
			string message = action.Execute(this);
			_actionHistory.Add($"Раунд {Round}, {currentPlayer.Name}: {message}");
			Log($"  {message}");
			if (currentPlayer.VictoryPoints >= VictoryPointsToWin)
			{
				Winner = currentPlayer;
				IsFinished = true;
				Log($"{currentPlayer.Name} набирает {currentPlayer.VictoryPoints} победных очков и побеждает!");
			}
			return true;
		}

		public IEnumerable<IBuilding> GetAllBuildings()
		{
			return _players.SelectMany(player => player.Buildings);
		}

		public IBuilding? GetBuildingAt(string nodeId)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(nodeId);
			foreach (Player player in _players)
			{
				IBuilding? building = player.GetBuildingAt(nodeId);
				if (building is not null) return building;
			}
			return null;
		}

		public bool HasRoadOnEdge(string firstNodeId, string secondNodeId)
		{
			return _players.Any(player => player.Roads.Any(road => road.ConnectsNodes(firstNodeId, secondNodeId)));
		}

		public void RecordBuild(string description)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(description);
			_buildHistory.Add(description);
		}

		public void Log(string message)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(message);
			_logEntries.Add(message);
			Console.WriteLine(message);
		}

		private void PlayTurn(Player player)
		{
			ActivePlayer = player;
			Log($"Ход игрока {player.Name} (победных очков: {player.VictoryPoints})");
			int diceRoll = _diceRoller.RollTwoDice();
			Log($"{player.Name} бросает кубики: выпало {diceRoll}");

			IReadOnlyList<ResourceProduction> produced = ResourceProductionRules.DistributeResources(_board, GetAllBuildings(), diceRoll);
			if (produced.Count == 0)
			{
				Log($"  Гексов с номером {diceRoll} рядом с постройками нет");
			}
			else
			{
				foreach (ResourceProduction production in produced)
				{
					Log($"  {production.Owner.Name} получает {production.Amount} x {ResourceNames.GetName(production.Resource)} с гекса {production.HexId}");
				}
			}

			IPlayerStrategy strategy = _strategies[player];
			IGameAction chosenAction = strategy.ChooseAction(this, player) ?? new PassAction();
			if (!TryExecuteAction(chosenAction))
			{
				Log($"  Действие \"{chosenAction.Name}\" недоступно, игрок пасует");
				TryExecuteAction(new PassAction());
			}
		}

		private void FinishByPoints()
		{
			IsFinished = true;
			int maxPoints = _players.Max(player => player.VictoryPoints);
			List<Player> leaders = _players.Where(player => player.VictoryPoints == maxPoints).ToList();
			if (leaders.Count > 1)
			{
				IsDraw = true;
				Winner = null;
				Log($"После {MaxRounds} раундов ничья: у игроков по {maxPoints} очков");
				return;
			}
			Winner = leaders[0];
			Log($"После {MaxRounds} раундов побеждает {Winner.Name} с {Winner.VictoryPoints} очками");
		}
	}
}
