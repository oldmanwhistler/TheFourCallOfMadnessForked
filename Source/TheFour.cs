namespace CallOfMadness;

public static class TheFour
{
	public const float DisplayScale = 100f;

	public const int CloseRangeSquared = 25;

	public const float BaseDecayPerDay = 0.04f;

	public const float MinimumDecayPerDayDisplay = 0.5f;

	public const float RewardHumanlike = 0.18f;

	public const float RewardAnimal = 0.05f;

	public const float RewardInsect = 0.03f;

	public const float RewardOther = 0.02f;

	public const float RewardMechanoid = 0f;

	public const float EmptyThreshold = 0.0005f;

	public const int EmptyStageIndex = 5;

	public static float DecayPerDay(float basePerDay01, float offsetPerDayDisplay, float factor)
	{
		float num = (basePerDay01 * 100f + offsetPerDayDisplay) * factor;
		if (num < 0.5f)
		{
			num = 0.5f;
		}
		return num / 100f;
	}

	public static float RewardFor(VictimClass victimClass)
	{
		return victimClass switch
		{
			VictimClass.Humanlike => 0.18f, 
			VictimClass.Animal => 0.05f, 
			VictimClass.Insect => 0.03f, 
			VictimClass.Mechanoid => 0f, 
			_ => 0.02f, 
		};
	}

	public static int StageIndexFor(float level01)
	{
		if (level01 >= 0.8f)
		{
			return 0;
		}
		if (level01 >= 0.6f)
		{
			return 1;
		}
		if (level01 >= 0.4f)
		{
			return 2;
		}
		if (level01 >= 0.2f)
		{
			return 3;
		}
		if (level01 > 0.0005f)
		{
			return 4;
		}
		return 5;
	}
}
