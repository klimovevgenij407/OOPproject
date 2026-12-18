namespace Colonists.Domain
{
	public class Hex
	{
		public string Id { get; }
		public TerrainType Terrain { get; }
		public int Number { get; }

		public Hex(string id, TerrainType terrain, int number)
		{
			ArgumentException.ThrowIfNullOrWhiteSpace(id);
			if (number < 2 || number > 12)
			{
				throw new ArgumentOutOfRangeException(nameof(number), "Число гекса должно быть от 2 до 12");
			}
			Id = id;
			Terrain = terrain;
			Number = number;
		}
	}
}
