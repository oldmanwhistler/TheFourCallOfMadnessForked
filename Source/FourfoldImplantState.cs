using System;
using System.Collections.Generic;
using Verse;

namespace CallOfMadness;

public class FourfoldImplantState : IExposable
{
	public int dataVersion = 4;

	public int implantId;

	public int corticalImprints;

	public int adaptiveData;

	public int ciCapacity = 3;

	public int adCapacity = 24;

	public float ciFraction;

	public float adFraction;

	public float ciBonusPerKill;

	public int lifetimeCorticalImprints;

	public int lifetimeAdaptiveData;

	public float theFourLevel = 0.5f;

	public List<PerkPurchaseRecord> purchasedPerks = new List<PerkPurchaseRecord>();

	public List<MasteryRecord> masteryRecords = new List<MasteryRecord>();

	public List<string> grantedTraitDefNames = new List<string>();

	public bool legacyPsychopathGrantedByImplant;

	public List<string> replacedTraits = new List<string>();

	public bool WasTraitGranted(string traitDefName)
	{
		if (traitDefName != null)
		{
			return grantedTraitDefNames.Contains(traitDefName);
		}
		return false;
	}

	public void MarkTraitGranted(string traitDefName)
	{
		if (traitDefName != null && !grantedTraitDefNames.Contains(traitDefName))
		{
			grantedTraitDefNames.Add(traitDefName);
		}
	}

	public void MarkTraitReplaced(string traitDefName, int degree)
	{
		if (traitDefName == null)
		{
			return;
		}
		string text = traitDefName + "|";
		for (int i = 0; i < replacedTraits.Count; i++)
		{
			if (replacedTraits[i].StartsWith(text))
			{
				return;
			}
		}
		replacedTraits.Add(text + degree);
	}

	public bool TryTakeReplacedTrait(string traitDefName, out int degree)
	{
		degree = 0;
		if (traitDefName == null)
		{
			return false;
		}
		string text = traitDefName + "|";
		for (int i = 0; i < replacedTraits.Count; i++)
		{
			if (replacedTraits[i].StartsWith(text))
			{
				string s = replacedTraits[i].Substring(text.Length);
				replacedTraits.RemoveAt(i);
				return int.TryParse(s, out degree);
			}
		}
		return false;
	}

	public void ClearGrantedTrait(string traitDefName)
	{
		if (traitDefName != null)
		{
			grantedTraitDefNames.Remove(traitDefName);
		}
	}

	public static FourfoldImplantState NewFactoryState()
	{
		return new FourfoldImplantState
		{
			implantId = Rand.Range(1, int.MaxValue)
		};
	}

	public int Balance(ImplantCurrency currency)
	{
		if (currency != ImplantCurrency.CorticalImprints)
		{
			return adaptiveData;
		}
		return corticalImprints;
	}

	public int Capacity(ImplantCurrency currency)
	{
		if (currency != ImplantCurrency.CorticalImprints)
		{
			return adCapacity;
		}
		return ciCapacity;
	}

	public bool IsAtCapacity(ImplantCurrency currency)
	{
		return Balance(currency) >= Capacity(currency);
	}

	public int StoreReward(ImplantCurrency currency, float amount, out int discarded)
	{
		discarded = 0;
		if (amount <= 0f)
		{
			return 0;
		}
		float num = ((currency == ImplantCurrency.CorticalImprints) ? ciFraction : adFraction) + amount;
		if (num > 100000f)
		{
			num = 100000f;
		}
		int num2 = (int)num;
		float num3 = num - (float)num2;
		if (currency == ImplantCurrency.CorticalImprints)
		{
			ciFraction = num3;
		}
		else
		{
			adFraction = num3;
		}
		return StoreWholeReward(currency, num2, out discarded);
	}

	public int StoreWholeReward(ImplantCurrency currency, int amount, out int discarded)
	{
		discarded = 0;
		if (amount <= 0)
		{
			return 0;
		}
		int num = Capacity(currency) - Balance(currency);
		if (num <= 0)
		{
			discarded = amount;
			return 0;
		}
		int num2 = Math.Min(amount, num);
		discarded = amount - num2;
		if (currency == ImplantCurrency.CorticalImprints)
		{
			corticalImprints = ClampToSafetyLimit((long)corticalImprints + (long)num2);
			lifetimeCorticalImprints = ClampToSafetyLimit((long)lifetimeCorticalImprints + (long)num2);
		}
		else
		{
			adaptiveData = ClampToSafetyLimit((long)adaptiveData + (long)num2);
			lifetimeAdaptiveData = ClampToSafetyLimit((long)lifetimeAdaptiveData + (long)num2);
		}
		return num2;
	}

	public bool CanPurchase(int ciCost, int adCost)
	{
		string blockedReason;
		return CanPurchase(ciCost, adCost, out blockedReason);
	}

