using System.Collections.Generic;
using Verse;

namespace CallOfMadness;

public static class HediffPurge
{
	public static bool IsClearable(Hediff hediff)
	{
		if (hediff == null || hediff.def == null || !hediff.def.isBad)
		{
			return false;
		}
		if (hediff is Hediff_Injury || hediff is Hediff_MissingPart || hediff is Hediff_AddedPart)
		{
			return false;
		}
		if (hediff.def != CoM_HediffDefOf.CoM_FourfoldCorticalImplant)
		{
			return hediff.def != CoM_HediffDefOf.CoM_Reconstituting;
		}
		return false;
	}

	public static int CountClearable(Pawn pawn)
	{
		if (pawn == null || pawn.health == null || pawn.health.hediffSet == null)
		{
			return 0;
		}
		int num = 0;
		List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
		for (int i = 0; i < hediffs.Count; i++)
		{
			if (IsClearable(hediffs[i]))
			{
				num++;
			}
		}
		return num;
	}

	public static int Clear(Pawn pawn)
	{
		if (pawn == null || pawn.health == null || pawn.health.hediffSet == null)
		{
			return 0;
		}
		List<Hediff> list = new List<Hediff>();
		List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
		for (int i = 0; i < hediffs.Count; i++)
		{
			if (IsClearable(hediffs[i]))
			{
				list.Add(hediffs[i]);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			pawn.health.RemoveHediff(list[j]);
		}
		return list.Count;
	}
}
