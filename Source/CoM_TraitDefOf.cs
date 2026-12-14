using RimWorld;

namespace CallOfMadness;

[DefOf]
public static class CoM_TraitDefOf
{
	public static TraitDef Tough;

	public static TraitDef Nimble;

	public static TraitDef SpeedOffset;

	static CoM_TraitDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(CoM_TraitDefOf));
	}
}