	public bool CanPurchase(int ciCost, int adCost, out string blockedReason)
	{
		blockedReason = null;
		if (ciCost > 0)
		{
			if (corticalImprints < ciCost)
			{
				blockedReason = "CoM_BlockedInsufficientCI";
				return false;
			}
			if (ciCapacity < ciCost)
			{
				blockedReason = "CoM_BlockedArchiveCapacityCI";
				return false;
			}
		}
		if (adCost > 0)
		{
			if (adaptiveData < adCost)
			{
				blockedReason = "CoM_BlockedInsufficientAD";
				return false;
			}
			if (adCapacity < adCost)
			{
				blockedReason = "CoM_BlockedArchiveCapacityAD";
				return false;
			}
		}
		return true;
	}

	public void Spend(int ciCost, int adCost)
	{
		if (ciCost > 0)
		{
			corticalImprints = Math.Max(0, corticalImprints - ciCost);
		}
		if (adCost > 0)
		{
			adaptiveData = Math.Max(0, adaptiveData - adCost);
		}
	}

	public void RefundIgnoringCapacity(int ci, int ad)
	{
		if (ci > 0)
		{
			corticalImprints = ClampToSafetyLimit((long)corticalImprints + (long)ci);
		}
		if (ad > 0)
		{
			adaptiveData = ClampToSafetyLimit((long)adaptiveData + (long)ad);
		}
	}

	public HostRefundResult RefundHostConfiguration()
	{
		HostRefundResult result = default;
		long num = 0L;
		long num2 = 0L;
		for (int i = 0; i < purchasedPerks.Count; i++)
		{
			num += purchasedPerks[i].paidCI;
			num2 += purchasedPerks[i].paidAD;
		}
		for (int j = 0; j < masteryRecords.Count; j++)
		{
			num += masteryRecords[j].cumulativePaidCI;
			num2 += masteryRecords[j].cumulativePaidAD;
		}
		result.perkCount = purchasedPerks.Count;
		result.masteryCount = masteryRecords.Count;
		result.refundedCI = (int)Math.Min(num, 100000L);
		result.refundedAD = (int)Math.Min(num2, 100000L);
		purchasedPerks.Clear();
		masteryRecords.Clear();
		ResetToFactoryCapacity();
		ciFraction = 0f;
		adFraction = 0f;
		ciBonusPerKill = 0f;
		RefundIgnoringCapacity(result.refundedCI, result.refundedAD);
		return result;
	}

	public void ResetToFactoryCapacity()
	{
		ciCapacity = 3;
		adCapacity = 24;
	}

	public void SetCapacity(int newCiCapacity, int newAdCapacity)
	{
		ciCapacity = Math.Max(3, newCiCapacity);
		adCapacity = Math.Max(24, newAdCapacity);
	}

	public PerkPurchaseRecord FindPerkRecord(string perkDefName)
	{
		for (int i = 0; i < purchasedPerks.Count; i++)
		{
			if (purchasedPerks[i].perkDefName == perkDefName)
			{
				return purchasedPerks[i];
			}
		}
		return null;
	}

	public MasteryRecord FindMasteryRecord(string masteryDefName)
	{
		for (int i = 0; i < masteryRecords.Count; i++)
		{
			if (masteryRecords[i].masteryDefName == masteryDefName)
			{
				return masteryRecords[i];
			}
		}
		return null;
	}

	public int MasteryLevel(string masteryDefName)
	{
		return FindMasteryRecord(masteryDefName)?.level ?? 0;
	}

