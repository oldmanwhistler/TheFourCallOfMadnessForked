using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class Recipe_RemoveFourfoldImplant : Recipe_RemoveImplant
{
	// This is called by ModSettings
	public static bool RemoveForUninstall(Pawn pawn)
	{
		Hediff implant = ImplantTransfer.FindImplantHediff(pawn);
		if (implant == null)
		{
			return false;
		}
		HediffComp_FourfoldImplant implantComp = ImplantTransfer.CompOf(implant);
		if (implantComp == null)
		{
			CoMLog.Error(pawn.LabelShort + " has the implant hediff but no state comp; aborting uninstall cleanup.");
			return false;
		}
		ImplantTransfer.StripHostConfiguration(pawn, implantComp.State);
		pawn.health.RemoveHediff(implant);
		return true;
	}

	public override void ApplyOnPawn(Pawn pawn, BodyPartRecord part, Pawn billDoer, List<Thing> ingredients, Bill bill)
	{
		Hediff val = ImplantTransfer.FindImplantHediff(pawn);
		if (val == null)
		{
			return;
		}
		HediffComp_FourfoldImplant hediffComp_FourfoldImplant = ImplantTransfer.CompOf(val);
		if (hediffComp_FourfoldImplant == null)
		{
			CoMLog.Error("" + pawn.LabelShort + " has the implant hediff but no state comp; aborting extraction rather than losing progression.");
			return;
		}
		if (billDoer != null)
		{
			bool flag = CheckSurgeryFail(billDoer, pawn, ingredients, part, bill);
			if (!flag && CoMDebugActions.ForceSurgeryFailure)
			{
				CoMLog.Msg("Forcing extraction failure on " + pawn.LabelShort + " (dev override).");
				flag = true;
			}
			if (flag)
			{
				return;
			}
			TaleRecorder.RecordTale(TaleDefOf.DidSurgery, new object[2] { billDoer, pawn });
		}
		Thing val2 = ThingMaker.MakeThing(CoM_ThingDefOf.CoM_FourfoldCorticalImplant, null);
		CompFourfoldImplantState compFourfoldImplantState = ThingCompUtility.TryGetComp<CompFourfoldImplantState>(val2);
		if (compFourfoldImplantState == null)
		{
			CoMLog.Error("Extracted implant item has no state comp; aborting extraction. The implant remains installed.");
			val2.Destroy(0);
			return;
		}
		if (!ImplantTransfer.TryPlaceImplantNear(pawn, val2))
		{
			CoMLog.Error("Could not place the extracted implant near " + pawn.LabelShort + "; aborting extraction. The implant remains installed.");
			if (!val2.Destroyed)
			{
				val2.Destroy(0);
			}
			return;
		}
		FourfoldImplantState state = hediffComp_FourfoldImplant.State;
		HostRefundResult hostRefundResult = state.RefundHostConfiguration();
		compFourfoldImplantState.AdoptState(state);
		ImplantTransfer.StripHostConfiguration(pawn, state);
		pawn.health.RemoveHediff(val);
		if (PawnUtility.ShouldSendNotificationAbout(pawn))
		{
			Messages.Message(hostRefundResult.AnythingRefunded ? ("The fourfold cortical implant has been extracted from " + pawn.LabelShortCap + ". Its host configuration was refunded: " + hostRefundResult.refundedCI + " cortical imprints and " + hostRefundResult.refundedAD + " adaptive data.") : ("The fourfold cortical implant has been extracted from " + pawn.LabelShortCap + "."), (LookTargets)val2, MessageTypeDefOf.PositiveEvent, false);
		}
		OnSurgerySuccess(pawn, part, billDoer, ingredients, bill);
	}
}
