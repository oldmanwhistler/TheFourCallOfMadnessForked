using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace CallOfMadness;

[HarmonyPatch]
public static class Patch_GeneTracker_AffectedByDarkness_DarkSight
{
	private static MethodBase TargetMethod()
	{
		return AccessTools.PropertyGetter(typeof(Pawn_GeneTracker), "AffectedByDarkness");
	}

	public static void Postfix(Pawn_GeneTracker __instance, ref bool __result)
	{
		if (!__result)
		{
			return;
		}
		Pawn pawn = __instance.pawn;
		if (pawn != null)
		{
			PerkAggregates perkAggregates = ImplantTransfer.AggregatesFor(pawn);
			if (perkAggregates != null && perkAggregates.IgnoresDarkness)
			{
				__result = false;
			}
		}
	}
}
