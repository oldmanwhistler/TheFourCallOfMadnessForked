namespace CallOfMadness;

public static class KillValuation
{
	public const float HumanlikeCorticalImprints = 1f;

	public const float MechanoidAdaptiveData = 4f;

	public const float AnimalAdaptiveData = 3f;

	public const float InsectAdaptiveData = 4f;

	public const float OtherAdaptiveData = 1f;

	public static float BaseCorticalImprints(float bonusPerKill)
	{
		float num = 1f + bonusPerKill;
		if (!(num < 0f))
		{
			return num;
		}
		return 0f;
	}

	public static float ApplyRewardMultiplier(float baseReward, float multiplier)
	{
		if (baseReward <= 0f || multiplier <= 0f)
		{
			return 0f;
		}
		return baseReward * multiplier;
	}

	public static float ApplyResurrectionDamping(float reward, int creditedDeathOrdinal)
	{
		if (reward <= 0f)
		{
			return 0f;
		}
		if (creditedDeathOrdinal <= 1)
		{
			return reward;
		}
		if (creditedDeathOrdinal == 2)
		{
			return reward * 0.1f;
		}
		return 0f;
	}

	public static float AdaptiveDataFor(VictimClass victimClass)
	{
		return victimClass switch
		{
			VictimClass.Mechanoid => 4f, 
			VictimClass.Insect => 4f, 
			VictimClass.Animal => 3f, 
			VictimClass.Other => 1f, 
			_ => 0f, 
		};
	}
}
