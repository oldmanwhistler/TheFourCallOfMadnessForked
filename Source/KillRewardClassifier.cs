using System.Collections.Generic;
using Verse;

namespace CallOfMadness;

public static class KillRewardClassifier
{
	private static readonly Dictionary<string, int> BossOverrides = new Dictionary<string, int>
	{
		{ "Mech_Diabolus", 19 },
		{ "Mech_Warqueen", 24 },
		{ "Mech_Apocriton", 29 }
	};

	public static VictimClass Classify(Pawn victim)
	{
		RaceProperties raceProps = victim.RaceProps;
		if (raceProps == null)
		{
			return VictimClass.Other;
		}
		if (raceProps.IsMechanoid)
		{
			return VictimClass.Mechanoid;
		}
		if (raceProps.Humanlike)
		{
			return VictimClass.Humanlike;
		}
		if (raceProps.Insect)
		{
			return VictimClass.Insect;
		}
		if (raceProps.Animal)
		{
			return VictimClass.Animal;
		}
		return VictimClass.Other;
	}

	public static bool TryGetBossOverride(Pawn victim, out int adaptiveData)
	{
		adaptiveData = 0;
		if (victim == null || ((Thing)victim).def == null)
		{
			return false;
		}
		return BossOverrides.TryGetValue(((Def)((Thing)victim).def).defName, out adaptiveData);
	}

	public static float CombatPowerOf(Pawn victim)
	{
		if (victim == null || victim.kindDef == null)
		{
			return 0f;
		}
		return victim.kindDef.combatPower;
	}
}
