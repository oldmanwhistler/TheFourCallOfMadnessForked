using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class CallOfMadnessPerkDef : Def
{
	public PerkCostMode costMode;

	public int costCI;

	public int costAD;

	public List<CallOfMadnessPerkDef> prerequisites = new List<CallOfMadnessPerkDef>();

	public string lane = "General";

	public int tier;

	public int uiOrder;

	public string series;

	public bool additive;

	public bool requiresSettingTheFour;

	public List<StatModifier> statOffsets;

	public List<StatModifier> statFactors;

	public float hungerRateFactor = 1f;

	public float restFallFactor = 1f;

	public float ciRewardFactor = 1f;

	public float adRewardFactor = 1f;

	public float theFourDecayFactor = 1f;

	public float theFourDecayOffset;

	public float theFourDecayOffsetPerLevel;

	public float painFactor = 1f;

	public float regeneration;

	public float regenerationPerLevel;

	public List<PawnCapacityModifier> capMods;

	public float outgoingDamageFactor = 1f;

	public float outgoingDamageFactorPerLevel;

	public bool ignoresTerrainPenalty;

	public bool ignoresDarkness;

	public float meleeArmorPenetration;

	public float meleeArmorPenetrationCE;

	public TraitDef grantsTrait;

	public int grantsTraitDegree;

	public bool consumedOnTrigger;

	public HediffDef grantsHediff;

	public float gestationSpeedFactor = 1f;

	public float marketValueFactor = 1f;

	public float theFourMaxLevelOffset;

	public bool skillsNeverDecay;

	public bool isService;

	public float serviceTheFourGain;

	public int serviceGrantCI;

	public int serviceGrantAD;

	public bool serviceClearsBadHediffs;

	public ThoughtDef serviceThought;

	public bool repeatable;

	public int costBase;

	public int costPerLevel;

	public List<StatModifier> statOffsetsPerLevel;

	public float ciBonusPerKillPerLevel;

	public int archiveCiCapacity;

	public int archiveAdCapacity;

	public bool CostsCI
	{
		get
		{
			if (costMode != PerkCostMode.CIOnly && costMode != PerkCostMode.Hybrid)
			{
				return costMode == PerkCostMode.Either;
			}
			return true;
		}
	}

	public bool CostsAD
	{
		get
		{
			if (costMode != PerkCostMode.ADOnly && costMode != PerkCostMode.Hybrid)
			{
				return costMode == PerkCostMode.Either;
			}
			return true;
		}
	}

	public string CostLabel
	{
		get
		{
			if (repeatable)
			{
				string text = ((costMode == PerkCostMode.ADOnly) ? " AD" : " CI");
				return costBase + " + " + costPerLevel + " per level" + text;
			}
			return costMode switch
			{
				PerkCostMode.CIOnly => costCI + " CI", 
				PerkCostMode.ADOnly => costAD + " AD", 
				PerkCostMode.Either => costCI + " CI or " + costAD + " AD", 
				_ => costCI + " CI + " + costAD + " AD", 
			};
		}
	}

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in _003C_003En__0())
		{
			yield return item;
		}
		if (repeatable)
		{
			if (costBase <= 0)
			{
				yield return "repeatable mastery needs a costBase (got " + costBase + ")";
			}
			if (costMode != PerkCostMode.CIOnly && costMode != PerkCostMode.ADOnly)
			{
				yield return "repeatable mastery only supports CIOnly or ADOnly costMode (got " + costMode.ToString() + ")";
			}
			if (prerequisites == null || prerequisites.Count == 0)
			{
				yield return "repeatable mastery must require its lane's tier IX and capstone, but has no prerequisites";
			}
		}
		else
		{
			if (costMode == PerkCostMode.CIOnly && costCI <= 0)
			{
				yield return "costMode CIOnly but costCI is " + costCI;
			}
			if (costMode == PerkCostMode.ADOnly && costAD <= 0)
			{
				yield return "costMode ADOnly but costAD is " + costAD;
			}
			if ((costMode == PerkCostMode.Either || costMode == PerkCostMode.Hybrid) && (costCI <= 0 || costAD <= 0))
			{
				yield return "costMode " + costMode.ToString() + " needs both costCI and costAD set (got " + costCI + " / " + costAD + ")";
			}
		}
		if (!string.IsNullOrEmpty(series) && additive)
		{
			yield return "perk declares both a replacement series and additive stacking; additive wins, so the series is meaningless";
		}
		if (isService)
		{
			if (repeatable)
			{
				yield return "a perk cannot be both a service and a repeatable mastery - a service leaves no record to level up";
			}
			if (!string.IsNullOrEmpty(series))
			{
				yield return "a service cannot belong to a replacement series; tier resolution only sees purchase records, and a service writes none";
			}
			if (serviceTheFourGain <= 0f && serviceGrantCI <= 0 && serviceGrantAD <= 0 && !serviceClearsBadHediffs)
			{
				yield return "service does nothing - set serviceTheFourGain, serviceGrantCI/AD or serviceClearsBadHediffs";
			}
			if (archiveCiCapacity > 0 || archiveAdCapacity > 0)
			{
				yield return "a service cannot raise archive capacity: capacity is derived from owned records and a service leaves none, so the increase would vanish on the next rebuild";
			}
			if (grantsTrait != null || grantsHediff != null)
			{
				yield return "a service cannot grant a trait or hediff - StripHostConfiguration removes those on extraction, and a consumed service has no record to justify one";
			}
		}
		else if (serviceTheFourGain > 0f || serviceGrantCI > 0 || serviceGrantAD > 0 || serviceClearsBadHediffs || serviceThought != null)
		{
			yield return "perk sets a service field but is not marked isService, so the effect would never run";
		}
		if (archiveCiCapacity > 0 && archiveCiCapacity < 3)
		{
			yield return "archiveCiCapacity " + archiveCiCapacity + " is below the factory capacity of " + 3 + ", so it would never take effect";
		}
		if (archiveAdCapacity > 0 && archiveAdCapacity < 24)
		{
			yield return "archiveAdCapacity " + archiveAdCapacity + " is below the factory capacity of " + 24 + ", so it would never take effect";
		}
		if (archiveCiCapacity <= 0 || prerequisites == null)
		{
			yield break;
		}
		for (int i = 0; i < prerequisites.Count; i++)
		{
			CallOfMadnessPerkDef callOfMadnessPerkDef = prerequisites[i];
			if (callOfMadnessPerkDef != null && callOfMadnessPerkDef.archiveCiCapacity > 0 && (costCI > callOfMadnessPerkDef.archiveCiCapacity || costAD > callOfMadnessPerkDef.archiveAdCapacity))
			{
				yield return "costs " + costCI + " CI / " + costAD + " AD but its prerequisite " + ((Def)callOfMadnessPerkDef).defName + " only grants " + callOfMadnessPerkDef.archiveCiCapacity + " / " + callOfMadnessPerkDef.archiveAdCapacity + " capacity - this upgrade could never be bought";
			}
		}
	}

	[CompilerGenerated]
	[DebuggerHidden]
	private IEnumerable<string> _003C_003En__0()
	{
		return ((Def)this).ConfigErrors();
	}
}
