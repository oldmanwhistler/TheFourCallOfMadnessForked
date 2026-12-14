using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class ThingSetMaker_RandomOption_RareImplant : ThingSetMaker_RandomOption
{
	protected override void Generate(ThingSetMakerParams parms, List<Thing> outThings)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.Generate(parms, outThings);
		RareImplantLoot.TryAddImplant(outThings);
	}

	protected override IEnumerable<ThingDef> AllGeneratableThingsDebugSub(ThingSetMakerParams parms)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		foreach (ThingDef item in base.AllGeneratableThingsDebugSub(parms))
		{
			yield return item;
		}
		yield return CoM_ThingDefOf.CoM_FourfoldCorticalImplant;
	}

}
