using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace CallOfMadness;

public class Window_CallOfMadnessPerks : Window
{
	private const float RowHeight = 56f;

	private const float LaneHeaderHeight = 32f;

	private const float LaneGapAbove = 14f;

	private const float GroupHeaderHeight = 30f;

	private const float LaneGapBelow = 6f;

	private const float HeaderBlockHeight = 78f;

	private const float CurrencyButtonWidth = 66f;

	private const float BuyWithLabelWidth = 58f;

	private const float RightBlockWidth = 202f;

	private static readonly HashSet<string> CollapsedLanes = new HashSet<string>();

	private readonly Pawn pawn;

	private readonly HediffComp_FourfoldImplant comp;

	private Vector2 scrollPosition;

	private Vector2 summaryScrollPosition;

	private static bool showingSummary;

	// all the perk defs, cached for performance
	private readonly List<CallOfMadnessPerkDef> allPerkDefs;

	public override Vector2 InitialSize
	{
		get
		{
			return new Vector2(920f, 740f);
		}
	}

	public Window_CallOfMadnessPerks(Pawn pawn, HediffComp_FourfoldImplant comp)
		: base(null)
	{
		this.pawn = pawn;
		this.comp = comp;
		this.allPerkDefs = new List<CallOfMadnessPerkDef>(PerkPurchaseEngine.AllPerks());
		LogUngroupedPerkLanes();
		CollapsedLanes.Clear();
		base.doCloseX = true;
		base.forcePause = true;
		base.absorbInputAroundWindow = true;
		base.draggable = true;
	}

	public override void DoWindowContents(Rect inRect)
	{
		if (comp == null)
		{
            this.Close(true);
			return;
		}
		FourfoldImplantState state = comp.State;
		Text.Font = (GameFont)2;
		Widgets.Label(new Rect(0f, 0f, inRect.width, 34f), "Fourfold cortical implant - " + pawn.LabelShortCap);
		Text.Font = (GameFont)1;
		DrawBalances(new Rect(0f, 36f, inRect.width, 24f), state);
		bool flag = PerkPurchaseEngine.PawnCanTransact(pawn, out var why, out var reason);
		if (!flag)
		{
			bool flag2 = reason == PerkBlockReason.CombatLock;
			GUI.color = (flag2 ? ColorLibrary.Orange : ColorLibrary.RedReadable);
			Widgets.Label(new Rect(0f, 58f, inRect.width, 22f), flag2 ? why : ("Read-only: " + why));
			GUI.color = Color.white;
		}
		DrawTabs(new Rect(inRect.width - 260f, 2f, 250f, 30f));
		Rect outRect = new Rect(0f, 78f, inRect.width, inRect.height - 78f);
		if (showingSummary)
		{
			DrawSummary(outRect);
		}
		else
		{
			DrawPerkList(outRect, state, flag);
		}
	}

	private void DrawTabs(Rect rect)
	{
		float num = (rect.width - 6f) / 2f;
		GUI.color = (showingSummary ? Color.gray : Color.white);
		if (Widgets.ButtonText(new Rect(rect.x, rect.y, num, rect.height), "Perks", true, true, true, null))
		{
			showingSummary = false;
		}
		GUI.color = (showingSummary ? Color.white : Color.gray);
		if (Widgets.ButtonText(new Rect(rect.x + num + 6f, rect.y, num, rect.height), "Summary", true, true, true, null))
		{
			showingSummary = true;
		}
		GUI.color = Color.white;
	}

