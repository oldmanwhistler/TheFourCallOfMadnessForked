using RimWorld;
using UnityEngine;
using Verse;

namespace CallOfMadness;

public class Need_TheFour(Pawn pawn) : Need(pawn)
{
	private const int MaxDecayCatchUpTicks = 2500;

	private int lastDecayTick = -1;

	private HediffComp_FourfoldImplant Implant => ImplantTransfer.FindImplantComp(base.pawn);

	public float DecayPerDay
	{
		get
		{
			HediffComp_FourfoldImplant implant = Implant;
			if (implant == null)
			{
				return base.def.fallPerDay;
			}
			PerkAggregates aggregates = implant.Aggregates;
			return TheFour.DecayPerDay(base.def.fallPerDay, aggregates.TheFourDecayOffset, aggregates.TheFourDecayFactor);
		}
	}

	public float DecayPerDayDisplay => DecayPerDay * 100f;

	public override float MaxLevel
	{
		get
		{
			HediffComp_FourfoldImplant implant = Implant;
			if (implant == null)
			{
				return 1f;
			}
			float num = implant.Aggregates.TheFourMaxLevelOffset / 100f;
			if (!(num > 0f))
			{
				return 1f;
			}
			return 1f + num;
		}
	}

	public override float CurLevel
	{
		get
		{
			return Implant?.State.theFourLevel ?? 0.5f;
		}
		set
		{
			HediffComp_FourfoldImplant implant = Implant;
			if (implant != null)
			{
				implant.State.theFourLevel = Mathf.Clamp(value, 0f, ((Need)this).MaxLevel);
			}
		}
	}

	public override bool ShowOnNeedList
	{
		get
		{
			if (CallOfMadnessMod.TheFourEnabled && Implant != null)
			{
				return ((Need)this).ShowOnNeedList;
			}
			return false;
		}
	}

	protected override bool IsFrozen
	{
		get
		{
			if (CallOfMadnessMod.TheFourEnabled && Implant != null)
			{
				return ((Need)this).IsFrozen;
			}
			return true;
		}
	}

	public bool IsDormant => ((Need)this).IsFrozen;

	public override void SetInitialLevel()
	{
	}

	public override void NeedInterval()
	{
		int num = ((Find.TickManager != null) ? Find.TickManager.TicksGame : 0);
		if (lastDecayTick < 0)
		{
			lastDecayTick = num;
			return;
		}
		int num2 = num - lastDecayTick;
		lastDecayTick = num;
		if (!((Need)this).IsFrozen && num2 > 0)
		{
			if (num2 > 2500)
			{
				num2 = 2500;
			}
			((Need)this).CurLevel = ((Need)this).CurLevel - DecayPerDay * (float)num2 / 60000f;
		}
	}

	public void Notify_CloseRangeDeath(VictimClass victimClass)
	{
		if (!((Need)this).IsFrozen)
		{
			float num = TheFour.RewardFor(victimClass);
			if (num > 0f)
			{
				((Need)this).CurLevel = ((Need)this).CurLevel + num;
			}
		}
	}

	public override string GetTipString()
	{
		string text = ((Need)this).LabelCap + ": " + Mathf.RoundToInt(((Need)this).CurLevel * 100f) + " / " + Mathf.RoundToInt(((Need)this).MaxLevel * 100f) + "\n\n";
		if (!CallOfMadnessMod.TheFourEnabled)
		{
			return text + "The four minds are dormant. Whatever they wanted, they are no longer asking.";
		}
		if (!GameComponent_CallOfMadness.TheFourDiscovered)
		{
			return text + "Four living minds share this skull. They whisper, argue, and make demands the host cannot fully understand. At times they become quiet, though the reason for their silence is unclear.";
		}
		return text + DecayBreakdown() + "The four minds grow increasingly agitated over time. They become quieter after witnessing death at close range. Human death affects them most. Animals and insects provide weaker relief. Machines provoke no response.\n\nMust be within 5 tiles of the victim.\nHumanlike: +18\nAnimal: +6\nInsect: +3\nOther: +2\nMechanoid: no effect.";
	}

	private string DecayBreakdown()
	{
		HediffComp_FourfoldImplant implant = Implant;
		if (implant == null)
		{
			return "";
		}
		float theFourDecayOffset = implant.Aggregates.TheFourDecayOffset;
		float num = base.def.fallPerDay * 100f;
		string text = "Restlessness: " + DecayPerDayDisplay.ToString("0.#") + "/day";
		if (Mathf.Abs(theFourDecayOffset) > 0.05f)
		{
			text = text + "  (base " + num.ToString("0.#") + ((theFourDecayOffset > 0f) ? ", perks +" : ", perks ") + theFourDecayOffset.ToString("0.#") + ")";
		}
		if (DecayPerDayDisplay <= 0.501f && num + theFourDecayOffset < 0.5f)
		{
			text = text + "\nDecay never stops entirely - it floors at " + 0.5f.ToString("0.#") + "/day.";
		}
		return text + "\n\n";
	}

	public override void ExposeData()
	{
		((Need)this).ExposeData();
		Scribe_Values.Look<int>(ref lastDecayTick, "lastDecayTick", -1, false);
	}
}
