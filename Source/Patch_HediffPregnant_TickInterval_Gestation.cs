using HarmonyLib;
using Verse;

namespace CallOfMadness;

[HarmonyPatch(typeof(Hediff_Pregnant), "TickInterval")]
public static class Patch_HediffPregnant_TickInterval_Gestation
{
	public static void Prefix(Hediff_Pregnant __instance, out float __state)
	{
		__state = ((Hediff)__instance).Severity;
	}

	public static void Postfix(Hediff_Pregnant __instance, float __state)
	{
		float num = ((Hediff)__instance).Severity - __state;
		if (num <= 0f)
		{
			return;
		}
		Pawn pawn = ((Hediff)__instance).pawn;
		if (pawn != null)
		{
			PerkAggregates perkAggregates = ImplantTransfer.AggregatesFor(pawn);
			if (perkAggregates != null && !(perkAggregates.GestationSpeedFactor <= 1f))
			{
				((Hediff)__instance).Severity = ((Hediff)__instance).Severity + num * (perkAggregates.GestationSpeedFactor - 1f);
			}
		}
	}
}
