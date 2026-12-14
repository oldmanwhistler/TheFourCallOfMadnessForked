using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace CallOfMadness;

[HarmonyPatch(typeof(Pawn_HealthTracker), "ShouldBeDead")]
public static class Patch_HealthTracker_ShouldBeDead_Immortality
{
	public static void Postfix(Pawn ___pawn, ref bool __result)
	{
		if (__result && ___pawn != null && HasPersistence(___pawn) && !CoreIsGone(___pawn))
		{
			__result = false;
			BeginReconstituting(___pawn);
		}
	}

	private static bool HasPersistence(Pawn pawn)
	{
		if (pawn.health != null && pawn.health.hediffSet != null)
		{
			return pawn.health.hediffSet.HasHediff(CoM_HediffDefOf.CoM_Immortal, false);
		}
		return false;
	}

	private static bool CoreIsGone(Pawn pawn)
	{
		BodyPartRecord val = ((pawn.RaceProps != null && pawn.RaceProps.body != null) ? pawn.RaceProps.body.corePart : null);
		if (val == null)
		{
			return false;
		}
		if (pawn.health.hediffSet.PartIsMissing(val))
		{
			return true;
		}
		return PawnCapacityUtility.CalculatePartEfficiency(pawn.health.hediffSet, val, false, (List<CapacityImpactor>)null) <= 0.0001f;
	}

	private static void BeginReconstituting(Pawn pawn)
	{
		if (!pawn.health.hediffSet.HasHediff(CoM_HediffDefOf.CoM_Reconstituting, false))
		{
			pawn.health.AddHediff(CoM_HediffDefOf.CoM_Reconstituting, (BodyPartRecord)null, (Nullable)null, (DamageResult)null);
			CoMLog.Msg(((Entity)pawn).LabelShort + " should have died; the four refused and began reconstituting. Thirteen hours.");
		}
	}
}
