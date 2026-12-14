using System;
using Verse;

namespace CallOfMadness;

public class CompFourfoldImplantState : ThingComp
{
	private FourfoldImplantState state;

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

	public void AdoptState(FourfoldImplantState incoming)
	{
		state = incoming ?? FourfoldImplantState.NewFactoryState();
	}

	public override void PostPostMake()
	{
		((ThingComp)this).PostPostMake();
		if (state == null)
		{
			state = FourfoldImplantState.NewFactoryState();
		}
	}

	public override void PostExposeData()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		((ThingComp)this).PostExposeData();
		Scribe_Deep.Look<FourfoldImplantState>(ref state, "comState", Array.Empty<object>());
		if ((int)Scribe.mode == 4 && state == null)
		{
			state = FourfoldImplantState.NewFactoryState();
		}
	}

	public override string CompInspectStringExtra()
	{
		return State.SummaryLine();
	}
}
