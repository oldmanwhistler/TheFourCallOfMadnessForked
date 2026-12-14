using RimWorld;
using Verse;

namespace CallOfMadness;

[DefOf]
public static class CoM_PawnKindDefOf
{
	public static PawnKindDef CoM_KnifeBeliever;

	public static PawnKindDef CoM_KnifeBeliever_Veteran;

	public static PawnKindDef CoM_KnifeBeliever_First;

	static CoM_PawnKindDefOf()
	{
		DefOfHelper.EnsureInitializedInCtor(typeof(CoM_PawnKindDefOf));
	}
}
