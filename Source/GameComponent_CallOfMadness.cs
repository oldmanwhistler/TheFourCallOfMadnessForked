using System;
using System.Collections.Generic;
using Verse;

namespace CallOfMadness;

public class GameComponent_CallOfMadness(Game game) : GameComponent
{
	private Dictionary<int, int> creditedDeaths = new Dictionary<int, int>();

	private int duplicateGuardTick = -1;

	private HashSet<int> creditedThisTick = new HashSet<int>();

	private bool theFourDiscovered;

	private List<Pawn> pendingReconstitutionFinish = new List<Pawn>();

	public static bool TheFourDiscovered => Current?.theFourDiscovered ?? false;

	public static GameComponent_CallOfMadness Current
	{
		get
		{
			Game game = Verse.Current.Game;
			if (game != null)
			{
				return game.GetComponent<GameComponent_CallOfMadness>();
			}
			return null;
		}
	}

	public void QueueReconstitutionFinish(Pawn pawn)
	{
		if (pawn != null && !pendingReconstitutionFinish.Contains(pawn))
		{
			pendingReconstitutionFinish.Add(pawn);
		}
	}

	public override void GameComponentTick()
	{
		((GameComponent)this).GameComponentTick();
		if (pendingReconstitutionFinish.Count != 0)
		{
			List<Pawn> list = new List<Pawn>(pendingReconstitutionFinish);
			pendingReconstitutionFinish.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				HediffComp_Reconstituting.FinishReconstitution(list[i]);
			}
		}
	}

	public bool TryDiscoverTheFour()
	{
		if (theFourDiscovered)
		{
			return false;
		}
		theFourDiscovered = true;
		return true;
	}

	public void ResetTheFourDiscovery()
	{
		theFourDiscovered = false;
	}

	public int TryRegisterCreditedDeath(Pawn victim)
	{
		if (victim == null)
		{
			return -1;
		}
		int thingIDNumber = ((Thing)victim).thingIDNumber;
		int num = ((Find.TickManager != null) ? Find.TickManager.TicksGame : 0);
		if (num != duplicateGuardTick)
		{
			duplicateGuardTick = num;
			creditedThisTick.Clear();
		}
		if (!creditedThisTick.Add(thingIDNumber))
		{
			return -1;
		}
		creditedDeaths.TryGetValue(thingIDNumber, out var value);
		value++;
		creditedDeaths[thingIDNumber] = value;
		return value;
	}

	public int CreditedDeathCount(Pawn victim)
	{
		if (victim == null || !creditedDeaths.TryGetValue(((Thing)victim).thingIDNumber, out var value))
		{
			return 0;
		}
		return value;
	}

	public override void ExposeData()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		((GameComponent)this).ExposeData();
		Scribe_Collections.Look<int, int>(ref creditedDeaths, "creditedDeaths", (LookMode)1, (LookMode)1);
		Scribe_Values.Look<bool>(ref theFourDiscovered, "theFourDiscovered", false, false);
		Scribe_Collections.Look<Pawn>(ref pendingReconstitutionFinish, "pendingReconstitutionFinish", (LookMode)3, Array.Empty<object>());
		if ((int)Scribe.mode == 4)
		{
			if (creditedDeaths == null)
			{
				creditedDeaths = new Dictionary<int, int>();
			}
			if (creditedThisTick == null)
			{
				creditedThisTick = new HashSet<int>();
			}
			if (pendingReconstitutionFinish == null)
			{
				pendingReconstitutionFinish = new List<Pawn>();
			}
			pendingReconstitutionFinish.RemoveAll((Pawn p) => p == null);
		}
	}
}
