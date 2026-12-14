using System;
using HarmonyLib;
using Verse;
using Verse.AI;

namespace CallOfMadness;

[HarmonyPatch(typeof(Pawn_PathFollower), "CostToMoveIntoCell", new Type[]
{
	typeof(Pawn),
	typeof(IntVec3)
})]
public static class Patch_PathFollower_CostToMoveIntoCell_SureFooting
{
	public static void Postfix(Pawn pawn, IntVec3 c, ref float __result)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (pawn == null || ((Thing)pawn).Map == null)
		{
			return;
		}
		PerkAggregates perkAggregates = ImplantTransfer.AggregatesFor(pawn);
		if (perkAggregates != null && perkAggregates.IgnoresTerrainPenalty)
		{
			float num = ((c.x != ((Thing)pawn).Position.x && c.z != ((Thing)pawn).Position.z) ? pawn.TicksPerMoveDiagonal : pawn.TicksPerMoveCardinal);
			if (__result > num)
			{
				__result = num;
			}
		}
	}
}
