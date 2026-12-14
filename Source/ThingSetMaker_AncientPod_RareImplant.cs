using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class ThingSetMaker_AncientPod_RareImplant : ThingSetMaker_MapGen_AncientPodContents
{
	protected override void Generate(ThingSetMakerParams parms, List<Thing> outThings)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((ThingSetMaker_MapGen_AncientPodContents)this).Generate(parms, outThings);
		RareImplantLoot.TryAddImplant(outThings);
	}

	protected override IEnumerable<ThingDef> AllGeneratableThingsDebugSub(ThingSetMakerParams parms)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		foreach (ThingDef item in _003C_003En__0(parms))
		{
			yield return item;
		}
		yield return CoM_ThingDefOf.CoM_FourfoldCorticalImplant;
	}

	[CompilerGenerated]
	[DebuggerHidden]
	private IEnumerable<ThingDef> _003C_003En__0(ThingSetMakerParams parms)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ((ThingSetMaker_MapGen_AncientPodContents)this).AllGeneratableThingsDebugSub(parms);
	}
}
