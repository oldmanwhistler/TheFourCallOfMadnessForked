using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class PerkAggregates
{
	private readonly Dictionary<StatDef, float> offsets = new Dictionary<StatDef, float>();

	private readonly Dictionary<StatDef, float> factors = new Dictionary<StatDef, float>();

	private readonly Dictionary<PawnCapacityDef, float> capacityOffsets = new Dictionary<PawnCapacityDef, float>();

	public float HungerRateFactor { get; private set; }

	public float RestFallFactor { get; private set; }

	public float CiRewardFactor { get; private set; }

	public float AdRewardFactor { get; private set; }

	public float TheFourDecayFactor { get; private set; }

	public float TheFourDecayOffset { get; private set; }

	public float TheFourMaxLevelOffset { get; private set; }

	public float PainFactor { get; private set; }

	public float Regeneration { get; private set; }

	public float OutgoingDamageFactor { get; private set; }

	public bool IgnoresTerrainPenalty { get; private set; }

	public bool IgnoresDarkness { get; private set; }

	public float GestationSpeedFactor { get; private set; }

	public float MarketValueFactor { get; private set; }

	public bool SkillsNeverDecay { get; private set; }

	public float MeleeArmorPenetration { get; private set; }

	public bool BuiltWithTheFourEnabled { get; private set; }

	public IReadOnlyDictionary<PawnCapacityDef, float> CapacityOffsets => capacityOffsets;

	public IReadOnlyDictionary<StatDef, float> Offsets => offsets;

	public IReadOnlyDictionary<StatDef, float> Factors => factors;

	public PerkAggregates()
	{
		HungerRateFactor = 1f;
		RestFallFactor = 1f;
		CiRewardFactor = 1f;
		AdRewardFactor = 1f;
		TheFourDecayFactor = 1f;
		TheFourDecayOffset = 0f;
		TheFourMaxLevelOffset = 0f;
		PainFactor = 1f;
		Regeneration = 0f;
		OutgoingDamageFactor = 1f;
		IgnoresTerrainPenalty = false;
		IgnoresDarkness = false;
		GestationSpeedFactor = 1f;
		MarketValueFactor = 1f;
		SkillsNeverDecay = false;
		MeleeArmorPenetration = 0f;
	}

	public List<PawnCapacityModifier> BuildCapModList()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		List<PawnCapacityModifier> list = new List<PawnCapacityModifier>(capacityOffsets.Count);
		foreach (KeyValuePair<PawnCapacityDef, float> capacityOffset in capacityOffsets)
		{
			PawnCapacityModifier val = new PawnCapacityModifier();
			val.capacity = capacityOffset.Key;
			val.offset = capacityOffset.Value;
			val.setMax = 999f;
			val.postFactor = 1f;
			list.Add(val);
		}
		return list;
	}

	public List<StatModifier> BuildOffsetList()
	{
		return ToModifierList(offsets);
	}

	public List<StatModifier> BuildFactorList()
	{
		return ToModifierList(factors);
	}

	private static List<StatModifier> ToModifierList(Dictionary<StatDef, float> source)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		List<StatModifier> list = new List<StatModifier>(source.Count);
		foreach (KeyValuePair<StatDef, float> item in source)
		{
			StatModifier val = new StatModifier();
			val.stat = item.Key;
			val.value = item.Value;
			list.Add(val);
		}
		return list;
	}

	public float OffsetFor(StatDef stat)
	{
		if (!offsets.TryGetValue(stat, out var value))
		{
			return 0f;
		}
		return value;
	}

	public float FactorFor(StatDef stat)
	{
		if (!factors.TryGetValue(stat, out var value))
		{
			return 1f;
		}
		return value;
	}

	public void Rebuild(FourfoldImplantState state)
	{
		offsets.Clear();
		factors.Clear();
		capacityOffsets.Clear();
		HungerRateFactor = 1f;
		RestFallFactor = 1f;
		CiRewardFactor = 1f;
		AdRewardFactor = 1f;
		TheFourDecayFactor = 1f;
		TheFourDecayOffset = 0f;
		TheFourMaxLevelOffset = 0f;
		PainFactor = 1f;
		Regeneration = 0f;
		OutgoingDamageFactor = 1f;
		IgnoresTerrainPenalty = false;
		IgnoresDarkness = false;
		GestationSpeedFactor = 1f;
		MarketValueFactor = 1f;
		SkillsNeverDecay = false;
		MeleeArmorPenetration = 0f;
		BuiltWithTheFourEnabled = CallOfMadnessMod.TheFourEnabled;
		if (state == null)
		{
			return;
		}
		PerkPurchaseEngine.ReconcileMissingPerks(state);
		PerkPurchaseEngine.ApplyDerivedState(state);
		List<CallOfMadnessPerkDef> list = new List<CallOfMadnessPerkDef>();
		List<PerkEffectKey> list2 = new List<PerkEffectKey>();
		for (int i = 0; i < state.purchasedPerks.Count; i++)
		{
			CallOfMadnessPerkDef namedSilentFail = DefDatabase<CallOfMadnessPerkDef>.GetNamedSilentFail(state.purchasedPerks[i].perkDefName);
			if (namedSilentFail != null && (!namedSilentFail.requiresSettingTheFour || CallOfMadnessMod.TheFourEnabled))
			{
				list.Add(namedSilentFail);
				list2.Add(new PerkEffectKey
				{
					defName = ((Def)namedSilentFail).defName,
					series = namedSilentFail.series,
					tier = namedSilentFail.tier,
					additive = namedSilentFail.additive
				});
			}
		}
		List<int> list3 = PerkTierResolution.SelectContributing(list2);
		for (int j = 0; j < list3.Count; j++)
		{
			Accumulate(list[list3[j]]);
		}
		AccumulateMastery(state);
	}

	private void AccumulateMastery(FourfoldImplantState state)
	{
		for (int i = 0; i < state.masteryRecords.Count; i++)
		{
			MasteryRecord masteryRecord = state.masteryRecords[i];
			if (masteryRecord.level <= 0)
			{
				continue;
			}
			CallOfMadnessPerkDef namedSilentFail = DefDatabase<CallOfMadnessPerkDef>.GetNamedSilentFail(masteryRecord.masteryDefName);
			if (namedSilentFail == null || (namedSilentFail.requiresSettingTheFour && !CallOfMadnessMod.TheFourEnabled))
			{
				continue;
			}
			OutgoingDamageFactor += MasteryCosts.EffectForLevel(namedSilentFail.outgoingDamageFactorPerLevel, masteryRecord.level);
			Regeneration += MasteryCosts.EffectForLevel(namedSilentFail.regenerationPerLevel, masteryRecord.level);
			TheFourDecayOffset += MasteryCosts.EffectForLevel(namedSilentFail.theFourDecayOffsetPerLevel, masteryRecord.level);
			if (namedSilentFail.statOffsetsPerLevel == null)
			{
				continue;
			}
			for (int j = 0; j < namedSilentFail.statOffsetsPerLevel.Count; j++)
			{
				StatModifier val = namedSilentFail.statOffsetsPerLevel[j];
				if (val != null && val.stat != null)
				{
					offsets.TryGetValue(val.stat, out var value);
					offsets[val.stat] = value + MasteryCosts.EffectForLevel(val.value, masteryRecord.level);
				}
			}
		}
	}

	private void Accumulate(CallOfMadnessPerkDef perk)
	{
		HungerRateFactor *= perk.hungerRateFactor;
		RestFallFactor *= perk.restFallFactor;
		CiRewardFactor *= perk.ciRewardFactor;
		AdRewardFactor *= perk.adRewardFactor;
		TheFourDecayFactor *= perk.theFourDecayFactor;
		TheFourDecayOffset += perk.theFourDecayOffset;
		TheFourMaxLevelOffset += perk.theFourMaxLevelOffset;
		PainFactor *= perk.painFactor;
		OutgoingDamageFactor *= perk.outgoingDamageFactor;
		GestationSpeedFactor *= perk.gestationSpeedFactor;
		MarketValueFactor *= perk.marketValueFactor;
		Regeneration += perk.regeneration;
		float num = ((CEBridge.Active && perk.meleeArmorPenetrationCE > 0f) ? perk.meleeArmorPenetrationCE : perk.meleeArmorPenetration);
		MeleeArmorPenetration += num;
		if (perk.ignoresTerrainPenalty)
		{
			IgnoresTerrainPenalty = true;
		}
		if (perk.ignoresDarkness)
		{
			IgnoresDarkness = true;
		}
		if (perk.skillsNeverDecay)
		{
			SkillsNeverDecay = true;
		}
		if (perk.capMods != null)
		{
			for (int i = 0; i < perk.capMods.Count; i++)
			{
				PawnCapacityModifier val = perk.capMods[i];
				if (val != null && val.capacity != null)
				{
					capacityOffsets.TryGetValue(val.capacity, out var value);
					capacityOffsets[val.capacity] = value + val.offset;
				}
			}
		}
		if (perk.statOffsets != null)
		{
			for (int j = 0; j < perk.statOffsets.Count; j++)
			{
				StatModifier val2 = perk.statOffsets[j];
				if (val2 != null && val2.stat != null)
				{
					offsets.TryGetValue(val2.stat, out var value2);
					offsets[val2.stat] = value2 + val2.value;
				}
			}
		}
		if (perk.statFactors == null)
		{
			return;
		}
		for (int k = 0; k < perk.statFactors.Count; k++)
		{
			StatModifier val3 = perk.statFactors[k];
			if (val3 != null && val3.stat != null)
			{
				if (!factors.TryGetValue(val3.stat, out var value3))
				{
					value3 = 1f;
				}
				factors[val3.stat] = value3 * val3.value;
			}
		}
	}
}
