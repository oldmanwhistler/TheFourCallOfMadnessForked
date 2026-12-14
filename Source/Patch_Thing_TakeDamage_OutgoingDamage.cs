using System.Reflection;
using HarmonyLib;
using Verse;

namespace CallOfMadness;

[HarmonyPatch(typeof(Thing), "TakeDamage")]
public static class Patch_Thing_TakeDamage_OutgoingDamage
{
	private static readonly FieldInfo ArmorPenetrationField = AccessTools.Field(typeof(DamageInfo), "armorPenetrationInt");

	public static void Prefix(Thing __instance, ref DamageInfo dinfo)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!(__instance is Pawn))
		{
			return;
		}
		Thing instigator = dinfo.Instigator;
		Pawn val = (Pawn)(object)((instigator is Pawn) ? instigator : null);
		if (val == null || (object)val == __instance)
		{
			return;
		}
		PerkAggregates perkAggregates = ImplantTransfer.AggregatesFor(val);
		if (perkAggregates != null)
		{
			if (perkAggregates.OutgoingDamageFactor != 1f)
			{
				dinfo.SetAmount(dinfo.Amount * perkAggregates.OutgoingDamageFactor);
			}
			if (perkAggregates.MeleeArmorPenetration > 0f && IsMelee(dinfo))
			{
				ApplyArmorPenetration(ref dinfo, perkAggregates.MeleeArmorPenetration);
			}
		}
	}

	private static bool IsMelee(DamageInfo dinfo)
	{
		ThingDef weapon = dinfo.Weapon;
		if (weapon != null && weapon.IsWeapon)
		{
			return weapon.IsMeleeWeapon;
		}
		return true;
	}

	private static void ApplyArmorPenetration(ref DamageInfo dinfo, float bonus)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!(ArmorPenetrationField == null))
		{
			object obj = dinfo;
			ArmorPenetrationField.SetValue(obj, dinfo.ArmorPenetrationInt + bonus);
			dinfo = (DamageInfo)obj;
		}
	}
}
