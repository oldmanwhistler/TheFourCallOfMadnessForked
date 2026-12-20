using Verse;

namespace CallOfMadness;

public class PerkPurchaseRecord : IExposable
{
	public required string perkDefName;

	public int paidCI;

	public int paidAD;

	public bool grantedTrait;

	public bool inherent;

	public void ExposeData()
	{
		Scribe_Values.Look<string>(ref perkDefName, "perkDefName", null, false);
		Scribe_Values.Look<int>(ref paidCI, "paidCI", 0, false);
		Scribe_Values.Look<int>(ref paidAD, "paidAD", 0, false);
		Scribe_Values.Look<bool>(ref grantedTrait, "grantedTrait", false, false);
		Scribe_Values.Look<bool>(ref inherent, "inherent", false, false);
	}

	public override string ToString()
	{
		return (perkDefName ?? "null") + " (" + paidCI + " CI, " + paidAD + " AD)";
	}
}
