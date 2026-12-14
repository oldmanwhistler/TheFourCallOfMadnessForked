using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class Recipe_InstallFourfoldImplant : Recipe_InstallImplant
{
	public override IEnumerable<BodyPartRecord> GetPartsToApplyOn(Pawn pawn, RecipeDef recipe)
	{
		if (ImplantTransfer.FindImplantHediff(pawn) == null)
		{
			BodyPartRecord brain = pawn.health.hediffSet.GetBrain();
			if (brain != null)
			{
				yield return brain;
			}
		}
	}

	public override void ApplyOnPawn(Pawn pawn, BodyPartRecord part, Pawn billDoer, List<Thing> ingredients, Bill bill)
	{
		if (ImplantTransfer.FindImplantHediff(pawn) != null)
		{
			CoMLog.Warn("Refused to install a second fourfold cortical implant on " + ((Entity)pawn).LabelShort + ".");
			return;
		}
		if (CoMDebugActions.ForceSurgeryFailure)
		{
			CoMLog.Msg("Forcing installation failure on " + ((Entity)pawn).LabelShort + " (dev override).");
			return;
		}
		FourfoldImplantState fourfoldImplantState = ImplantTransfer.FindImplantIngredient(ingredients)?.State;
		((Recipe_InstallImplant)this).ApplyOnPawn(pawn, part, billDoer, ingredients, bill);
		HediffComp_FourfoldImplant hediffComp_FourfoldImplant = ImplantTransfer.FindImplantComp(pawn);
		if (hediffComp_FourfoldImplant == null)
		{
			return;
		}
		if (fourfoldImplantState == null)
		{
			CoMLog.Warn("Installed on " + ((Entity)pawn).LabelShort + " without an implant item ingredient; the new implant is factory-new.");
			return;
		}
		if (fourfoldImplantState.purchasedPerks.Count > 0 || fourfoldImplantState.masteryRecords.Count > 0)
		{
			HostRefundResult hostRefundResult = fourfoldImplantState.RefundHostConfiguration();
			CoMLog.Warn("Implant item carried " + hostRefundResult.perkCount + " perk record(s) into installation; refunded " + hostRefundResult.refundedCI + " CI / " + hostRefundResult.refundedAD + " AD instead of discarding them.");
		}
		hediffComp_FourfoldImplant.AdoptState(fourfoldImplantState);
	}
}
