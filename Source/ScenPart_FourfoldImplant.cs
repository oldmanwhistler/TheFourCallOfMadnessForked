using System;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class ScenPart_FourfoldImplant : ScenPart_PawnModifier
{
	protected override void ModifyNewPawn(Pawn p)
	{
		TryInstall(p);
	}

	protected override void ModifyHideOffMapStartingPawnPostMapGenerate(Pawn p)
	{
		TryInstall(p);
	}

	private void TryInstall(Pawn pawn)
	{
		if (pawn != null && pawn.health != null && pawn.health.hediffSet != null && pawn.RaceProps != null && pawn.RaceProps.Humanlike && (pawn.ageTracker == null || pawn.ageTracker.AgeBiologicalYears >= 13) && ImplantTransfer.FindImplantHediff(pawn) == null)
		{
			BodyPartRecord val = ((pawn.RaceProps != null && pawn.RaceProps.body != null) ? pawn.RaceProps.body.corePart : null);
			if (val == null)
			{
				CoMLog.Warn("Scenario tried to implant " + ((Entity)pawn).LabelShort + ", who has no core body part to seat it in.");
			}
			else
			{
				pawn.health.AddHediff(CoM_HediffDefOf.CoM_FourfoldCorticalImplant, val, (Nullable)null, (DamageResult)null);
			}
		}
	}

	public override string Summary(Scenario scen)
	{
		return "Starting colonists have a fourfold cortical implant installed, factory-new.";
	}
}
