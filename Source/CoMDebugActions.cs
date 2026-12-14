using System;
using System.Collections.Generic;
using System.Text;
using LudeonTK;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace CallOfMadness;

public static class CoMDebugActions
{
	private const string Category = "Call of Madness";

	public static bool ForceSurgeryFailure;

	private const int GenerationSampleSize = 300;

	[DebugAction(Category, nameof(SpawnImplantItem), actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void SpawnImplantItem()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Map currentMap = Find.CurrentMap;
		if (currentMap != null)
		{
			GenSpawn.Spawn(ThingMaker.MakeThing(CoM_ThingDefOf.CoM_FourfoldCorticalImplant, (ThingDef)null), UI.MouseCell(), currentMap, (WipeMode)0);
			CoMLog.Msg("Spawned a factory-new implant at " + ((object)UI.MouseCell()/*cast due to constrained. prefix*/).ToString() + ".");
		}
	}

	[DebugAction(Category, nameof(DumpImplantState), actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void DumpImplantState()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Map currentMap = Find.CurrentMap;
		if (currentMap == null)
		{
			return;
		}
		int num = 0;
		List<Thing> thingList = GridsUtility.GetThingList(UI.MouseCell(), currentMap);
		for (int i = 0; i < thingList.Count; i++)
		{
			Thing val = thingList[i];
			Pawn val2 = (Pawn)(object)((val is Pawn) ? val : null);
			if (val2 != null)
			{
				HediffComp_FourfoldImplant hediffComp_FourfoldImplant = ImplantTransfer.FindImplantComp(val2);
				if (hediffComp_FourfoldImplant != null)
				{
					CoMLog.Msg("INSTALLED in " + ((Entity)val2).LabelShort + "\n" + Describe(hediffComp_FourfoldImplant.State));
					num++;
				}
			}
			else
			{
				CompFourfoldImplantState compFourfoldImplantState = ThingCompUtility.TryGetComp<CompFourfoldImplantState>(thingList[i]);
				if (compFourfoldImplantState != null)
				{
					CoMLog.Msg("ITEM " + ((Entity)thingList[i]).LabelCap + "\n" + Describe(compFourfoldImplantState.State));
					num++;
				}
			}
		}
		if (num == 0)
		{
			CoMLog.Msg("No implant found in that cell.");
		}
		else
		{
			Messages.Message("Dumped " + num + " implant state(s) to the log.", MessageTypeDefOf.NeutralEvent, false);
		}
	}

	private static string Describe(FourfoldImplantState s)
	{
		string text = "  implantId              " + s.implantId + "\n  dataVersion            " + s.dataVersion + "\n  corticalImprints       " + s.corticalImprints + " / " + s.ciCapacity + ((s.corticalImprints > s.ciCapacity) ? "   (OVERFLOW - legal after a refund)" : "") + "\n  adaptiveData           " + s.adaptiveData + " / " + s.adCapacity + ((s.adaptiveData > s.adCapacity) ? "   (OVERFLOW - legal after a refund)" : "") + "\n  fractions CI / AD      " + s.ciFraction.ToString("0.###") + " / " + s.adFraction.ToString("0.###") + "   (sub-point remainders, carried between kills)\n  ciBonusPerKill         +" + s.ciBonusPerKill.ToString("0.###") + "   (Unbounded Imprinting)\n  lifetime CI / AD       " + s.lifetimeCorticalImprints + " / " + s.lifetimeAdaptiveData + "\n  theFourLevel           " + s.theFourLevel.ToString("0.###") + "  (" + Mathf.RoundToInt(s.theFourLevel * 100f) + " on the 0-100 scale; cap is 100 + any Deeper Well tier below)\n  traitsByImplant        " + ((s.grantedTraitDefNames.Count == 0) ? "(none)" : string.Join(", ", s.grantedTraitDefNames.ToArray())) + "\n  purchasedPerks         " + s.purchasedPerks.Count + "\n";
		for (int i = 0; i < s.purchasedPerks.Count; i++)
		{
			text = text + "      " + s.purchasedPerks[i].ToString() + "\n";
		}
		text = text + "  masteryRecords         " + s.masteryRecords.Count + "\n";
		for (int j = 0; j < s.masteryRecords.Count; j++)
		{
			MasteryRecord masteryRecord = s.masteryRecords[j];
			text = text + "      " + masteryRecord.ToString() + "  paid " + masteryRecord.cumulativePaidCI + " CI / " + masteryRecord.cumulativePaidAD + " AD\n";
		}
		return text;
	}

	[DebugAction(Category, nameof(GrantPoints), actionType = DebugActionType.ToolMapForPawns, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void GrantPoints(Pawn pawn)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		HediffComp_FourfoldImplant comp = RequireImplant(pawn);
		if (comp == null)
		{
			return;
		}
		List<DebugMenuOption> list = new List<DebugMenuOption>();
		int[] array = new int[3] { 5, 25, 100 };
		for (int i = 0; i < array.Length; i++)
		{
			int amount = array[i];
			list.Add(new DebugMenuOption("+" + amount + " CI (capacity-limited)", (DebugMenuOptionMode)0, (Action)(() =>
			{
				GrantThrough(comp, ImplantCurrency.CorticalImprints, amount);
			})));
			list.Add(new DebugMenuOption("+" + amount + " AD (capacity-limited)", (DebugMenuOptionMode)0, (Action)(() =>
			{
				GrantThrough(comp, ImplantCurrency.AdaptiveData, amount);
			})));
		}
		list.Add(new DebugMenuOption("+28 CI as a REFUND (ignores capacity -> overflow)", (DebugMenuOptionMode)0, (Action)(() =>
		{
			comp.State.RefundIgnoringCapacity(28, 0);
			Report(comp, "refunded 28 CI ignoring capacity");
		})));
		list.Add(new DebugMenuOption("set CI and AD to 0", (DebugMenuOptionMode)0, (Action)(() =>
		{
			comp.State.Spend(comp.State.corticalImprints, comp.State.adaptiveData);
			Report(comp, "cleared balances");
		})));
		Find.WindowStack.Add((Window)new Dialog_DebugOptionListLister((IEnumerable<DebugMenuOption>)list, "Grant points to " + ((Entity)pawn).LabelShort));
	}

	public static void DevGrantBothCurrencies(HediffComp_FourfoldImplant comp, int amount)
	{
		if (comp != null && amount > 0)
		{
			FourfoldImplantState state = comp.State;
			state.RefundIgnoringCapacity(amount, amount);
			string text = "+" + amount + " CI and AD -> " + state.corticalImprints + "/" + state.ciCapacity + " CI, " + state.adaptiveData + "/" + state.adCapacity + " AD";
			if (state.corticalImprints > state.ciCapacity || state.adaptiveData > state.adCapacity)
			{
				text += "\n\nOver capacity. These points are spendable, but a perk still needs capacity at least equal to its cost - buy Expanded Archive to raise it.";
			}
			CoMLog.Msg(text);
			Messages.Message(text, (LookTargets)(Thing)(object)((HediffComp)comp).Pawn, MessageTypeDefOf.NeutralEvent, false);
		}
	}

	private static void GrantThrough(HediffComp_FourfoldImplant comp, ImplantCurrency currency, int amount)
	{
		Report(comp, "stored " + comp.State.StoreReward(currency, amount, out var discarded) + ", discarded " + discarded);
	}

	[DebugAction(Category, nameof(SetTheFourLevel), actionType = DebugActionType.ToolMapForPawns, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void SetTheFourLevel(Pawn pawn)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		HediffComp_FourfoldImplant comp = RequireImplant(pawn);
		if (comp == null)
		{
			return;
		}
		List<DebugMenuOption> list = new List<DebugMenuOption>();
		int[] array = new int[10] { 0, 10, 19, 23, 39, 50, 59, 79, 85, 100 };
		for (int i = 0; i < array.Length; i++)
		{
			int displayLevel = array[i];
			list.Add(new DebugMenuOption(displayLevel + " / 100   (stage " + TheFour.StageIndexFor((float)displayLevel / 100f) + ")", (DebugMenuOptionMode)0, (Action)(() =>
			{
				comp.State.theFourLevel = (float)displayLevel / 100f;
				Report(comp, "The Four set to " + displayLevel);
			})));
		}
		Find.WindowStack.Add((Window)new Dialog_DebugOptionListLister((IEnumerable<DebugMenuOption>)list, "The Four level for " + ((Entity)pawn).LabelShort));
	}

	[DebugAction(Category, nameof(ToggleForceSurgeryFailure), actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void ToggleForceSurgeryFailure()
	{
		ForceSurgeryFailure = !ForceSurgeryFailure;
		string text = (ForceSurgeryFailure ? "ON - every implant surgery will now fail" : "off");
		CoMLog.Msg("Force surgery failure: " + text);
		Messages.Message("CoM force surgery failure: " + text, MessageTypeDefOf.NeutralEvent, false);
	}

	[DebugAction(Category, nameof(ToggleForceRareLoot), actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void ToggleForceRareLoot()
	{
		RareImplantLoot.ChanceOverride = ((RareImplantLoot.ChanceOverride >= 0f) ? (-1f) : 1f);
		string text = ((RareImplantLoot.ChanceOverride >= 0f) ? "ON - every qualifying ancient/high-tech loot generation will now contain an implant" : ("off - back to the real " + 0.2f.ToString("0.0#") + "% roll"));
		CoMLog.Msg("Force rare implant loot: " + text);
		Messages.Message("CoM force rare implant loot: " + text, MessageTypeDefOf.NeutralEvent, false);
	}

	[DebugAction(Category, nameof(ResetDiscoveryFlag), actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void ResetDiscoveryFlag()
	{
		GameComponent_CallOfMadness current = GameComponent_CallOfMadness.Current;
		if (current == null)
		{
			CoMLog.Warn("No GameComponent_CallOfMadness in this save.");
			return;
		}
		current.ResetTheFourDiscovery();
		CoMLog.Msg("The Four discovery flag reset; the next qualifying close-range kill will re-fire the message.");
		Messages.Message("CoM: The Four discovery flag reset.", MessageTypeDefOf.NeutralEvent, false);
	}

	[DebugAction(Category, nameof(SampleKnifeBelievers), actionType = DebugActionType.Action, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void SampleKnifeBelievers()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Invalid comparison between Unknown and I4
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		PawnKindDef coM_KnifeBeliever = CoM_PawnKindDefOf.CoM_KnifeBeliever;
		Faction val = ((Find.FactionManager == null) ? null : Find.FactionManager.FirstFactionOfDef(CoM_FactionDefOf.CoM_KnifeBelievers));
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		for (int i = 0; i < 300; i++)
		{
			Pawn val2 = PawnGenerator.GeneratePawn(new PawnGenerationRequest(coM_KnifeBeliever, val, (PawnGenerationContext)2, (PlanetTile?)PlanetTile.Invalid, true, false, false, true, false, 1f, false, true, false, true, true, false, false, false, false, 0f, 0f, (Pawn)null, 1f, (Predicate<Pawn>)null, (Predicate<Pawn>)null, (IEnumerable<TraitDef>)null, (IEnumerable<TraitDef>)null, (float?)null, (float?)null, (float?)null, (Gender?)null, (string)null, (string)null, (RoyalTitleDef)null, (Ideo)null, false, false, false, false, (List<GeneDef>)null, (List<GeneDef>)null, (XenotypeDef)null, (CustomXenotype)null, (List<XenotypeDef>)null, 0f, (DevelopmentalStage)8, (Func<XenotypeDef, PawnKindDef>)null, (FloatRange?)null, (FloatRange?)null, false, false, false, -1, 0, false));
			if (val2 == null)
			{
				continue;
			}
			if (val2.skills != null)
			{
				SkillRecord skill = val2.skills.GetSkill(SkillDefOf.Melee);
				if (skill != null)
				{
					num6 += skill.Level;
					if (skill.Level > num8)
					{
						num8 = skill.Level;
					}
					if ((int)skill.passion == 2)
					{
						num++;
					}
					if ((int)skill.passion != 0)
					{
						num2++;
					}
				}
				SkillRecord skill2 = val2.skills.GetSkill(SkillDefOf.Shooting);
				if (skill2 != null)
				{
					num7 += skill2.Level;
				}
			}
			if (val2.story != null)
			{
				if (val2.story.traits != null && val2.story.traits.HasTrait(TraitDefOf.Bloodlust))
				{
					num3++;
				}
				if (val2.story.bodyType == BodyTypeDefOf.Hulk || val2.story.bodyType == BodyTypeDefOf.Fat)
				{
					num4++;
				}
			}
			ThingWithComps val3 = ((val2.equipment == null) ? null : val2.equipment.Primary);
			if (val3 != null && ((Thing)val3).def == ThingDef.Named("MeleeWeapon_Knife") && ((Thing)val3).Stuff == ThingDefOf.Steel)
			{
				num5++;
			}
			((Thing)val2).Destroy((DestroyMode)0);
		}
		float num9 = 300f;
		CoMLog.Msg("Knife believer sample of " + 300 + ":\n  major melee passion  " + Pct(num, num9) + "   (target " + GenText.ToStringPercent(0.65f) + ", FK-06)\n  any melee passion    " + Pct(num2, num9) + "\n  bloodlust            " + Pct(num3, num9) + "   (target " + GenText.ToStringPercent(0.25f) + ", FK-07)\n  hulk/fat body        " + Pct(num4, num9) + "   (must be 0%, FK-04)\n  steel knife equipped " + Pct(num5, num9) + "   (must be 100%, FK-03)\n  mean melee level     " + ((float)num6 / num9).ToString("0.00") + ", max " + num8 + "   (range is 1-6, FK-05)\n  mean shooting level  " + ((float)num7 / num9).ToString("0.00"));
		Messages.Message("CoM: sampled " + 300 + " knife believers - see the log.", MessageTypeDefOf.NeutralEvent, false);
	}

	private static string Pct(int count, float of)
	{
		return count + "/" + (int)of + "  " + ((float)count / of * 100f).ToString("0.0") + "%";
	}

	private static HediffComp_FourfoldImplant RequireImplant(Pawn pawn)
	{
		HediffComp_FourfoldImplant obj = ((pawn == null) ? null : ImplantTransfer.FindImplantComp(pawn));
		if (obj == null)
		{
			Messages.Message(((pawn == null) ? "That" : ((Entity)pawn).LabelShortCap) + " has no fourfold cortical implant.", MessageTypeDefOf.RejectInput, false);
		}
		return obj;
	}

	private static void Report(HediffComp_FourfoldImplant comp, string what)
	{
		FourfoldImplantState state = comp.State;
		string text = what + " -> " + state.corticalImprints + "/" + state.ciCapacity + " CI, " + state.adaptiveData + "/" + state.adCapacity + " AD, The Four " + Mathf.RoundToInt(state.theFourLevel * 100f) + "/100";
		CoMLog.Msg(text);
		Messages.Message(text, MessageTypeDefOf.NeutralEvent, false);
	}

	[DebugAction(Category, nameof(DumpMeleeTools), actionType = DebugActionType.ToolMapForPawns, allowedGameStates = AllowedGameStates.PlayingOnMap)]
	private static void DumpMeleeTools(Pawn pawn)
	{
		if (pawn == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Melee tools on ").Append(((Entity)pawn).LabelShort).Append("   (CE profile: ")
			.Append(CEBridge.ProfileLabel)
			.Append(")\n");
		stringBuilder.Append("  CoM_ArmorPiercingFists hediff present: ").Append(pawn.health != null && pawn.health.hediffSet != null && pawn.health.hediffSet.HasHediff(DefDatabase<HediffDef>.GetNamedSilentFail("CoM_ArmorPiercingFists"), false)).Append('\n');
		PerkAggregates perkAggregates = ImplantTransfer.AggregatesFor(pawn);
		stringBuilder.Append("  aggregate MeleeArmorPenetration: ").Append((perkAggregates == null) ? "no implant" : perkAggregates.MeleeArmorPenetration.ToString()).Append('\n');
		AppendTools(stringBuilder, "race", (((Thing)pawn).def == null) ? null : ((Thing)pawn).def.tools);
		if (pawn.health != null && pawn.health.hediffSet != null)
		{
			List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
			for (int i = 0; i < hediffs.Count; i++)
			{
				Hediff val = hediffs[i];
				HediffWithComps val2 = (HediffWithComps)(object)((val is HediffWithComps) ? val : null);
				if (val2 == null || val2.comps == null)
				{
					continue;
				}
				for (int j = 0; j < val2.comps.Count; j++)
				{
					HediffComp val3 = val2.comps[j];
					HediffComp_VerbGiver val4 = (HediffComp_VerbGiver)(object)((val3 is HediffComp_VerbGiver) ? val3 : null);
					if (val4 != null)
					{
						HediffCompProperties props = ((HediffComp)val4).props;
						HediffCompProperties_VerbGiver val5 = (HediffCompProperties_VerbGiver)(object)((props is HediffCompProperties_VerbGiver) ? props : null);
						if (val5 != null)
						{
							AppendTools(stringBuilder, "hediff " + ((Def)hediffs[i].def).defName, val5.tools);
						}
					}
				}
			}
		}
		CoMLog.Msg(stringBuilder.ToString());
		Messages.Message("Melee tools written to the log.", MessageTypeDefOf.NeutralEvent, false);
	}

	private static void AppendTools(StringBuilder sb, string source, List<Tool> tools)
	{
		if (tools == null || tools.Count == 0)
		{
			return;
		}
		for (int i = 0; i < tools.Count; i++)
		{
			Tool val = tools[i];
			if (val != null)
			{
				sb.Append("  [").Append(source).Append("] ")
					.Append(val.label)
					.Append("  type=")
					.Append(((object)val).GetType().Name)
					.Append("  power=")
					.Append(val.power)
					.Append("  cooldown=")
					.Append(val.cooldownTime)
					.Append("  vanillaAP=")
					.Append(val.armorPenetration)
					.Append('\n');
			}
		}
	}
}
