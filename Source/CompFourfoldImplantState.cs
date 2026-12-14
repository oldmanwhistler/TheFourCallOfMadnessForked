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
		base.PostPostMake();
		if (state == null)
		{
			state = FourfoldImplantState.NewFactoryState();
		}
	}

	public override void PostExposeData()
	{
		base.PostExposeData();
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
