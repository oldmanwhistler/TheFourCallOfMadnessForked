using HarmonyLib;
using RimWorld;
using Verse;

namespace CallOfMadness;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
public static class Patch_GeneTracker_AffectedByDarkness_DarkSight
{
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
