using System;
using UnityEngine;
using Verse;

namespace CallOfMadness;

public class CallOfMadnessMod : Mod
{
	private static CallOfMadnessSettings settings;

	public static CallOfMadnessSettings Settings
	{
		get
		{
			if (settings == null)
			{
				settings = new CallOfMadnessSettings();
			}
			return settings;
		}
	}

	public static bool TheFourEnabled => Settings.enableTheFour;

	public CallOfMadnessMod(ModContentPack content)
		: base(content)
	{
		settings = this.GetSettings<CallOfMadnessSettings>();
	}

	public override string SettingsCategory()
	{
		return "The Four: Call of Madness";
	}

	private static void PrepareForUninstall()
	{
		int removed = 0;
		var pawns = RimWorld.PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead;
		for (int i = pawns.Count - 1; i >= 0; i--)
		{
			if (Recipe_RemoveFourfoldImplant.RemoveForUninstall(pawns[i]))
			{
				removed++;
			}
		}
		Messages.Message("CoM_PrepareForUninstallDone".Translate(removed), RimWorld.MessageTypeDefOf.TaskCompletion, false);
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		Listing_Standard val = new Listing_Standard();
        val.Begin(inRect);
		val.CheckboxLabeled("Enable The Four", ref Settings.enableTheFour, "The lore-accurate default.\n\nWhen off, The Four is hidden and dormant: it does not decay, does not react to kills, and does not affect mood. The stored level is preserved, and The Four-specific perks are deactivated without being refunded, so turning this back on restores exactly what was there before.", 0f, 1f);
        val.Gap(12f);
		val.Label("Turning this off does not remove the implant, its currencies, or its perks. Cortical Imprints and Adaptive Data are unaffected either way.");
		val.Gap(12f);
		if (val.ButtonText("CoM_PrepareForUninstallButton".Translate()))
		{
			Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
				"CoM_PrepareForUninstallConfirm".Translate(), PrepareForUninstall));
		}
        val.End();
	}
}