	public void ExposeData()
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Invalid comparison between Unknown and I4
		Scribe_Values.Look<int>(ref dataVersion, "dataVersion", 4, false);
		Scribe_Values.Look<int>(ref implantId, "implantId", 0, false);
		Scribe_Values.Look<int>(ref corticalImprints, "corticalImprints", 0, false);
		Scribe_Values.Look<int>(ref adaptiveData, "adaptiveData", 0, false);
		Scribe_Values.Look<int>(ref ciCapacity, "ciCapacity", 3, false);
		Scribe_Values.Look<int>(ref adCapacity, "adCapacity", 24, false);
		Scribe_Values.Look<float>(ref ciFraction, "ciFraction", 0f, false);
		Scribe_Values.Look<float>(ref adFraction, "adFraction", 0f, false);
		Scribe_Values.Look<int>(ref lifetimeCorticalImprints, "lifetimeCorticalImprints", 0, false);
		Scribe_Values.Look<int>(ref lifetimeAdaptiveData, "lifetimeAdaptiveData", 0, false);
		Scribe_Values.Look<float>(ref theFourLevel, "theFourLevel", 0.5f, false);
		Scribe_Values.Look<bool>(ref legacyPsychopathGrantedByImplant, "psychopathGrantedByImplant", false, false);
		Scribe_Collections.Look<PerkPurchaseRecord>(ref purchasedPerks, "purchasedPerks", (LookMode)2, Array.Empty<object>());
		Scribe_Collections.Look<MasteryRecord>(ref masteryRecords, "masteryRecords", (LookMode)2, Array.Empty<object>());
		Scribe_Collections.Look<string>(ref grantedTraitDefNames, "grantedTraitDefNames", (LookMode)1, Array.Empty<object>());
		Scribe_Collections.Look<string>(ref replacedTraits, "replacedTraits", (LookMode)1, Array.Empty<object>());
		if ((int)Scribe.mode == 4)
		{
			if (purchasedPerks == null)
			{
				purchasedPerks = new List<PerkPurchaseRecord>();
			}
			if (masteryRecords == null)
			{
				masteryRecords = new List<MasteryRecord>();
			}
			if (grantedTraitDefNames == null)
			{
				grantedTraitDefNames = new List<string>();
			}
			if (replacedTraits == null)
			{
				replacedTraits = new List<string>();
			}
			if (implantId == 0)
			{
				implantId = Rand.Range(1, int.MaxValue);
			}
			MigrateIfNeeded();
		}
	}

	private void MigrateIfNeeded()
	{
		if (dataVersion == 4)
		{
			return;
		}
		if (dataVersion > 4)
		{
			CoMLog.Warn("Implant " + implantId + " was saved with data version " + dataVersion + " but this build only understands " + 4 + ". Loading it anyway; unrecognised fields are lost.");
		}
		else
		{
			if (dataVersion < 2)
			{
				MigrateV1ToV2();
			}
			if (dataVersion < 3)
			{
				MigrateV2ToV3();
			}
			dataVersion = 4;
		}
	}

	private void MigrateV2ToV3()
	{
		if (legacyPsychopathGrantedByImplant)
		{
			MarkTraitGranted("Psychopath");
			legacyPsychopathGrantedByImplant = false;
			CoMLog.Msg("Implant " + implantId + ": migrated an implant-granted Psychopath into the granted-trait list.");
		}
	}

	private void MigrateV1ToV2()
	{
		int num = corticalImprints;
		int num2 = adaptiveData;
		corticalImprints = ScaleCI(corticalImprints);
		adaptiveData = ScaleAD(adaptiveData);
		lifetimeCorticalImprints = ScaleCI(lifetimeCorticalImprints);
		lifetimeAdaptiveData = ScaleAD(lifetimeAdaptiveData);
		for (int i = 0; i < purchasedPerks.Count; i++)
		{
			PerkPurchaseRecord perkPurchaseRecord = purchasedPerks[i];
			if (perkPurchaseRecord != null)
			{
				perkPurchaseRecord.paidCI = ScaleCI(perkPurchaseRecord.paidCI);
				perkPurchaseRecord.paidAD = ScaleAD(perkPurchaseRecord.paidAD);
			}
		}
		for (int j = 0; j < masteryRecords.Count; j++)
		{
			MasteryRecord masteryRecord = masteryRecords[j];
			if (masteryRecord != null)
			{
				masteryRecord.cumulativePaidCI = ScaleCI(masteryRecord.cumulativePaidCI);
				masteryRecord.cumulativePaidAD = ScaleAD(masteryRecord.cumulativePaidAD);
			}
		}
		ResetToFactoryCapacity();
		ciFraction = 0f;
		adFraction = 0f;
		CoMLog.Msg("Migrated implant " + implantId + " to the v3 point scale: " + num + " CI -> " + corticalImprints + ", " + num2 + " AD -> " + adaptiveData + ", " + purchasedPerks.Count + " perk and " + masteryRecords.Count + " mastery record(s) repriced.");
	}

	private static int ScaleCI(int v1Amount)
	{
		if (v1Amount <= 0)
		{
			return 0;
		}
		int num = (int)Math.Round((double)v1Amount / 50.0);
		if (num >= 1)
		{
			return num;
		}
		return 1;
	}

	private static int ScaleAD(int v1Amount)
	{
		if (v1Amount <= 0)
		{
			return 0;
		}
		int num = (int)Math.Round((double)v1Amount * 0.1599999964237213);
		if (num >= 1)
		{
			return num;
		}
		return 1;
	}

	private static int ClampToSafetyLimit(long value)
	{
		if (value < 0)
		{
			return 0;
		}
		if (value <= 100000)
		{
			return (int)value;
		}
		return 100000;
	}

	public string SummaryLine()
	{
		return "Cortical imprints: " + corticalImprints + " / " + ciCapacity + "\nAdaptive data: " + adaptiveData + " / " + adCapacity;
	}
}
