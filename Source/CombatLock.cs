namespace CallOfMadness;

public static class CombatLock
{
	public static bool IsLocked(int nowTick, int lastAttackTick, int lastHarmTick)
	{
		return RemainingTicks(nowTick, lastAttackTick, lastHarmTick) > 0;
	}

	public static int RemainingTicks(int nowTick, int lastAttackTick, int lastHarmTick)
	{
		int num = ((lastAttackTick > lastHarmTick) ? lastAttackTick : lastHarmTick);
		if (num <= 0)
		{
			return 0;
		}
		int num2 = nowTick - num;
		if (num2 < 0 || num2 >= 600)
		{
			return 0;
		}
		return 600 - num2;
	}
}