	private void DrawSummary(Rect outRect)
	{
		PerkAggregates aggregates = comp.Aggregates;
		List<string> list = new List<string>();
		AddScalar(list, "Cortical imprints per kill", aggregates.CiRewardFactor);
		AddScalar(list, "Adaptive data per kill", aggregates.AdRewardFactor);
		AddScalar(list, "Hunger rate", aggregates.HungerRateFactor);
		AddScalar(list, "Rest fall rate", aggregates.RestFallFactor);
		AddScalar(list, "Pain", aggregates.PainFactor);
		AddScalar(list, "Outgoing damage", aggregates.OutgoingDamageFactor);
		if (aggregates.Regeneration > 0f)
		{
			list.Add("Wound healing  " + aggregates.Regeneration.ToString("0.#") + " hp/day");
		}
		if (aggregates.MeleeArmorPenetration > 0f)
		{
			list.Add("Melee armor penetration  +" + aggregates.MeleeArmorPenetration.ToString("0.##") + (CEBridge.Active ? "  (Combat Extended scale)" : ""));
		}
		if (aggregates.TheFourDecayOffset != 0f)
		{
			bool flag = aggregates.TheFourDecayOffset > 0f;
			list.Add("The Four decay  " + (flag ? "+" : "") + aggregates.TheFourDecayOffset.ToString("0.#") + " points/day" + (flag ? "  (faster - upkeep from specials)" : "  (slower)"));
		}
		if (aggregates.IgnoresTerrainPenalty)
		{
			list.Add("Ignores terrain movement penalties");
		}
		if (aggregates.IgnoresDarkness)
		{
			list.Add("Unaffected by darkness");
		}
		foreach (KeyValuePair<PawnCapacityDef, float> capacityOffset in aggregates.CapacityOffsets)
		{
			list.Add(capacityOffset.Key.LabelCap + "  " + ((capacityOffset.Value >= 0f) ? "+" : "") + (capacityOffset.Value * 100f).ToString("0.#") + "%");
		}
		foreach (KeyValuePair<StatDef, float> offset in aggregates.Offsets)
		{
			list.Add(offset.Key.LabelCap + "  " + ((offset.Value >= 0f) ? "+" : "") + offset.Value.ToString("0.###"));
		}
		foreach (KeyValuePair<StatDef, float> factor in aggregates.Factors)
		{
			list.Add(factor.Key.LabelCap + "  x" + factor.Value.ToString("0.###"));
		}
		list.Sort(StringComparer.Ordinal);
		if (list.Count == 0)
		{
			Widgets.Label(new Rect(outRect.x + 8f, outRect.y + 8f, outRect.width - 16f, 60f), "This implant has bought nothing yet, so it changes nothing about its host.");
			return;
		}
		Rect val = new Rect(0f, 0f, outRect.width - 20f, list.Count * 24f + 8f);
		Widgets.BeginScrollView(outRect, ref summaryScrollPosition, val, true);
		float num = 4f;
		for (int i = 0; i < list.Count; i++)
		{
			if (i % 2 == 1)
			{
				Widgets.DrawLightHighlight(new Rect(0f, num, val.width, 24f));
			}
			Widgets.Label(new Rect(8f, num + 2f, val.width - 16f, 22f), list[i]);
			num += 24f;
		}
		Widgets.EndScrollView();
	}

	private static void AddScalar(List<string> lines, string label, float value)
	{
		if (!(Math.Abs(value - 1f) < 0.0001f))
		{
			lines.Add(label + "  x" + value.ToString("0.###"));
		}
	}

	private void DrawBalances(Rect rect, FourfoldImplantState state)
	{
		const float buttonWidth = 122f;
		const float buttonHeight = 30f;
		const float buttonGap = 6f;
		float buttonX = rect.xMax - 260f;
		Rect balanceRect = new Rect(rect.x, rect.y, rect.width - 270f, rect.height);
		Widgets.Label(balanceRect, "Cortical imprints " + FormatBalance(state.corticalImprints, state.ciCapacity) + "        Adaptive data " + FormatBalance(state.adaptiveData, state.adCapacity));
		float buttonY = rect.y - 2f;
		if (Widgets.ButtonText(new Rect(buttonX, buttonY, buttonWidth, buttonHeight), "CoM_ExpandAllLanes".Translate()))
		{
			CollapsedLanes.Clear();
		}
		if (Widgets.ButtonText(new Rect(buttonX + buttonWidth + buttonGap, buttonY, buttonWidth, buttonHeight), "CoM_CollapseAllLanes".Translate()))
		{
			foreach (CallOfMadnessPerkDef perk in PerkPurchaseEngine.AllPerks())
				if (!string.IsNullOrEmpty(perk.lane)) CollapsedLanes.Add(perk.lane);
		}
		if (state.corticalImprints > state.ciCapacity || state.adaptiveData > state.adCapacity)
		{
			TooltipHandler.TipRegion(rect, (TipSignal)"A balance above capacity comes from an extraction refund or a dev grant. Those points are yours and are fully spendable, but that currency earns nothing new until it falls back below capacity, and a purchase still requires capacity at least equal to its cost.");
		}
	}

