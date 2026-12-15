using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace CallOfMadness;

public class HediffComp_FourfoldImplant : HediffComp
{
	private FourfoldImplantState state;

	private PerkAggregates aggregates;

	public FourfoldImplantState State
	{
		get
		{
			if (state == null)
			{
				state = FourfoldImplantState.NewFactoryState();
			}
			return state;
		}
	}

	public PerkAggregates Aggregates
	{
		get
		{
			if (aggregates != null && aggregates.BuiltWithTheFourEnabled != CallOfMadnessMod.TheFourEnabled)
			{
				aggregates = null;
				if (base.parent is Hediff_FourfoldImplant hediff_FourfoldImplant)
				{
					hediff_FourfoldImplant.InvalidateStage();
				}
			}
			if (aggregates == null)
			{
				aggregates = new PerkAggregates();
				aggregates.Rebuild(State);
			}
			return aggregates;
		}
	}

	private float CorticalImprintMultiplier => Aggregates.CiRewardFactor;

	public override string CompTipStringExtra => State.SummaryLine();

	public void AdoptState(FourfoldImplantState incoming)
	{
		state = incoming ?? FourfoldImplantState.NewFactoryState();
		InvalidateAggregates();
	}

	public void InvalidateAggregates()
	{
		aggregates = null;
		if (base.parent is Hediff_FourfoldImplant hediff_FourfoldImplant)
		{
			hediff_FourfoldImplant.InvalidateStage();
		}
		Pawn pawn = this.Pawn;
		if (pawn != null && pawn.health != null)
		{
			pawn.health.Notify_HediffChanged((Hediff)(object)base.parent);
		}
	}

	public override void CompPostMake()
	{
		base.CompPostMake();
		if (state == null)
		{
			state = FourfoldImplantState.NewFactoryState();
		}
		InvalidateAggregates();
	}

	public override void Notify_KilledPawn(Pawn victim, DamageInfo? dinfo)
	{
		base.Notify_KilledPawn(victim, dinfo);
		if (victim == null || victim == this.Pawn)
		{
			return;
		}
		GameComponent_CallOfMadness current = GameComponent_CallOfMadness.Current;
		if (current == null)
		{
			return;
		}
		int num = current.TryRegisterCreditedDeath(victim);
		if (num < 0)
		{
			return;
		}
		VictimClass victimClass = KillRewardClassifier.Classify(victim);
		TheFourRewards.Notify_CreditedKill(this.Pawn, victim, victimClass);
		ImplantCurrency currency;
		float reward;
		if (victimClass == VictimClass.Humanlike)
		{
			currency = ImplantCurrency.CorticalImprints;
			reward = CorticalImprintsFor();
		}
		else
		{
			currency = ImplantCurrency.AdaptiveData;
			reward = AdaptiveDataFor(victim, victimClass);
		}
		reward = KillValuation.ApplyResurrectionDamping(reward, num);
		if (!(reward <= 0f))
		{
			State.StoreReward(currency, reward, out var discarded);
			if (discarded > 0)
			{
				WarnArchiveFull(currency, discarded);
			}
		}
	}

	private float CorticalImprintsFor()
	{
		return KillValuation.ApplyRewardMultiplier(KillValuation.BaseCorticalImprints(State.ciBonusPerKill), CorticalImprintMultiplier);
	}

	private float AdaptiveDataFor(Pawn victim, VictimClass victimClass)
	{
		if (KillRewardClassifier.TryGetBossOverride(victim, out var adaptiveData))
		{
			return KillValuation.ApplyRewardMultiplier(adaptiveData, Aggregates.AdRewardFactor);
		}
		return KillValuation.ApplyRewardMultiplier(KillValuation.AdaptiveDataFor(victimClass), Aggregates.AdRewardFactor);
	}

	private void WarnArchiveFull(ImplantCurrency currency, int discarded)
	{
		Pawn pawn = this.Pawn;
		if (pawn != null && PawnUtility.ShouldSendNotificationAbout(pawn))
		{
			string text = ((currency == ImplantCurrency.CorticalImprints) ? "cortical imprints" : "adaptive data");
			Messages.Message(pawn.LabelShortCap + "'s implant archive is full: " + discarded + " " + text + " could not be stored. Expand the archive to keep earning.", pawn, MessageTypeDefOf.NegativeEvent, false);
		}
	}

	public override void CompExposeData()
	{
		base.CompExposeData();
		Scribe_Deep.Look<FourfoldImplantState>(ref state, "comState", Array.Empty<object>());
		if ((int)Scribe.mode == 4 && state == null)
		{
			state = FourfoldImplantState.NewFactoryState();
		}
	}

	public override IEnumerable<Gizmo> CompGetGizmos()
	{
		Pawn pawn = this.Pawn;
		if (pawn == null || pawn.Faction != Faction.OfPlayer || !pawn.RaceProps.Humanlike)
		{
			yield break;
		}
		Command_Action purchaseGizmo = new Command_Action
        {
            defaultLabel = "Fourfold implant",
            defaultDesc = "Review the implant's archive and purchase adaptations.\n\n" + State.SummaryLine(),
            icon = (Texture)(object)ContentFinder<Texture2D>.Get("UI/TheFour/PurchasePerks", false),
            action = () =>
            {
                if (!pawn.Drafted)
                {
                    Find.WindowStack.Add((Window)(object)new Window_CallOfMadnessPerks(pawn, this));
                }
            }
        };
        if (pawn.Drafted)
        {
            purchaseGizmo.Disable("Cannot purchase perks while drafted.");
        }
        yield return purchaseGizmo;
		if (DebugSettings.ShowDevGizmos)
		{
			yield return new Command_Action
            {
                defaultLabel = "DEV: +100 CI / AD",
                defaultDesc = "Add 100 cortical imprints and 100 adaptive data, ignoring archive capacity.",
                action = () =>
                {
                    CoMDebugActions.DevGrantBothCurrencies(this, 100);
                }
            };
			yield return new Command_Action
            {
                defaultLabel = "DEV: +1000 CI / AD",
                defaultDesc = "Add 1000 cortical imprints and 1000 adaptive data, ignoring archive capacity.\n\nNote that going over capacity does not raise what you can buy - capacity must still be at least the cost of the perk.",
                action = () =>
                {
                    CoMDebugActions.DevGrantBothCurrencies(this, 1000);
                }
            };
		}
	}
}
