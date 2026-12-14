using RimWorld;
using Verse;

namespace CallOfMadness;

[DefOf]
public static class CoM_HediffDefOf
{
	public static HediffDef CoM_FourfoldCorticalImplant;

	public static HediffDef CoM_Immortal;

	public static HediffDef CoM_Reconstituting;

	static CoM_HediffDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(CoM_HediffDefOf));
	}
}
