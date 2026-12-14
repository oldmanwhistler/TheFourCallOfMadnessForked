using RimWorld;
using Verse;

namespace CallOfMadness;

[DefOf]
public static class CoM_ThingDefOf
{
	public static ThingDef CoM_FourfoldCorticalImplant;

	static CoM_ThingDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(CoM_ThingDefOf));
	}
}
