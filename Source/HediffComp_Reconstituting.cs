using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace CallOfMadness;

public class HediffComp_Reconstituting : HediffComp
{
	private const float FoodCostOnCompletion = 0.8f;

	private const int HoldIntervalTicks = 60;

	private int ticksSinceHold;

	private int ticksRemaining = -1;

	private bool finishQueued;

	private float heldFoodLevel = -1f;

	private const float FoodFloorAfterCharge = 0.05f;

	public HediffCompProperties_Reconstituting Props => (HediffCompProperties_Reconstituting)(object)base.props;

	public override string CompTipStringExtra
	{
		get
		{
			if (ticksRemaining <= 0)
			{
				return "Reconstituting: rebuilding";
			}
			return "Reconstituting: " + GenDate.ToStringTicksToPeriod(ticksRemaining, true, false, true, true, false) + " remaining";
		}
	}

	public override void CompPostTick(ref float severityAdjustment)
	{
		((HediffComp)this).CompPostTick(ref severityAdjustment);
		Pawn pawn = ((HediffComp)this).Pawn;
		if (pawn == null || pawn.Dead || pawn.health == null || pawn.health.hediffSet == null)
		{
			return;
		}
		if (ticksRemaining < 0)
		{
			ticksRemaining = Props.durationTicks;
		}
		if (ticksRemaining > 0)
		{
			ticksRemaining--;
			if (ticksRemaining == 0)
			{
				RequestFinish(pawn);
			}
		}
		if (++ticksSinceHold >= 60)
		{
			ticksSinceHold = 0;
			HoldMetabolism(pawn);
		}
	}

	private void RequestFinish(Pawn pawn)
	{
		if (!finishQueued)
		{
			finishQueued = true;
			GameComponent_CallOfMadness current = GameComponent_CallOfMadness.Current;
			if (current == null)
			{
				FinishReconstitution(pawn);
			}
			else
			{
				current.QueueReconstitutionFinish(pawn);
			}
		}
	}

