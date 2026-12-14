using RimWorld;
using Verse;

namespace CallOfMadness;

public static class TheFourRewards
{
	public static bool IsCloseRange(Pawn host, Pawn victim)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (host == null || victim == null)
		{
			return false;
		}
		Map mapHeld = ((Thing)host).MapHeld;
		Map mapHeld2 = ((Thing)victim).MapHeld;
		if (mapHeld == null || mapHeld2 == null || mapHeld != mapHeld2)
		{
			return false;
		}
		IntVec3 val = ((Thing)host).PositionHeld - ((Thing)victim).PositionHeld;
		return val.LengthHorizontalSquared <= 25;
	}

	public static void Notify_CreditedKill(Pawn host, Pawn victim, VictimClass victimClass)
	{
		if (!CallOfMadnessMod.TheFourEnabled || TheFour.RewardFor(victimClass) <= 0f || !IsCloseRange(host, victim))
		{
			return;
		}
		Need_TheFour need_TheFour = ((host.needs == null) ? null : host.needs.TryGetNeed<Need_TheFour>());
		if (need_TheFour != null && !need_TheFour.IsDormant)
		{
			need_TheFour.Notify_CloseRangeDeath(victimClass);
			GameComponent_CallOfMadness current = GameComponent_CallOfMadness.Current;
			if (current != null && current.TryDiscoverTheFour())
			{
				Messages.Message("The Four noticed.", LookTargets.op_Implicit((Thing)(object)host), MessageTypeDefOf.NeutralEvent, false);
			}
		}
	}
}
