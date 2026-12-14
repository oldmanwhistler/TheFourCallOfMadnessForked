using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CallOfMadness;

public class ScenPart_StartingApparel : ScenPart_PawnModifier
{
	public List<ThingDef> apparel = new List<ThingDef>();

	public ThingDef stuff;

	public QualityCategory minQuality;

	public QualityCategory maxQuality = (QualityCategory)1;

	public override void ExposeData()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		((ScenPart_PawnModifier)this).ExposeData();
		Scribe_Collections.Look<ThingDef>(ref apparel, "apparel", (LookMode)4, Array.Empty<object>());
		Scribe_Defs.Look<ThingDef>(ref stuff, "stuff");
		Scribe_Values.Look<QualityCategory>(ref minQuality, "minQuality", (QualityCategory)0, false);
		Scribe_Values.Look<QualityCategory>(ref maxQuality, "maxQuality", (QualityCategory)1, false);
		if ((int)Scribe.mode == 4 && apparel == null)
		{
			apparel = new List<ThingDef>();
		}
	}

	protected override void ModifyPawnPostGenerate(Pawn pawn, bool redressed)
	{
		if (pawn == null || pawn.apparel == null || apparel == null || apparel.Count == 0)
		{
			return;
		}
		pawn.apparel.DestroyAll((DestroyMode)0);
		for (int i = 0; i < apparel.Count; i++)
		{
			Apparel val = MakeOne(apparel[i]);
			if (val != null)
			{
				pawn.apparel.Wear(val, false, false);
			}
		}
	}

	private Apparel MakeOne(ThingDef def)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected I4, but got Unknown
		//IL_0063: Expected I4, but got Unknown
		if (def == null)
		{
			return null;
		}
		ThingDef val = (((BuildableDef)def).MadeFromStuff ? (stuff ?? GenStuff.DefaultStuffFor((BuildableDef)(object)def)) : null);
		Thing val2 = ThingMaker.MakeThing(def, val);
		Apparel val3 = (Apparel)(object)((val2 is Apparel) ? val2 : null);
		if (val3 == null)
		{
			CoMLog.Warn(((Def)def).defName + " is listed as scenario apparel but is not Apparel.");
			return null;
		}
		CompQuality val4 = ThingCompUtility.TryGetComp<CompQuality>((Thing)(object)val3);
		if (val4 != null)
		{
			int num = Rand.RangeInclusive((int)minQuality, (int)maxQuality);
			val4.SetQuality((QualityCategory)(byte)num, (Nullable)(ArtGenerationContext)1);
		}
		return val3;
	}

	public override string Summary(Scenario scen)
	{
		return "Starting colonists wear only what the four left them: " + ((stuff != null) ? (((Def)stuff).label + " ") : "") + GenText.ToCommaList(ApparelLabels(), true, false) + ", of poor quality at best.";
	}

	private IEnumerable<string> ApparelLabels()
	{
		if (apparel == null)
		{
			yield break;
		}
		for (int i = 0; i < apparel.Count; i++)
		{
			if (apparel[i] != null)
			{
				yield return ((Def)apparel[i]).label;
			}
		}
	}

	public ScenPart_StartingApparel()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
	}
}