	private void HoldMetabolism(Pawn pawn)
	{
		Need_Food val = ((pawn.needs != null) ? pawn.needs.food : null);
		if (val != null)
		{
			if (heldFoodLevel < 0f)
			{
				heldFoodLevel = ((Need)val).CurLevel;
			}
			else if (((Need)val).CurLevel < heldFoodLevel)
			{
				((Need)val).CurLevel = heldFoodLevel;
			}
		}
		Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Malnutrition, false);
		if (firstHediffOfDef != null)
		{
			pawn.health.RemoveHediff(firstHediffOfDef);
		}
	}

	public override void CompExposeData()
	{
		((HediffComp)this).CompExposeData();
		Scribe_Values.Look<float>(ref heldFoodLevel, "heldFoodLevel", -1f, false);
		Scribe_Values.Look<int>(ref ticksRemaining, "ticksRemaining", -1, false);
		Scribe_Values.Look<bool>(ref finishQueued, "finishQueued", false, false);
	}

	public static void FinishReconstitution(Pawn pawn)
	{
		if (pawn != null && !pawn.Dead && pawn.health != null && pawn.health.hediffSet != null)
		{
			int num = RestoreMissingParts(pawn);
			int num2 = HediffPurge.Clear(pawn);
			bool flag = ClearBloodLoss(pawn);
			bool flag2 = ChargeFoodCost(pawn);
			bool flag3 = ConsumeTriggeredPerks(pawn);
			if (num > 0)
			{
				pawn.Drawer.renderer.SetAllGraphicsDirty();
				PortraitsCache.SetDirty(pawn);
				GlobalTextureAtlasManager.TryMarkPawnFrameSetDirty(pawn);
			}
			Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(CoM_HediffDefOf.CoM_Reconstituting, false);
			if (firstHediffOfDef != null)
			{
				pawn.health.RemoveHediff(firstHediffOfDef);
			}
			CoMLog.Msg(((Entity)pawn).LabelShort + " finished reconstituting" + ((num > 0) ? ("; rebuilt " + num + " destroyed body part(s)") : "") + ((num2 > 0) ? ("; cleared " + num2 + " disease(s)") : "") + (flag ? "; replaced the blood it had lost" : "") + (flag2 ? "; it cost most of what the body had left" : "") + (flag3 ? ". The persistence is spent and must be bought again." : "."));
			if (!flag3)
			{
				HediffComp_FourfoldImplant hediffComp_FourfoldImplant = ImplantTransfer.FindImplantComp(pawn);
				CoMLog.Error("Reconstitution finished for " + ((Entity)pawn).LabelShort + " WITHOUT consuming a triggered perk. implant=" + ((hediffComp_FourfoldImplant == null) ? "NOT FOUND" : "found") + ", records=" + ((hediffComp_FourfoldImplant == null) ? "n/a" : hediffComp_FourfoldImplant.State.purchasedPerks.Count.ToString()) + ". Fourfold Persistence should have been spent here.");
			}
		}
	}

	private static bool ConsumeTriggeredPerks(Pawn pawn)
	{
		HediffComp_FourfoldImplant hediffComp_FourfoldImplant = ImplantTransfer.FindImplantComp(pawn);
		if (hediffComp_FourfoldImplant == null)
		{
			return false;
		}
		FourfoldImplantState state = hediffComp_FourfoldImplant.State;
		bool flag = false;
		for (int num = state.purchasedPerks.Count - 1; num >= 0; num--)
		{
			CallOfMadnessPerkDef namedSilentFail = DefDatabase<CallOfMadnessPerkDef>.GetNamedSilentFail(state.purchasedPerks[num].perkDefName);
			if (namedSilentFail != null && namedSilentFail.consumedOnTrigger)
			{
				if (namedSilentFail.grantsHediff != null && pawn.health != null && pawn.health.hediffSet != null)
				{
					Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(namedSilentFail.grantsHediff, false);
					if (firstHediffOfDef != null)
					{
						pawn.health.RemoveHediff(firstHediffOfDef);
					}
				}
				state.purchasedPerks.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			PerkPurchaseEngine.ApplyDerivedState(state);
			hediffComp_FourfoldImplant.InvalidateAggregates();
		}
		return flag;
	}

	private static bool ClearBloodLoss(Pawn pawn)
	{
		Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss, false);
		if (firstHediffOfDef == null)
		{
			return false;
		}
		pawn.health.RemoveHediff(firstHediffOfDef);
		return true;
	}

	private static bool ChargeFoodCost(Pawn pawn)
	{
		Need_Food val = ((pawn.needs != null) ? pawn.needs.food : null);
		if (val == null)
		{
			return false;
		}
		float curLevel = ((Need)val).CurLevel;
		float num = Mathf.Min(curLevel, 0.05f);
		((Need)val).CurLevel = Mathf.Max(num, curLevel - 0.8f);
		return curLevel - ((Need)val).CurLevel > 0.01f;
	}

	private static int RestoreMissingParts(Pawn pawn)
	{
		List<BodyPartRecord> list = new List<BodyPartRecord>();
		List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
		for (int i = 0; i < hediffs.Count; i++)
		{
			Hediff val = hediffs[i];
			Hediff_MissingPart val2 = (Hediff_MissingPart)(object)((val is Hediff_MissingPart) ? val : null);
			if (val2 != null && ((Hediff)val2).Part != null)
			{
				list.Add(((Hediff)val2).Part);
			}
		}
		int num = 0;
		for (int j = 0; j < list.Count; j++)
		{
			if (pawn.health.hediffSet.PartIsMissing(list[j]))
			{
				pawn.health.RestorePart(list[j], (Hediff)null, false);
				num++;
			}
		}
		if (num > 0)
		{
			pawn.health.CheckForStateChange((Nullable)null, (Hediff)null);
		}
		return num;
	}
}
