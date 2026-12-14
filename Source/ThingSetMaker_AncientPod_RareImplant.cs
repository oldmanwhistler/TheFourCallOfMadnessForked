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
		base.Generate(parms, outThings);
		RareImplantLoot.TryAddImplant(outThings);
	}

	protected override IEnumerable<ThingDef> AllGeneratableThingsDebugSub(ThingSetMakerParams parms)
	{
		foreach (ThingDef item in base.AllGeneratableThingsDebugSub(parms))
		{
			yield return item;
		}
		yield return CoM_ThingDefOf.CoM_FourfoldCorticalImplant;
	}

}
