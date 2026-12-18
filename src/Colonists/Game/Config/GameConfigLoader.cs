using System.Text.Json;
using Colonists.Domain;

namespace Colonists.Game.Config
{
	public static class GameConfigLoader
	{
		private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true,
			ReadCommentHandling = JsonCommentHandling.Skip,
			AllowTrailingCommas = true
		};

		public static GameConfiguration Load(string path)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(path);
			if (!File.Exists(path)) throw new FileNotFoundException($"Файл конфигурации не найден: {path}", path);

			string json = File.ReadAllText(path);
			ConfigDto? dto;
			try
			{
				dto = JsonSerializer.Deserialize<ConfigDto>(json, _options);
			}
			catch (JsonException ex)
			{
				throw new InvalidOperationException($"Некорректный JSON конфигурации: {ex.Message}", ex);
			}

			if (dto is null) throw new InvalidOperationException("Пустая конфигурация поля");
			if (dto.Hexes is null || dto.Hexes.Count == 0) throw new InvalidOperationException("В конфигурации нет гексов");
			if (dto.Nodes is null || dto.Nodes.Count == 0) throw new InvalidOperationException("В конфигурации нет узлов");
			if (dto.Players is null) throw new InvalidOperationException("В конфигурации нет игроков");

			List<Hex> hexes = dto.Hexes.Select(ParseHex).ToList();
			List<BoardNode> nodes = dto.Nodes.Select(ParseNode).ToList();
			Board board = new Board(hexes, nodes);
			List<PlayerConfiguration> players = dto.Players.Select(ParsePlayer).ToList();
			if (players.Count != 2) throw new InvalidOperationException("В конфигурации должно быть ровно два игрока");
			if (players.Select(player => player.Name).Distinct(StringComparer.Ordinal).Count() != players.Count)
			{
				throw new InvalidOperationException("Имена игроков должны различаться");
			}
			foreach (PlayerConfiguration player in players)
			{
				if (!board.HasNode(player.InitialNodeId)) throw new InvalidOperationException($"Начальный узел игрока {player.Name} не найден: {player.InitialNodeId}");
			}
			if (string.Equals(players[0].InitialNodeId, players[1].InitialNodeId, StringComparison.Ordinal))
			{
				throw new InvalidOperationException("Начальные поселения игроков должны находиться в разных узлах");
			}

			int maxRounds = dto.MaxRounds ?? 100;
			if (maxRounds <= 0) throw new InvalidOperationException("maxRounds должно быть положительным числом");
			return new GameConfiguration(board, players, maxRounds);
		}

		private static Hex ParseHex(HexDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Id)) throw new InvalidOperationException("У гекса отсутствует id");
			int? number = dto.Number ?? dto.Numbder;
			if (number is null) throw new InvalidOperationException($"У гекса {dto.Id} отсутствует number");
			TerrainType terrain = ParseTerrain(dto.Terrain, dto.Id);
			return new Hex(dto.Id, terrain, number.Value);
		}

		private static BoardNode ParseNode(NodeDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Id)) throw new InvalidOperationException("У узла отсутствует id");
			List<string> adjacentHexIds = dto.AdjacentHexIds ?? throw new InvalidOperationException($"У узла {dto.Id} отсутствует adjacentHexIds");
			List<string> neighborNodeIds = dto.AdjacentNodeIds ?? dto.NeighborNodeIds ?? throw new InvalidOperationException($"У узла {dto.Id} отсутствует neighborNodeIds");
			return new BoardNode(dto.Id, adjacentHexIds, neighborNodeIds);
		}

		private static PlayerConfiguration ParsePlayer(PlayerDto dto)
		{
			if (string.IsNullOrWhiteSpace(dto.Name)) throw new InvalidOperationException("У игрока отсутствует name");
			string? initialNodeId = dto.InitialNodeId ?? dto.InitialNode ?? dto.StartNodeId ?? dto.StartNode ?? dto.SettlementNodeId ?? dto.NodeId;
			if (string.IsNullOrWhiteSpace(initialNodeId)) throw new InvalidOperationException($"У игрока {dto.Name} отсутствует начальный узел");
			return new PlayerConfiguration(dto.Name, initialNodeId);
		}

		private static TerrainType ParseTerrain(string? value, string hexId)
		{
			if (string.IsNullOrWhiteSpace(value)) throw new InvalidOperationException($"У гекса {hexId} отсутствует terrain");
			string normalized = value.Trim();
			Dictionary<string, TerrainType> russianTerrain = new Dictionary<string, TerrainType>(StringComparer.OrdinalIgnoreCase)
			{
				{ "Лес", TerrainType.Forest },
				{ "Пастбище", TerrainType.Pasture },
				{ "Поля", TerrainType.Fields },
				{ "Горы", TerrainType.Mountains },
				{ "Гора", TerrainType.Mountains },
				{ "Холмы", TerrainType.Hills },
				{ "Холм", TerrainType.Hills }
			};
			if (russianTerrain.TryGetValue(normalized, out TerrainType localTerrain)) return localTerrain;
			if (Enum.TryParse<TerrainType>(normalized, true, out TerrainType terrain) && Enum.IsDefined(terrain)) return terrain;
			throw new InvalidOperationException($"Неизвестный тип местности у гекса {hexId}: {value}");
		}

		private sealed class ConfigDto
		{
			public int? MaxRounds { get; set; }
			public List<HexDto>? Hexes { get; set; }
			public List<NodeDto>? Nodes { get; set; }
			public List<PlayerDto>? Players { get; set; }
		}

		private sealed class HexDto
		{
			public string? Id { get; set; }
			public string? Terrain { get; set; }
			public int? Number { get; set; }
			public int? Numbder { get; set; }
		}

		private sealed class NodeDto
		{
			public string? Id { get; set; }
			public List<string>? AdjacentHexIds { get; set; }
			public List<string>? NeighborNodeIds { get; set; }
			public List<string>? AdjacentNodeIds { get; set; }
		}

		private sealed class PlayerDto
		{
			public string? Name { get; set; }
			public string? InitialNodeId { get; set; }
			public string? InitialNode { get; set; }
			public string? StartNodeId { get; set; }
			public string? StartNode { get; set; }
			public string? SettlementNodeId { get; set; }
			public string? NodeId { get; set; }
		}
	}
}
