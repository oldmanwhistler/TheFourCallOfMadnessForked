using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class Hediff_FourfoldImplant : Hediff_Implant
{
	private static FieldInfo[] stageFields;

	private HediffStage cachedStage;

	public override HediffStage CurStage
	{
		get
		{
			if (cachedStage == null)
			{
				cachedStage = BuildStage();
			}
			return cachedStage;
		}
	}

	public void InvalidateStage()
	{
		cachedStage = null;
	}

	private HediffStage BuildStage()
	{
		HediffStage curStage = ((Hediff)this).CurStage;
		HediffStage val = CloneStage(curStage);
		HediffComp_FourfoldImplant hediffComp_FourfoldImplant = HediffUtility.TryGetComp<HediffComp_FourfoldImplant>((Hediff)(object)this);
		if (hediffComp_FourfoldImplant == null)
		{
			return val;
		}
		PerkAggregates aggregates = hediffComp_FourfoldImplant.Aggregates;
		val.statOffsets = Merge(curStage?.statOffsets, aggregates.BuildOffsetList());
		val.statFactors = Merge(curStage?.statFactors, aggregates.BuildFactorList());
		val.capMods = MergeCapMods(curStage?.capMods, aggregates.BuildCapModList());
		val.hungerRateFactor = (curStage?.hungerRateFactor ?? 1f) * aggregates.HungerRateFactor;
		val.restFallFactor = (curStage?.restFallFactor ?? 1f) * aggregates.RestFallFactor;
		val.painFactor = (curStage?.painFactor ?? 1f) * aggregates.PainFactor;
		val.regeneration = (curStage?.regeneration ?? 0f) + aggregates.Regeneration;
		if (val.regeneration > 0f)
		{
			val.showRegenerationStat = true;
		}
		return val;
	}

	private static HediffStage CloneStage(HediffStage source)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		HediffStage val = new HediffStage();
		if (source == null)
		{
			return val;
		}
		if (stageFields == null)
		{
			stageFields = typeof(HediffStage).GetFields(BindingFlags.Instance | BindingFlags.Public);
		}
		for (int i = 0; i < stageFields.Length; i++)
		{
			FieldInfo fieldInfo = stageFields[i];
			if (!fieldInfo.IsInitOnly && !fieldInfo.IsLiteral)
			{
				fieldInfo.SetValue(val, fieldInfo.GetValue(source));
			}
		}
		return val;
	}

	private static List<StatModifier> Merge(List<StatModifier> declared, List<StatModifier> ours)
	{
		if (declared == null || declared.Count == 0)
		{
			return ours;
		}
		List<StatModifier> list = new List<StatModifier>(declared.Count + ours.Count);
		list.AddRange(declared);
		list.AddRange(ours);
		return list;
	}

	private static List<PawnCapacityModifier> MergeCapMods(List<PawnCapacityModifier> declared, List<PawnCapacityModifier> ours)
	{
		if (declared == null || declared.Count == 0)
		{
			return ours;
		}
		List<PawnCapacityModifier> list = new List<PawnCapacityModifier>(declared.Count + ours.Count);
		list.AddRange(declared);
		list.AddRange(ours);
		return list;
	}
}
