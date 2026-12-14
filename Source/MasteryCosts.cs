namespace CallOfMadness;

public static class MasteryCosts
{
	public static int CostForNextLevel(int costBase, int costPerLevel, int currentLevel)
	{
		if (currentLevel < 0)
		{
			currentLevel = 0;
		}
		long num = costBase + (long)costPerLevel * (long)currentLevel;
		if (num < 0)
		{
			return 0;
		}
		if (num <= 100000)
		{
			return (int)num;
		}
		return 100000;
	}

	public static long TotalCostThroughLevel(int costBase, int costPerLevel, int levels)
	{
		if (levels <= 0)
		{
			return 0L;
		}
		long num = 0L;
		for (int i = 0; i < levels; i++)
		{
			num += CostForNextLevel(costBase, costPerLevel, i);
		}
		return num;
	}

	public static float EffectForLevel(float perLevel, int level)
	{
		if (level > 0)
		{
			return perLevel * (float)level;
		}
		return 0f;
	}

	public static bool CanGainLevel(int currentLevel)
	{
		return currentLevel < 10000;
	}
}
