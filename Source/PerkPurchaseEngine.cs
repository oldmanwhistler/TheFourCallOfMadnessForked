using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace CallOfMadness;

public static class PerkPurchaseEngine
{
	public static void CostFor(CallOfMadnessPerkDef perk, ImplantCurrency payWith, out int ci, out int ad)
	{
		ci = 0;
		ad = 0;
		switch (perk.costMode)
		{
		case PerkCostMode.CIOnly:
			ci = perk.costCI;
			break;
		case PerkCostMode.ADOnly:
			ad = perk.costAD;
			break;
		case PerkCostMode.Either:
			if (payWith == ImplantCurrency.CorticalImprints)
			{
				ci = perk.costCI;
			}
			else
			{
				ad = perk.costAD;
			}
			break;
		case PerkCostMode.Hybrid:
			ci = perk.costCI;
			ad = perk.costAD;
			break;
		}
	}

	public static bool PawnCanTransact(Pawn pawn, out string why)
	{
		PerkBlockReason reason;
		return PawnCanTransact(pawn, out why, out reason);
	}

	public static bool PawnCanTransact(Pawn pawn, out string why, out PerkBlockReason reason)
	{
		why = null;
		reason = PerkBlockReason.PawnUnavailable;
		if (pawn == null)
		{
			why = "No pawn.";
			return false;
		}
		if (pawn.Dead)
		{
			why = "The host is dead.";
			return false;
		}
		if (pawn.Downed)
		{
			why = "The host is downed.";
			return false;
		}
		if (!RestUtility.Awake(pawn))
		{
			why = "The host is unconscious.";
			return false;
		}
		if (pawn.InMentalState)
		{
			why = "The host is in a mental break.";
			return false;
		}
		if (pawn.Drafted)
		{
			why = "The host is drafted.";
			return false;
		}
		if (pawn.mindState != null)
		{
			int num = CombatLock.RemainingTicks(Find.TickManager.TicksGame, pawn.mindState.lastAttackTargetTick, pawn.mindState.lastHarmTick);
			if (num > 0)
			{
				why = "Host in combat (" + GenTicks.ToStringSecondsFromTicks(num) + ")";
				reason = PerkBlockReason.CombatLock;
				return false;
			}
		}
		return true;
	}

