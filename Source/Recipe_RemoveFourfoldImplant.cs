using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class Recipe_RemoveFourfoldImplant : Recipe_RemoveImplant
{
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
			CoMLog.Error("" + ((Entity)pawn).LabelShort + " has the implant hediff but no state comp; aborting extraction rather than losing progression.");
			return;
		}
		if (billDoer != null)
		{
			bool flag = ((Recipe_Surgery)this).CheckSurgeryFail(billDoer, pawn, ingredients, part, bill);
			if (!flag && CoMDebugActions.ForceSurgeryFailure)
			{
				CoMLog.Msg("Forcing extraction failure on " + ((Entity)pawn).LabelShort + " (dev override).");
				flag = true;
			}
			if (flag)
			{
				return;
			}
			TaleRecorder.RecordTale(TaleDefOf.DidSurgery, new object[2] { billDoer, pawn });
		}
		Thing val2 = ThingMaker.MakeThing(CoM_ThingDefOf.CoM_FourfoldCorticalImplant, (ThingDef)null);
		CompFourfoldImplantState compFourfoldImplantState = ThingCompUtility.TryGetComp<CompFourfoldImplantState>(val2);
		if (compFourfoldImplantState == null)
		{
			CoMLog.Error("Extracted implant item has no state comp; aborting extraction. The implant remains installed.");
			val2.Destroy((DestroyMode)0);
			return;
		}
		if (!ImplantTransfer.TryPlaceImplantNear(pawn, val2))
		{
			CoMLog.Error("Could not place the extracted implant near " + ((Entity)pawn).LabelShort + "; aborting extraction. The implant remains installed.");
			if (!val2.Destroyed)
			{
				val2.Destroy((DestroyMode)0);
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
			Messages.Message(hostRefundResult.AnythingRefunded ? ("The fourfold cortical implant has been extracted from " + ((Entity)pawn).LabelShortCap + ". Its host configuration was refunded: " + hostRefundResult.refundedCI + " cortical imprints and " + hostRefundResult.refundedAD + " adaptive data.") : ("The fourfold cortical implant has been extracted from " + ((Entity)pawn).LabelShortCap + "."), LookTargets.op_Implicit(val2), MessageTypeDefOf.PositiveEvent, false);
		}
		((Recipe_Surgery)this).OnSurgerySuccess(pawn, part, billDoer, ingredients, bill);
	}
}