	private static string FormatBalance(int balance, int capacity)
	{
		if (balance <= capacity)
		{
			return balance + " / " + capacity;
		}
		return balance + " / " + capacity + " (over capacity)";
	}

	private void DrawPerkList(Rect outRect, FourfoldImplantState state, bool canTransact)
	{
		List<CallOfMadnessPerkDef> list = new List<CallOfMadnessPerkDef>(PerkPurchaseEngine.AllPerks());
		list.RemoveAll(perk => HasMissingPrerequisite(perk, state) || HasHigherTierOwned(perk, state));
		list.Sort(ComparePerks);
		if (list.Count == 0)
		{
			Widgets.Label(outRect, "No perks are defined yet.");
			return;
		}
		List<CallOfMadnessPerkLaneGroupDef> groups = DefDatabase<CallOfMadnessPerkLaneGroupDef>.AllDefsListForReading;
		float num = 0f;
		string? text = null;
		CallOfMadnessPerkLaneGroupDef? currentGroup = null;
		for (int i = 0; i < list.Count; i++)
		{
			CallOfMadnessPerkLaneGroupDef group = GroupForLane(list[i].lane, groups);
			if (list[i].lane != text)
			{
				if (group != currentGroup && group != null) num += 8f + GroupHeaderHeight;
				currentGroup = group;
				text = list[i].lane;
				num += 14f + LaneHeaderHeight + LaneHeaderHeight + LaneGapBelow;
			}
			if (!IsCollapsed(list[i].lane)) num += 56f;
		}
		Rect val = new Rect(0f, 0f, outRect.width - 20f, num);
		Widgets.BeginScrollView(outRect, ref scrollPosition, val, true);
		float num2 = 0f;
		string? text2 = null;
		CallOfMadnessPerkLaneGroupDef? currentDrawGroup = null;
		for (int j = 0; j < list.Count; j++)
		{
			CallOfMadnessPerkDef callOfMadnessPerkDef = list[j];
			if (callOfMadnessPerkDef.lane != text2)
			{
				CallOfMadnessPerkLaneGroupDef group = GroupForLane(callOfMadnessPerkDef.lane, groups);
				if (group != currentDrawGroup && group != null)
				{
					num2 += 8f;
					Widgets.DrawMenuSection(new Rect(0f, num2, val.width, GroupHeaderHeight));
					Text.Anchor = (TextAnchor)3;
					Widgets.Label(new Rect(8f, num2, val.width - 16f, GroupHeaderHeight), group.LabelCap);
					Text.Anchor = 0;
					num2 += GroupHeaderHeight;
					currentDrawGroup = group;
				}
				text2 = callOfMadnessPerkDef.lane;
				num2 += 14f;
				DrawLaneHeader(new Rect(0f, num2, val.width, 32f), text2, list, state);
				num2 += 38f;
			}
			if (!IsCollapsed(text2))
			{
				DrawPerkRow(new Rect(0f, num2, val.width, 56f), callOfMadnessPerkDef, state, canTransact);
				num2 += 56f;
			}
		}
		Widgets.EndScrollView();
	}

