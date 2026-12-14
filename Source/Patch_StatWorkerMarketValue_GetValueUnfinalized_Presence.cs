using HarmonyLib;
using RimWorld;
using Verse;

namespace CallOfMadness;

[HarmonyPatch(typeof(StatWorker_MarketValue), "GetValueUnfinalized")]
public static class Patch_StatWorkerMarketValue_GetValueUnfinalized_Presence
{
	public static void Postfix(StatRequest req, ref float __result)
	{
		if (__result <= 0f || !req.HasThing)
		{
			return;
		}
		Thing thing = req.Thing;
		Pawn val = (Pawn)(object)((thing is Pawn) ? thing : null);
		if (val != null)
		{
			PerkAggregates perkAggregates = ImplantTransfer.AggregatesFor(val);
			if (perkAggregates != null && perkAggregates.MarketValueFactor < 1f)
			{
				__result *= perkAggregates.MarketValueFactor;
			}
		}
	}
}
