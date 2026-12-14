using Verse;

namespace CallOfMadness;

public class CallOfMadnessSettings : ModSettings
{
	public bool enableTheFour = true;

	public override void ExposeData()
	{
		((ModSettings)this).ExposeData();
		Scribe_Values.Look<bool>(ref enableTheFour, "enableTheFour", true, false);
	}
}
