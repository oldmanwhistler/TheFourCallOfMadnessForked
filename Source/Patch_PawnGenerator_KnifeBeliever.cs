using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace CallOfMadness;

[HarmonyPatch(typeof(PawnGenerator), "GeneratePawn", new Type[] { typeof(PawnGenerationRequest) })]
public static class Patch_PawnGenerator_KnifeBeliever
{
	private const int VeteranTraitCount = 3;

	public static void Postfix(Pawn __result)
	{
		if (__result == null)
		{
			return;
		}
		PawnKindDef kindDef = __result.kindDef;
		if (kindDef != null && (kindDef == CoM_PawnKindDefOf.CoM_KnifeBeliever || kindDef == CoM_PawnKindDefOf.CoM_KnifeBeliever_Veteran || kindDef == CoM_PawnKindDefOf.CoM_KnifeBeliever_First))
		{
			ApplyBodyType(__result);
			if (kindDef == CoM_PawnKindDefOf.CoM_KnifeBeliever_Veteran)
			{
				ForceMajorMeleePassion(__result);
				ApplyVeteranTraits(__result);
			}
			else
			{
				ApplyMeleePassion(__result);
				ApplyBloodlust(__result);
			}
		}
	}

	private static void ApplyBodyType(Pawn pawn)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		if (pawn.story != null)
		{
			BodyTypeDef bodyType = pawn.story.bodyType;
			if (bodyType == BodyTypeDefOf.Hulk || bodyType == BodyTypeDefOf.Fat)
			{
				pawn.story.bodyType = (Rand.Chance(0.5f) ? BodyTypeDefOf.Thin : (((int)pawn.gender == 2) ? BodyTypeDefOf.Female : BodyTypeDefOf.Male));
			}
		}
	}

	private static void ApplyMeleePassion(Pawn pawn)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (pawn.skills != null && Rand.Chance(0.65f))
		{
			SkillRecord skill = pawn.skills.GetSkill(SkillDefOf.Melee);
			if (skill != null && !skill.TotallyDisabled)
			{
				skill.passion = (Passion)2;
			}
		}
	}

	private static void ForceMajorMeleePassion(Pawn pawn)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (pawn.skills != null)
		{
			SkillRecord skill = pawn.skills.GetSkill(SkillDefOf.Melee);
			if (skill != null && !skill.TotallyDisabled)
			{
				skill.passion = (Passion)2;
			}
		}
	}

	private static void ApplyVeteranTraits(Pawn pawn)
	{
		if (pawn.story == null || pawn.story.traits == null)
		{
			return;
		}
		TraitDef[] array = new TraitDef[5]
		{
			CoM_TraitDefOf.Tough,
			TraitDefOf.Brawler,
			TraitDefOf.Bloodlust,
			CoM_TraitDefOf.SpeedOffset,
			CoM_TraitDefOf.Nimble
		};
		int[] array2 = new int[5] { 0, 0, 0, 2, 0 };
		int[] array3 = new int[5] { 0, 1, 2, 3, 4 };
		for (int i = 0; i < array3.Length; i++)
		{
			int num = Rand.Range(i, array3.Length);
			int num2 = array3[i];
			array3[i] = array3[num];
			array3[num] = num2;
		}
		int num3 = 0;
		for (int j = 0; j < array3.Length; j++)
		{
			if (num3 >= 3)
			{
				break;
			}
			if (TryGrantTrait(pawn, array[array3[j]], array2[array3[j]]))
			{
				num3++;
			}
		}
	}

	private static bool TryGrantTrait(Pawn pawn, TraitDef def, int degree)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		if (def == null || pawn.story.traits.HasTrait(def, degree))
		{
			return false;
		}
		if (PerkPurchaseEngine.FindConflictingTrait(pawn, def, degree) != null)
		{
			return false;
		}
		pawn.story.traits.GainTrait(new Trait(def, degree, false), false);
		return true;
	}

	private static void ApplyBloodlust(Pawn pawn)
	{
		if (pawn.story != null && pawn.story.traits != null && Rand.Chance(0.25f))
		{
			TryGrantTrait(pawn, TraitDefOf.Bloodlust, 0);
		}
	}
}
