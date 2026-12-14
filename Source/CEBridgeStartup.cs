using Verse;

namespace CallOfMadness;

[StaticConstructorOnStartup]
public static class CEBridgeStartup
{
	static CEBridgeStartup()
	{
		CoMLog.Msg("Loaded. Compatibility profile: " + CEBridge.ProfileLabel + (CEBridge.Active ? ". Reinforced Tissue and Load-Bearing Frame use their Combat Extended values." : ". Reinforced Tissue and Load-Bearing Frame use their vanilla values."));
	}
}
