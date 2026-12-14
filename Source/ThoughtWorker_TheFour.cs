using RimWorld;
using Verse;

namespace CallOfMadness;

public class ThoughtWorker_TheFour : ThoughtWorker
{
	protected override ThoughtState CurrentStateInternal(Pawn p)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (!CallOfMadnessMod.TheFourEnabled)
		{
			return ThoughtState.Inactive;
		}
		if (p == null || p.needs == null)
		{
			return ThoughtState.Inactive;
		}
		if (ImplantTransfer.FindImplantHediff(p) == null)
		{
			return ThoughtState.Inactive;
		}
		Need_TheFour need_TheFour = p.needs.TryGetNeed<Need_TheFour>();
		if (need_TheFour == null)
		{
			return ThoughtState.Inactive;
		}
		return ThoughtState.ActiveAtStage(TheFour.StageIndexFor(((Need)need_TheFour).CurLevel));
	}
}