	public static PerkPurchaseCheck CanPurchase(Pawn pawn, HediffComp_FourfoldImplant comp, CallOfMadnessPerkDef perk, ImplantCurrency payWith)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (comp == null || perk == null)
		{
			return PerkPurchaseCheck.Blocked(PerkBlockReason.NoImplant, null);
		}
		FourfoldImplantState state = comp.State;
		if (!perk.isService && state.FindPerkRecord(((Def)perk).defName) != null)
		{
			return PerkPurchaseCheck.Blocked(PerkBlockReason.AlreadyOwned, null);
		}
		if (perk.isService && !ServiceWouldDoSomething(pawn, state, perk, out var why))
		{
			return PerkPurchaseCheck.Blocked(PerkBlockReason.ServiceHasNoEffect, why);
		}
		if (perk.requiresSettingTheFour && !CallOfMadnessMod.TheFourEnabled)
		{
			return PerkPurchaseCheck.Blocked(PerkBlockReason.TheFourDisabled, null);
		}
		if (perk.prerequisites != null)
		{
			for (int i = 0; i < perk.prerequisites.Count; i++)
			{
				CallOfMadnessPerkDef callOfMadnessPerkDef = perk.prerequisites[i];
				if (callOfMadnessPerkDef != null && state.FindPerkRecord(((Def)callOfMadnessPerkDef).defName) == null)
				{
					return PerkPurchaseCheck.Blocked(PerkBlockReason.MissingPrerequisite, TaggedString.op_Implicit(((Def)callOfMadnessPerkDef).LabelCap));
				}
			}
		}
		if (!PawnCanTransact(pawn, out var why2, out var reason))
		{
			return PerkPurchaseCheck.Blocked(reason, why2);
		}
		if (!ModsConfig.AnomalyActive && (perk.regeneration > 0f || perk.regenerationPerLevel > 0f))
		{
			return PerkPurchaseCheck.Blocked(PerkBlockReason.RequiresAnomaly, null);
		}
		if (perk.grantsTrait != null && !IsInherentFor(pawn, perk))
		{
			TraitDef val = FindConflictingTrait(pawn, perk.grantsTrait, perk.grantsTraitDegree);
			if (val != null)
			{
				return PerkPurchaseCheck.Blocked(PerkBlockReason.ConflictingTrait, TaggedString.op_Implicit(((Def)val).LabelCap));
			}
		}
		CostFor(perk, payWith, out var ci, out var ad);
		if (IsInherentFor(pawn, perk))
		{
			ci = 0;
			ad = 0;
		}
		if (ci > 0)
		{
			if (state.corticalImprints < ci)
			{
				return PerkPurchaseCheck.Blocked(PerkBlockReason.InsufficientCI, state.corticalImprints + " of " + ci);
			}
			if (state.ciCapacity < ci)
			{
				return PerkPurchaseCheck.Blocked(PerkBlockReason.ArchiveCapacityCI, "capacity " + state.ciCapacity + ", cost " + ci);
			}
		}
		if (ad > 0)
		{
			if (state.adaptiveData < ad)
			{
				return PerkPurchaseCheck.Blocked(PerkBlockReason.InsufficientAD, state.adaptiveData + " of " + ad);
			}
			if (state.adCapacity < ad)
			{
				return PerkPurchaseCheck.Blocked(PerkBlockReason.ArchiveCapacityAD, "capacity " + state.adCapacity + ", cost " + ad);
			}
		}
		return PerkPurchaseCheck.Ok();
	}

	public static bool TryPurchase(Pawn pawn, HediffComp_FourfoldImplant comp, CallOfMadnessPerkDef perk, ImplantCurrency payWith)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		PerkPurchaseCheck perkPurchaseCheck = CanPurchase(pawn, comp, perk, payWith);
		if (!perkPurchaseCheck.allowed)
		{
			Messages.Message(perkPurchaseCheck.Message, LookTargets.op_Implicit((Thing)(object)pawn), MessageTypeDefOf.RejectInput, false);
			return false;
		}
		CostFor(perk, payWith, out var ci, out var ad);
		bool flag = IsInherentFor(pawn, perk);
		if (flag)
		{
			ci = 0;
			ad = 0;
		}
		FourfoldImplantState state = comp.State;
		state.Spend(ci, ad);
		if (perk.isService)
		{
			ExecuteService(pawn, comp, perk);
			comp.InvalidateAggregates();
			return true;
		}
		if (perk.grantsTrait != null && !flag)
		{
			Trait val = FindReplaceableTrait(pawn, perk.grantsTrait, perk.grantsTraitDegree);
			if (val != null)
			{
				state.MarkTraitReplaced(((Def)perk.grantsTrait).defName, val.Degree);
				pawn.story.traits.RemoveTrait(val, false);
			}
			pawn.story.traits.GainTrait(new Trait(perk.grantsTrait, perk.grantsTraitDegree, false), false);
			state.MarkTraitGranted(((Def)perk.grantsTrait).defName);
		}
		if (perk.grantsHediff != null && !pawn.health.hediffSet.HasHediff(perk.grantsHediff, false))
		{
			pawn.health.AddHediff(perk.grantsHediff, (BodyPartRecord)null, (Nullable)null, (DamageResult)null);
		}
		state.purchasedPerks.Add(new PerkPurchaseRecord
		{
			perkDefName = ((Def)perk).defName,
			paidCI = ci,
			paidAD = ad,
			grantedTrait = (perk.grantsTrait != null && !flag),
			inherent = flag
		});
		ApplyDerivedState(state);
		comp.InvalidateAggregates();
		CoMLog.Msg(((Entity)pawn).LabelShort + " purchased " + ((Def)perk).defName + " for " + ci + " CI / " + ad + " AD.");
		return true;
	}

	private static bool ServiceWouldDoSomething(Pawn pawn, FourfoldImplantState state, CallOfMadnessPerkDef service, out string why)
	{
		why = null;
		if (service.serviceTheFourGain > 0f)
		{
			if (!CallOfMadnessMod.TheFourEnabled)
			{
				why = "The Four is disabled in mod settings, so there is nothing to offer to.";
				return false;
			}
			if (state.theFourLevel >= 0.9999f)
			{
				why = "The four are already sated.";
				return false;
			}
		}
		if (service.serviceClearsBadHediffs && HediffPurge.CountClearable(pawn) == 0)
		{
			why = "The host has nothing the implant would call an illness.";
			return false;
		}
		return true;
	}

	private static void ExecuteService(Pawn pawn, HediffComp_FourfoldImplant comp, CallOfMadnessPerkDef service)
	{
		FourfoldImplantState state = comp.State;
		if (service.serviceGrantCI > 0 || service.serviceGrantAD > 0)
		{
			state.RefundIgnoringCapacity(service.serviceGrantCI, service.serviceGrantAD);
		}
		if (service.serviceTheFourGain > 0f)
		{
			state.theFourLevel = Mathf.Clamp01(state.theFourLevel + service.serviceTheFourGain / 100f);
		}
		int num = 0;
		if (service.serviceClearsBadHediffs)
		{
			num = HediffPurge.Clear(pawn);
		}
		if (service.serviceThought != null && pawn.needs != null && pawn.needs.mood != null && pawn.needs.mood.thoughts != null && pawn.needs.mood.thoughts.memories != null)
		{
			pawn.needs.mood.thoughts.memories.TryGainMemory(service.serviceThought, (Pawn)null, (Precept)null);
		}
		CoMLog.Msg(((Entity)pawn).LabelShort + " used " + ((Def)service).defName + ((num > 0) ? (" and lost " + num + " hediff(s)") : "") + ".");
	}

	public static void ReconcileMissingPerks(FourfoldImplantState state)
	{
		if (state == null || state.purchasedPerks.Count == 0)
		{
			return;
		}
		for (int num = state.purchasedPerks.Count - 1; num >= 0; num--)
		{
			PerkPurchaseRecord perkPurchaseRecord = state.purchasedPerks[num];
			if (DefDatabase<CallOfMadnessPerkDef>.GetNamedSilentFail(perkPurchaseRecord.perkDefName) == null)
			{
				state.RefundIgnoringCapacity(perkPurchaseRecord.paidCI, perkPurchaseRecord.paidAD);
				state.purchasedPerks.RemoveAt(num);
				CoMLog.Warn("Perk " + perkPurchaseRecord.perkDefName + " no longer exists; refunded its recorded " + perkPurchaseRecord.paidCI + " CI / " + perkPurchaseRecord.paidAD + " AD and dropped the record.");
			}
		}
	}

	public static bool IsInherentFor(Pawn pawn, CallOfMadnessPerkDef perk)
	{
		if (perk == null || perk.grantsTrait == null || pawn == null || pawn.story == null || pawn.story.traits == null)
		{
			return false;
		}
		return pawn.story.traits.HasTrait(perk.grantsTrait, perk.grantsTraitDegree);
	}

	public static TraitDef FindConflictingTrait(Pawn pawn, TraitDef granting)
	{
		return FindConflictingTrait(pawn, granting, 0);
	}

	public static TraitDef FindConflictingTrait(Pawn pawn, TraitDef granting, int grantingDegree)
	{
		if (pawn == null || pawn.story == null || pawn.story.traits == null || granting == null)
		{
			return null;
		}
		List<Trait> allTraits = pawn.story.traits.allTraits;
		for (int i = 0; i < allTraits.Count; i++)
		{
			TraitDef def = allTraits[i].def;
			if (def != null && def != granting)
			{
				if (granting.conflictingTraits != null && granting.conflictingTraits.Contains(def))
				{
					return def;
				}
				if (def.conflictingTraits != null && def.conflictingTraits.Contains(granting))
				{
					return def;
				}
				if (SharesExclusionTag(granting, def))
				{
					return def;
				}
			}
		}
		return null;
	}

	public static Trait FindReplaceableTrait(Pawn pawn, TraitDef granting, int grantingDegree)
	{
		if (pawn == null || pawn.story == null || pawn.story.traits == null || granting == null)
		{
			return null;
		}
		List<Trait> allTraits = pawn.story.traits.allTraits;
		for (int i = 0; i < allTraits.Count; i++)
		{
			if (allTraits[i].def == granting && allTraits[i].Degree != grantingDegree)
			{
				return allTraits[i];
			}
		}
		return null;
	}

	private static bool SharesExclusionTag(TraitDef a, TraitDef b)
	{
		if (a.exclusionTags == null || b.exclusionTags == null)
		{
			return false;
		}
		for (int i = 0; i < a.exclusionTags.Count; i++)
		{
			if (b.exclusionTags.Contains(a.exclusionTags[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static PerkPurchaseCheck CanPurchaseMasteryLevel(Pawn pawn, HediffComp_FourfoldImplant comp, CallOfMadnessPerkDef mastery)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (comp == null || mastery == null || !mastery.repeatable)
		{
			return PerkPurchaseCheck.Blocked(PerkBlockReason.NoImplant, null);
		}
		FourfoldImplantState state = comp.State;
		if (mastery.prerequisites != null)
		{
			for (int i = 0; i < mastery.prerequisites.Count; i++)
			{
				CallOfMadnessPerkDef callOfMadnessPerkDef = mastery.prerequisites[i];
				if (callOfMadnessPerkDef != null && state.FindPerkRecord(((Def)callOfMadnessPerkDef).defName) == null)
				{
					return PerkPurchaseCheck.Blocked(PerkBlockReason.MissingPrerequisite, TaggedString.op_Implicit(((Def)callOfMadnessPerkDef).LabelCap));
				}
			}
		}
		if (mastery.requiresSettingTheFour && !CallOfMadnessMod.TheFourEnabled)
		{
			return PerkPurchaseCheck.Blocked(PerkBlockReason.TheFourDisabled, null);
		}
		int currentLevel = state.MasteryLevel(((Def)mastery).defName);
		if (!MasteryCosts.CanGainLevel(currentLevel))
		{
			return PerkPurchaseCheck.Blocked(PerkBlockReason.MasteryGuard, null);
		}
		if (!PawnCanTransact(pawn, out var why, out var reason))
		{
			return PerkPurchaseCheck.Blocked(reason, why);
		}
		int num = MasteryCosts.CostForNextLevel(mastery.costBase, mastery.costPerLevel, currentLevel);
		bool flag = mastery.costMode == PerkCostMode.ADOnly;
		int num2 = (flag ? state.adaptiveData : state.corticalImprints);
		if (num2 < num)
		{
			return PerkPurchaseCheck.Blocked(flag ? PerkBlockReason.InsufficientAD : PerkBlockReason.InsufficientCI, num2 + " of " + num);
		}
		return PerkPurchaseCheck.Ok();
	}

	public static bool TryPurchaseMasteryLevel(Pawn pawn, HediffComp_FourfoldImplant comp, CallOfMadnessPerkDef mastery)
	{
		PerkPurchaseCheck perkPurchaseCheck = CanPurchaseMasteryLevel(pawn, comp, mastery);
		if (!perkPurchaseCheck.allowed)
		{
			Messages.Message(perkPurchaseCheck.Message, LookTargets.op_Implicit((Thing)(object)pawn), MessageTypeDefOf.RejectInput, false);
			return false;
		}
		FourfoldImplantState state = comp.State;
		int currentLevel = state.MasteryLevel(((Def)mastery).defName);
		int num = MasteryCosts.CostForNextLevel(mastery.costBase, mastery.costPerLevel, currentLevel);
		bool flag = mastery.costMode == PerkCostMode.ADOnly;
		state.Spend((!flag) ? num : 0, flag ? num : 0);
		MasteryRecord masteryRecord = state.FindMasteryRecord(((Def)mastery).defName);
		if (masteryRecord == null)
		{
			masteryRecord = new MasteryRecord();
			masteryRecord.masteryDefName = ((Def)mastery).defName;
			state.masteryRecords.Add(masteryRecord);
		}
		masteryRecord.level++;
		if (flag)
		{
			masteryRecord.cumulativePaidAD += num;
		}
		else
		{
			masteryRecord.cumulativePaidCI += num;
		}
		ApplyDerivedState(state);
		comp.InvalidateAggregates();
		CoMLog.Msg(((Entity)pawn).LabelShort + " raised " + ((Def)mastery).defName + " to level " + masteryRecord.level + " for " + num + (flag ? " AD." : " CI."));
		return true;
	}

	public static void ApplyDerivedState(FourfoldImplantState state)
	{
		if (state == null)
		{
			return;
		}
		int num = 3;
		int num2 = 24;
		for (int i = 0; i < state.purchasedPerks.Count; i++)
		{
			CallOfMadnessPerkDef namedSilentFail = DefDatabase<CallOfMadnessPerkDef>.GetNamedSilentFail(state.purchasedPerks[i].perkDefName);
			if (namedSilentFail != null)
			{
				if (namedSilentFail.archiveCiCapacity > num)
				{
					num = namedSilentFail.archiveCiCapacity;
				}
				if (namedSilentFail.archiveAdCapacity > num2)
				{
					num2 = namedSilentFail.archiveAdCapacity;
				}
			}
		}
		state.SetCapacity(num, num2);
		float num3 = 0f;
		for (int j = 0; j < state.masteryRecords.Count; j++)
		{
			MasteryRecord masteryRecord = state.masteryRecords[j];
			CallOfMadnessPerkDef namedSilentFail2 = DefDatabase<CallOfMadnessPerkDef>.GetNamedSilentFail(masteryRecord.masteryDefName);
			if (namedSilentFail2 != null && !(namedSilentFail2.ciBonusPerKillPerLevel <= 0f))
			{
				num3 += MasteryCosts.EffectForLevel(namedSilentFail2.ciBonusPerKillPerLevel, masteryRecord.level);
			}
		}
		state.ciBonusPerKill = num3;
	}

	public static List<CallOfMadnessPerkDef> AllPerks()
	{
		return DefDatabase<CallOfMadnessPerkDef>.AllDefsListForReading;
	}
}
