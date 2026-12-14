using Verse;

namespace CallOfMadness;

public class HediffCompProperties_Reconstituting : HediffCompProperties
{
	public int durationTicks = 32500;

	public HediffCompProperties_Reconstituting()
	{
		base.compClass = typeof(HediffComp_Reconstituting);
	}
}
