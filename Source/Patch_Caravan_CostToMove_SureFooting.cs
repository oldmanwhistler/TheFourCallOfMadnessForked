using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace CallOfMadness;

[HarmonyPatch(typeof(Caravan_PathFollower), "CostToMove", new Type[]
{
	typeof(Caravan),
	typeof(PlanetTile),
	typeof(PlanetTile),
	typeof(int?)
})]
public static class Patch_Caravan_CostToMove_SureFooting
{
	public static void Postfix(Caravan caravan, PlanetTile end, int? ticksAbs, ref int __result)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (caravan != null && __result > 1 && AnyMemberIgnoresTerrain(caravan))
		{
			float num = WorldPathGrid.CalculatedMovementDifficultyAt(end, false, ticksAbs, (StringBuilder)null);
			if (num > 1f)
			{
				__result = Mathf.Max(1, Mathf.RoundToInt((float)__result / num));
			}
		}
	}

	private static bool AnyMemberIgnoresTerrain(Caravan caravan)
	{
		List<Pawn> pawnsListForReading = caravan.PawnsListForReading;
		for (int i = 0; i < pawnsListForReading.Count; i++)
		{
			PerkAggregates perkAggregates = ImplantTransfer.AggregatesFor(pawnsListForReading[i]);
			if (perkAggregates != null && perkAggregates.IgnoresTerrainPenalty)
			{
				return true;
			}
		}
		return false;
	}
}
