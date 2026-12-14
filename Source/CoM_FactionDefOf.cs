using RimWorld;

namespace CallOfMadness;

[DefOf]
public static class CoM_FactionDefOf
{
	public static FactionDef CoM_KnifeBelievers;

	static CoM_FactionDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(CoM_FactionDefOf));
	}
}
