using HarmonyLib;
using RimWorld;
using Verse;

namespace CallOfMadness;

[HarmonyPatch(typeof(SkillRecord), "Interval")]
public static class Patch_SkillRecord_Interval_PerfectRecall
{
	public static bool Prefix(SkillRecord __instance)
	{
		Pawn pawn = __instance.Pawn;
		if (pawn == null)
		{
			return true;
		}
		PerkAggregates perkAggregates = ImplantTransfer.AggregatesFor(pawn);
		if (perkAggregates != null && perkAggregates.SkillsNeverDecay)
		{
			return false;
		}
		return true;
	}
}
