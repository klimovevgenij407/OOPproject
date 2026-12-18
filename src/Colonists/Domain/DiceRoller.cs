namespace Colonists.Domain
{
	public class DiceRoller
	{
		private readonly Random _random;

		public DiceRoller()
		{
			_random = new Random();
		}

		public DiceRoller(Random random)
		{
			ArgumentNullException.ThrowIfNull(random);
			_random = random;
		}

		public int RollTwoDice()
		{
			return _random.Next(1, 7) + _random.Next(1, 7);
		}
	}
}

