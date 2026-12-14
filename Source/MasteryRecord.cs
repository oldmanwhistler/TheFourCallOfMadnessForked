using Verse;

namespace CallOfMadness;

public class MasteryRecord : IExposable
{
	public string masteryDefName;

	public int level;

	public int cumulativePaidCI;

	public int cumulativePaidAD;

	public void ExposeData()
	{
		Scribe_Values.Look<string>(ref masteryDefName, "masteryDefName", (string)null, false);
		Scribe_Values.Look<int>(ref level, "level", 0, false);
		Scribe_Values.Look<int>(ref cumulativePaidCI, "cumulativePaidCI", 0, false);
		Scribe_Values.Look<int>(ref cumulativePaidAD, "cumulativePaidAD", 0, false);
	}

	public override string ToString()
	{
		return (masteryDefName ?? "null") + " lv" + level;
	}
}
