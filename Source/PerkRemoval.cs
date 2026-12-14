using System;
using RimWorld;
using Verse;

namespace CallOfMadness;

public static class PerkRemoval
{
	public const string RemovableLane = "Special";

	public static bool IsRemovable(CallOfMadnessPerkDef perk)
	{
		if (perk != null && !perk.isService && !perk.repeatable)
		{
			return perk.lane == "Special";
		}
		return false;
	}

	public static bool CanRemove(Pawn pawn, HediffComp_FourfoldImplant comp, CallOfMadnessPerkDef perk, out int fee, out ImplantCurrency currency, out string why)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		fee = 0;
		currency = ImplantCurrency.CorticalImprints;
		why = null;
		if (comp == null || perk == null)
		{
			why = "No implant.";
			return false;
		}
		if (!IsRemovable(perk))
		{
			why = "Only special perks can be removed.";
			return false;
		}
		FourfoldImplantState state = comp.State;
		PerkPurchaseRecord perkPurchaseRecord = state.FindPerkRecord(((Def)perk).defName);
		if (perkPurchaseRecord == null)
		{
			why = "Not installed.";
			return false;
		}
		if (perkPurchaseRecord.inherent)
		{
			why = "The host had this before the implant. There is nothing to remove.";
			return false;
		}
		if (!PerkPurchaseEngine.PawnCanTransact(pawn, out why))
		{
			return false;
		}
		CallOfMadnessPerkDef callOfMadnessPerkDef = FindOwnedDependent(state, perk);
		if (callOfMadnessPerkDef != null)
		{
			why = TaggedString.op_Implicit(((Def)callOfMadnessPerkDef).LabelCap + " requires this and is still installed.");
			return false;
		}
		currency = ((perkPurchaseRecord.paidCI <= 0) ? ImplantCurrency.AdaptiveData : ImplantCurrency.CorticalImprints);
		fee = FeeFor(perkPurchaseRecord, currency);
		int num = ((currency == ImplantCurrency.CorticalImprints) ? state.corticalImprints : state.adaptiveData);
		if (num < fee)
		{
			why = "Removal costs " + fee + ((currency == ImplantCurrency.CorticalImprints) ? " CI" : " AD") + "; the host has " + num + ".";
			return false;
		}
		return true;
	}

	public static int FeeFor(PerkPurchaseRecord record, ImplantCurrency currency)
	{
		int num = ((currency == ImplantCurrency.CorticalImprints) ? record.paidCI : record.paidAD);
		if (num <= 0)
		{
			return 0;
		}
		int num2 = (int)Math.Ceiling((double)num * 0.5);
		if (num2 >= 1)
		{
			return num2;
		}
		return 1;
	}

	public static bool TryRemove(Pawn pawn, HediffComp_FourfoldImplant comp, CallOfMadnessPerkDef perk)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (!CanRemove(pawn, comp, perk, out var fee, out var currency, out var why))
		{
			Messages.Message(why, LookTargets.op_Implicit((Thing)(object)pawn), MessageTypeDefOf.RejectInput, false);
			return false;
		}
		FourfoldImplantState state = comp.State;
		PerkPurchaseRecord perkPurchaseRecord = state.FindPerkRecord(((Def)perk).defName);
		state.Spend((currency == ImplantCurrency.CorticalImprints) ? fee : 0, (currency == ImplantCurrency.AdaptiveData) ? fee : 0);
		StripGrants(pawn, state, perk, perkPurchaseRecord);
		state.purchasedPerks.Remove(perkPurchaseRecord);
		PerkPurchaseEngine.ApplyDerivedState(state);
		comp.InvalidateAggregates();
		CoMLog.Msg(((Entity)pawn).LabelShort + " had " + ((Def)perk).defName + " removed for " + fee + ((currency == ImplantCurrency.CorticalImprints) ? " CI." : " AD."));
		Messages.Message(TaggedString.op_Implicit(((Def)perk).LabelCap + " removed."), LookTargets.op_Implicit((Thing)(object)pawn), MessageTypeDefOf.NeutralEvent, false);
		return true;
	}

	private static void StripGrants(Pawn pawn, FourfoldImplantState state, CallOfMadnessPerkDef perk, PerkPurchaseRecord record)
	{
		if (record.grantedTrait && perk.grantsTrait != null && pawn.story != null && pawn.story.traits != null)
		{
			Trait trait = pawn.story.traits.GetTrait(perk.grantsTrait);
			if (trait != null)
			{
				pawn.story.traits.RemoveTrait(trait, false);
			}
			state.ClearGrantedTrait(((Def)perk.grantsTrait).defName);
		}
		if (perk.grantsHediff != null && !AnotherOwnedPerkGrants(state, perk, perk.grantsHediff) && pawn.health != null && pawn.health.hediffSet != null)
		{
			Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(perk.grantsHediff, false);
			if (firstHediffOfDef != null)
			{
				pawn.health.RemoveHediff(firstHediffOfDef);
			}
		}
	}

	private static bool AnotherOwnedPerkGrants(FourfoldImplantState state, CallOfMadnessPerkDef excluding, HediffDef hediff)
	{
		for (int i = 0; i < state.purchasedPerks.Count; i++)
		{
			CallOfMadnessPerkDef namedSilentFail = DefDatabase<CallOfMadnessPerkDef>.GetNamedSilentFail(state.purchasedPerks[i].perkDefName);
			if (namedSilentFail != null && namedSilentFail != excluding && namedSilentFail.grantsHediff == hediff)
			{
				return true;
			}
		}
		return false;
	}

	private static CallOfMadnessPerkDef FindOwnedDependent(FourfoldImplantState state, CallOfMadnessPerkDef perk)
	{
		for (int i = 0; i < state.purchasedPerks.Count; i++)
		{
			CallOfMadnessPerkDef namedSilentFail = DefDatabase<CallOfMadnessPerkDef>.GetNamedSilentFail(state.purchasedPerks[i].perkDefName);
			if (namedSilentFail == null || namedSilentFail == perk || namedSilentFail.prerequisites == null)
			{
				continue;
			}
			for (int j = 0; j < namedSilentFail.prerequisites.Count; j++)
			{
				if (namedSilentFail.prerequisites[j] == perk)
				{
					return namedSilentFail;
				}
			}
		}
		for (int k = 0; k < state.masteryRecords.Count; k++)
		{
			CallOfMadnessPerkDef namedSilentFail2 = DefDatabase<CallOfMadnessPerkDef>.GetNamedSilentFail(state.masteryRecords[k].masteryDefName);
			if (namedSilentFail2 == null || namedSilentFail2.prerequisites == null)
			{
				continue;
			}
			for (int l = 0; l < namedSilentFail2.prerequisites.Count; l++)
			{
				if (namedSilentFail2.prerequisites[l] == perk)
				{
					return namedSilentFail2;
				}
			}
		}
		return null;
	}
}
