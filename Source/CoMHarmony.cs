using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.AI;

namespace CallOfMadness;

[StaticConstructorOnStartup]
public static class CoMHarmony
{
	public const string HarmonyId = "taokanong.callofmadness";

	static CoMHarmony()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Harmony val = new Harmony("taokanong.callofmadness");
		val.PatchAll(Assembly.GetExecutingAssembly());
		int num = 0;
		foreach (MethodBase patchedMethod in val.GetPatchedMethods())
		{
			_ = patchedMethod;
			num++;
		}
		VerifyTargets();
		CoMLog.Msg("Harmony patches applied to " + num + " method(s).");
	}

	private static void VerifyTargets()
	{
		List<string> list = new List<string>();
		Check(list, "Thing.TakeDamage", AccessTools.Method(typeof(Thing), "TakeDamage", new Type[1] { typeof(DamageInfo) }, (Type[])null));
		Check(list, "Pawn_PathFollower.CostToMoveIntoCell", AccessTools.Method(typeof(Pawn_PathFollower), "CostToMoveIntoCell", new Type[2]
		{
			typeof(Pawn),
			typeof(IntVec3)
		}, (Type[])null));
		Check(list, "Caravan_PathFollower.CostToMove", AccessTools.Method(typeof(Caravan_PathFollower), "CostToMove", new Type[4]
		{
			typeof(Caravan),
			typeof(PlanetTile),
			typeof(PlanetTile),
			typeof(int?)
		}, (Type[])null));
		Check(list, "Pawn_GeneTracker.AffectedByDarkness getter", AccessTools.PropertyGetter(typeof(Pawn_GeneTracker), "AffectedByDarkness"));
		Check(list, "Pawn_HealthTracker.ShouldBeDead", AccessTools.Method(typeof(Pawn_HealthTracker), "ShouldBeDead", (Type[])null, (Type[])null));
		Check(list, "Hediff_Pregnant.TickInterval", AccessTools.Method(typeof(Hediff_Pregnant), "TickInterval", new Type[1] { typeof(int) }, (Type[])null));
		Check(list, "SkillRecord.Interval", AccessTools.Method(typeof(SkillRecord), "Interval", (Type[])null, (Type[])null));
		Check(list, "StatWorker_MarketValue.GetValueUnfinalized", AccessTools.Method(typeof(StatWorker_MarketValue), "GetValueUnfinalized", new Type[2]
		{
			typeof(StatRequest),
			typeof(bool)
		}, (Type[])null));
		Check(list, "PawnGenerator.GeneratePawn(PawnGenerationRequest)", AccessTools.Method(typeof(PawnGenerator), "GeneratePawn", new Type[1] { typeof(PawnGenerationRequest) }, (Type[])null));
		if (AccessTools.Field(typeof(Pawn_HealthTracker), "pawn") == null)
		{
			list.Add("Pawn_HealthTracker.pawn field");
		}
		if (AccessTools.Field(typeof(DamageInfo), "armorPenetrationInt") == null)
		{
			list.Add("DamageInfo.armorPenetrationInt field");
		}
		if (list.Count != 0)
		{
			CoMLog.Error("Could not resolve " + list.Count + " Harmony target(s): " + string.Join(", ", list.ToArray()) + ". The perks that depend on them will silently do nothing. This usually means a RimWorld update changed the signature.");
		}
	}

	private static void Check(List<string> missing, string label, MethodBase resolved)
	{
		if (resolved == null)
		{
			missing.Add(label);
		}
	}
}
