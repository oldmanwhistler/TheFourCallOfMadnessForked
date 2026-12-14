using System.Collections.Generic;
using Verse;

namespace CallOfMadness;

public static class RareImplantLoot
{
	public const float BaseChance = 0.002f;

	public static float ChanceOverride = -1f;

	public static float CurrentChance
	{
		get
		{
			if (!(ChanceOverride >= 0f))
			{
				return 0.002f;
			}
			return ChanceOverride;
		}
	}

	public static void TryAddImplant(List<Thing> outThings)
	{
		if (Rand.Chance(CurrentChance))
		{
			outThings.Add(ThingMaker.MakeThing(CoM_ThingDefOf.CoM_FourfoldCorticalImplant, (ThingDef)null));
			CoMLog.Msg("Rare loot roll succeeded: a fourfold cortical implant was generated.");
		}
	}
}