	private static bool HasHigherTierOwned(CallOfMadnessPerkDef perk, FourfoldImplantState state)
	{
		if (string.IsNullOrEmpty(perk.series))
		{
			return false;
		}
		foreach (CallOfMadnessPerkDef candidate in PerkPurchaseEngine.AllPerks())
		{
			if (candidate.series == perk.series && candidate.tier > perk.tier &&
				state.FindPerkRecord(candidate.defName) != null)
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasMissingPrerequisite(CallOfMadnessPerkDef perk, FourfoldImplantState state)
	{
		if (perk.prerequisites == null)
		{
			return false;
		}
		for (int i = 0; i < perk.prerequisites.Count; i++)
		{
			CallOfMadnessPerkDef prerequisite = perk.prerequisites[i];
			if (prerequisite != null && state.FindPerkRecord(prerequisite.defName) == null)
			{
				return true;
			}
		}
		return false;
	}

	private static int ComparePerks(CallOfMadnessPerkDef a, CallOfMadnessPerkDef b)
	{
		List<CallOfMadnessPerkLaneGroupDef> groups = DefDatabase<CallOfMadnessPerkLaneGroupDef>.AllDefsListForReading;
		CallOfMadnessPerkLaneGroupDef groupA = GroupForLane(a.lane, groups);
		CallOfMadnessPerkLaneGroupDef groupB = GroupForLane(b.lane, groups);
		int groupOrderA = groupA?.uiOrder ?? int.MaxValue;
		int groupOrderB = groupB?.uiOrder ?? int.MaxValue;
		int num = groupOrderA.CompareTo(groupOrderB);
		if (num != 0) return num;
		if (groupA != groupB)
		{
			num = string.Compare(groupA?.defName ?? a.lane, groupB?.defName ?? b.lane, StringComparison.Ordinal);
			if (num != 0) return num;
		}
		if (groupA != null && groupA == groupB)
		{
			num = groupA.LaneOrder(a.lane).CompareTo(groupA.LaneOrder(b.lane));
			if (num != 0) return num;
		}
		else
		{
			num = string.Compare(a.lane, b.lane, StringComparison.Ordinal);
			if (num != 0) return num;
		}
		if (a.uiOrder != b.uiOrder)
		{
			return a.uiOrder.CompareTo(b.uiOrder);
		}
		return a.tier.CompareTo(b.tier);
	}

	private void LogUngroupedPerkLanes()
	{
		List<CallOfMadnessPerkLaneGroupDef> groups = DefDatabase<CallOfMadnessPerkLaneGroupDef>.AllDefsListForReading;
		for (int i = 0; i < allPerkDefs.Count; i++)
		{
			CallOfMadnessPerkDef perk = allPerkDefs[i];
			if (GroupForLane(perk.lane, groups) == null)
			{
				Log.Error(perk.defName + " lane is does not belong to any LaneGroups");
			}
		}
	}

	private static CallOfMadnessPerkLaneGroupDef GroupForLane(string lane, List<CallOfMadnessPerkLaneGroupDef> groups)
	{
		for (int i = 0; i < groups.Count; i++)
			if (groups[i].lanes != null && groups[i].lanes.Contains(lane)) return groups[i];
		return null;
	}

	private static bool IsCollapsed(string lane)
	{
		if (lane != null)
		{
			return CollapsedLanes.Contains(lane);
		}
		return false;
	}

	private void DrawLaneHeader(Rect rect, string lane, List<CallOfMadnessPerkDef> perks, FourfoldImplantState state)
	{
		bool flag = IsCollapsed(lane);
		Widgets.DrawMenuSection(rect);
		if (Mouse.IsOver(rect))
		{
			Widgets.DrawHighlight(rect);
		}

		// this draws the lane name and the installed/total count of perks in that lane
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < allPerkDefs.Count; i++)
		{
			if (!(allPerkDefs[i].lane != lane) && !allPerkDefs[i].repeatable && !allPerkDefs[i].isService)
			{
				num2++;
				if (state.FindPerkRecord(allPerkDefs[i].defName) != null)
				{
					num++;
				}
			}
		}
		Text.Anchor = (TextAnchor)3;
		Widgets.Label(new Rect(rect.x + 8f, rect.y, rect.width - 16f, rect.height), (flag ? "[+]  " : "[-]  ") + lane + ((num2 > 0) ? ("        " + num + " / " + num2 + " installed") : ""));
		Text.Anchor = 0;
		if (Widgets.ButtonInvisible(rect, true))
		{
			if (flag)
			{
				CollapsedLanes.Remove(lane);
			}
			else
			{
				CollapsedLanes.Add(lane);
			}
			SoundStarter.PlayOneShotOnCamera(SoundDefOf.Click, null);
		}
		TooltipHandler.TipRegion(rect, (TipSignal)(flag ? "Click to expand this lane." : "Click to collapse this lane."));
	}

	private void DrawPerkRow(Rect rect, CallOfMadnessPerkDef perk, FourfoldImplantState state, bool canTransact)
	{
		if (perk.repeatable)
		{
			DrawMasteryRow(rect, perk, state, canTransact);
			return;
		}
		if (Mouse.IsOver(rect))
		{
			Widgets.DrawHighlight(rect);
		}
		bool flag = state.FindPerkRecord(perk.defName) != null;
		bool flag2 = PerkPurchaseEngine.IsInherentFor(pawn, perk);
		Rect val = new Rect(rect.x + 8f, rect.y + 4f, rect.width - 202f - 16f, rect.height - 8f);
		Widgets.Label(new Rect(val.x, val.y, val.width, 22f), perk.LabelCap + ((perk.tier > 0) ? ("  (tier " + perk.tier + ")") : ""));
		string text;
		Color color;
		if (flag)
		{
			text = (state.FindPerkRecord(perk.defName).inherent ? "Inherent - the host already had this" : "Installed");
			color = ColorLibrary.Green;
		}
		else if (flag2)
		{
			text = "Inherent - free, the host already has this";
			color = ColorLibrary.Green;
		}
		else
		{
			PerkPurchaseCheck perkPurchaseCheck = PerkPurchaseEngine.CanPurchase(pawn, comp, perk, PreferredCurrency(perk, state));
			text = perk.CostLabel + (perkPurchaseCheck.allowed ? "" : ("  -  " + perkPurchaseCheck.ShortMessage));
			color = (perkPurchaseCheck.allowed ? Color.white : BlockColor(perkPurchaseCheck.reason));
		}
		GUI.color = color;
		Text.Font = 0;
		Widgets.Label(new Rect(val.x, val.y + 23f, val.width, 28f), text);
		Text.Font = (GameFont)1;
		GUI.color = Color.white;
		if (!GenText.NullOrEmpty(perk.description))
		{
			TooltipHandler.TipRegion(rect, perk.description);
		}
		if (flag)
		{
			if (canTransact && PerkRemoval.IsRemovable(perk))
			{
				DrawRemoveBlock(rect, perk);
			}
		}
		else if (canTransact)
		{
			DrawBuyBlock(rect, perk, flag2);
		}
	}

	private void DrawRemoveBlock(Rect rect, CallOfMadnessPerkDef perk)
	{
		bool flag = PerkRemoval.CanRemove(pawn, comp, perk, out var fee, out var currency, out var why);
		Rect val = new Rect(rect.xMax - 66f - 8f, rect.y + 12f, 66f, 32f);
		string text = (flag ? ("-" + fee + ((currency == ImplantCurrency.CorticalImprints) ? " CI" : " AD")) : "Remove");
		if (!flag)
		{
			GUI.color = ColorLibrary.RedReadable;
		}
		bool flag2 = Widgets.ButtonText(val, text, true, true, flag, null);
		GUI.color = Color.white;
		TooltipHandler.TipRegion(val, flag ? ("Remove this perk for " + fee + ((currency == ImplantCurrency.CorticalImprints) ? " cortical imprints" : " adaptive data") + ".\n\nThis is a FEE, not a refund. The points are spent, the perk is gone, and extraction will not pay anything back for it later.") : why);
		if (flag2)
		{
			PerkRemoval.TryRemove(pawn, comp, perk);
		}
	}

	private void DrawBuyBlock(Rect rect, CallOfMadnessPerkDef perk, bool inherent)
	{
		float num = rect.y + 12f;
		float num2 = rect.xMax - 8f;
		Text.Font = 0;
		Text.Anchor = (TextAnchor)5;
		Widgets.Label(new Rect(rect.xMax - 202f, num, 58f, 32f), "buy with");
		Text.Anchor = 0;
		Text.Font = (GameFont)1;
		if (inherent)
		{
			DrawCurrencyButton(new Rect(num2 - 66f, num, 66f, 32f), perk, ImplantCurrency.CorticalImprints, "Take");
			return;
		}
		switch (perk.costMode)
		{
		case PerkCostMode.Either:
			DrawCurrencyButton(new Rect(num2 - 132f - 4f, num, 66f, 32f), perk, ImplantCurrency.CorticalImprints, "CI");
			DrawCurrencyButton(new Rect(num2 - 66f, num, 66f, 32f), perk, ImplantCurrency.AdaptiveData, "AD");
			break;
		case PerkCostMode.ADOnly:
			DrawCurrencyButton(new Rect(num2 - 66f, num, 66f, 32f), perk, ImplantCurrency.AdaptiveData, "AD");
			break;
		case PerkCostMode.Hybrid:
			DrawCurrencyButton(new Rect(num2 - 66f, num, 66f, 32f), perk, ImplantCurrency.CorticalImprints, "CI+AD");
			break;
		default:
			DrawCurrencyButton(new Rect(num2 - 66f, num, 66f, 32f), perk, ImplantCurrency.CorticalImprints, "CI");
			break;
		}
	}

	private void DrawCurrencyButton(Rect rect, CallOfMadnessPerkDef perk, ImplantCurrency payWith, string label)
	{
		PerkPurchaseCheck perkPurchaseCheck = PerkPurchaseEngine.CanPurchase(pawn, comp, perk, payWith);
		if (!perkPurchaseCheck.allowed)
		{
			GUI.color = ColorLibrary.RedReadable;
		}
		bool flag = Widgets.ButtonText(rect, label, true, true, perkPurchaseCheck.allowed, null);
		GUI.color = Color.white;
		if (flag)
		{
			PerkPurchaseEngine.TryPurchase(pawn, comp, perk, payWith);
		}
		if (!perkPurchaseCheck.allowed && Mouse.IsOver(rect))
		{
			TooltipHandler.TipRegion(rect, perkPurchaseCheck.Message);
		}
	}

	private void DrawMasteryRow(Rect rect, CallOfMadnessPerkDef mastery, FourfoldImplantState state, bool canTransact)
	{
		if (Mouse.IsOver(rect))
		{
			Widgets.DrawHighlight(rect);
		}
		int currentLevel = state.MasteryLevel(mastery.defName);
		int num = MasteryCosts.CostForNextLevel(mastery.costBase, mastery.costPerLevel, currentLevel);
		string text = ((mastery.costMode == PerkCostMode.ADOnly) ? " AD" : " CI");
		Rect val = new Rect(rect.x + 8f, rect.y + 4f, rect.width - 202f - 16f, rect.height - 8f);
		Widgets.Label(new Rect(val.x, val.y, val.width, 22f), mastery.LabelCap + "  (level " + currentLevel + ")");
		PerkPurchaseCheck perkPurchaseCheck = PerkPurchaseEngine.CanPurchaseMasteryLevel(pawn, comp, mastery);
		string text2 = "Next level: " + num + text + (perkPurchaseCheck.allowed ? "" : ("  -  " + perkPurchaseCheck.ShortMessage));
		GUI.color = (perkPurchaseCheck.allowed ? Color.white : BlockColor(perkPurchaseCheck.reason));
		Text.Font = 0;
		Widgets.Label(new Rect(val.x, val.y + 23f, val.width, 28f), text2);
		Text.Font = (GameFont)1;
		GUI.color = Color.white;
		if (!GenText.NullOrEmpty(mastery.description))
		{
			TooltipHandler.TipRegion(rect, mastery.description);
		}
		if (canTransact)
		{
			Rect val2 = new Rect(rect.xMax - 66f - 8f, rect.y + 12f, 66f, 32f);
			if (!perkPurchaseCheck.allowed)
			{
				GUI.color = ColorLibrary.RedReadable;
			}
			bool flag = Widgets.ButtonText(val2, "+1", true, true, perkPurchaseCheck.allowed, null);
			GUI.color = Color.white;
			if (flag)
			{
				PerkPurchaseEngine.TryPurchaseMasteryLevel(pawn, comp, mastery);
			}
			if (!perkPurchaseCheck.allowed && Mouse.IsOver(val2))
			{
				TooltipHandler.TipRegion(val2, perkPurchaseCheck.Message);
			}
		}
	}

	private static Color BlockColor(PerkBlockReason reason)
	{
		if (reason != PerkBlockReason.ArchiveCapacityCI && reason != PerkBlockReason.ArchiveCapacityAD && reason != PerkBlockReason.CombatLock)
		{
			return ColorLibrary.Grey;
		}
		return ColorLibrary.Orange;
	}

	private static ImplantCurrency PreferredCurrency(CallOfMadnessPerkDef perk, FourfoldImplantState state)
	{
		if (perk.costMode != PerkCostMode.Either)
		{
			if (perk.costMode != PerkCostMode.ADOnly)
			{
				return ImplantCurrency.CorticalImprints;
			}
			return ImplantCurrency.AdaptiveData;
		}
		if (state.corticalImprints < perk.costCI || state.ciCapacity < perk.costCI)
		{
			return ImplantCurrency.AdaptiveData;
		}
		return ImplantCurrency.CorticalImprints;
	}
}
