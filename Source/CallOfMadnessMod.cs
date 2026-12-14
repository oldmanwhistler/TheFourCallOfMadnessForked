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
		settings = ((Mod)this).GetSettings<CallOfMadnessSettings>();
	}

	public override string SettingsCategory()
	{
		return "The Four: Call of Madness";
	}

	public override void DoSettingsWindowContents(Rect inRect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Listing_Standard val = new Listing_Standard();
		((Listing)val).Begin(inRect);
		val.CheckboxLabeled("Enable The Four", ref Settings.enableTheFour, "The lore-accurate default.\n\nWhen off, The Four is hidden and dormant: it does not decay, does not react to kills, and does not affect mood. The stored level is preserved, and The Four-specific perks are deactivated without being refunded, so turning this back on restores exactly what was there before.", 0f, 1f);
		((Listing)val).Gap(12f);
		val.Label("Turning this off does not remove the implant, its currencies, or its perks. Cortical Imprints and Adaptive Data are unaffected either way.", -1f, (Nullable)null);
		((Listing)val).End();
	}
}
