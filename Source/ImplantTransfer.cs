using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace CallOfMadness;

public static class ImplantTransfer
{
	public static Hediff FindImplantHediff(Pawn pawn)
	{
		if (pawn == null || pawn.health == null || pawn.health.hediffSet == null)
		{
			return null;
		}
		List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
		for (int i = 0; i < hediffs.Count; i++)
		{
			if (hediffs[i].def == CoM_HediffDefOf.CoM_FourfoldCorticalImplant)
			{
				return hediffs[i];
			}
		}
		return null;
	}

	public static HediffComp_FourfoldImplant FindImplantComp(Pawn pawn)
	{
		return CompOf(FindImplantHediff(pawn));
	}

	public static PerkAggregates AggregatesFor(Pawn pawn)
	{
		return FindImplantComp(pawn)?.Aggregates;
	}

	public static HediffComp_FourfoldImplant CompOf(Hediff hediff)
	{
		HediffWithComps val = (HediffWithComps)(object)((hediff is HediffWithComps) ? hediff : null);
		if (val != null)
		{
			return HediffUtility.TryGetComp<HediffComp_FourfoldImplant>((Hediff)(object)val);
		}
		return null;
	}

	public static CompFourfoldImplantState FindImplantIngredient(List<Thing> ingredients)
	{
		if (ingredients == null)
		{
			return null;
		}
		for (int i = 0; i < ingredients.Count; i++)
		{
			Thing val = ingredients[i];
			if (val != null && val.def == CoM_ThingDefOf.CoM_FourfoldCorticalImplant)
			{
				CompFourfoldImplantState compFourfoldImplantState = ThingCompUtility.TryGetComp<CompFourfoldImplantState>(val);
				if (compFourfoldImplantState != null)
				{
					return compFourfoldImplantState;
				}
			}
		}
		return null;
	}

	public static void StripHostConfiguration(Pawn pawn, FourfoldImplantState state)
	{
		if (pawn != null && state != null)
		{
			RemoveGrantedTraits(pawn, state);
			RemoveGrantedHediffs(pawn);
		}
	}

	private static void RemoveGrantedTraits(Pawn pawn, FourfoldImplantState state)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		if (state.grantedTraitDefNames == null || state.grantedTraitDefNames.Count == 0)
		{
			return;
		}
		List<string> list = new List<string>(state.grantedTraitDefNames);
		for (int i = 0; i < list.Count; i++)
		{
			TraitDef namedSilentFail = DefDatabase<TraitDef>.GetNamedSilentFail(list[i]);
			if (namedSilentFail != null)
			{
				RemoveTraitIfPresent(pawn, namedSilentFail);
				if (state.TryTakeReplacedTrait(list[i], out var degree) && pawn.story != null && pawn.story.traits != null && !pawn.story.traits.HasTrait(namedSilentFail, degree))
				{
					pawn.story.traits.GainTrait(new Trait(namedSilentFail, degree, false), false);
				}
			}
			state.ClearGrantedTrait(list[i]);
		}
		state.replacedTraits.Clear();
	}

	private static void RemoveGrantedHediffs(Pawn pawn)
	{
		if (pawn.health == null || pawn.health.hediffSet == null)
		{
			return;
		}
		List<CallOfMadnessPerkDef> allDefsListForReading = DefDatabase<CallOfMadnessPerkDef>.AllDefsListForReading;
		for (int i = 0; i < allDefsListForReading.Count; i++)
		{
			HediffDef grantsHediff = allDefsListForReading[i].grantsHediff;
			if (grantsHediff != null)
			{
				Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(grantsHediff, false);
				if (firstHediffOfDef != null)
				{
					pawn.health.RemoveHediff(firstHediffOfDef);
				}
			}
		}
	}

	private static void RemoveTraitIfPresent(Pawn pawn, TraitDef def)
	{
		if (pawn.story != null && pawn.story.traits != null && def != null)
		{
			Trait trait = pawn.story.traits.GetTrait(def);
			if (trait != null)
			{
				pawn.story.traits.RemoveTrait(trait, false);
			}
		}
	}

	public static bool TryPlaceImplantNear(Pawn pawn, Thing implant)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Map mapHeld = ((Thing)pawn).MapHeld;
		if (mapHeld != null)
		{
			return GenPlace.TryPlaceThing(implant, ((Thing)pawn).PositionHeld, mapHeld, (ThingPlaceMode)1, (Action<Thing, int>)null, (Predicate<IntVec3>)null, (Nullable)null, 1);
		}
		if (CaravanUtility.IsCaravanMember(pawn))
		{
			Caravan caravan = CaravanUtility.GetCaravan((Thing)(object)pawn);
			if (caravan != null)
			{
				CaravanInventoryUtility.GiveThing(caravan, implant);
				return true;
			}
		}
		return false;
	}
}
