using Verse;

namespace CallOfMadness;

public static class CEBridge
{
	public const string PackageId = "CETeam.CombatExtended";

	public const string DisplayName = "Combat Extended";

	private static bool resolved;

	private static bool active;

	public static bool Active
	{
		get
		{
			if (!resolved)
			{
				active = ModsConfig.IsActive("CETeam.CombatExtended") || ModLister.HasActiveModWithName("Combat Extended");
				resolved = true;
			}
			return active;
		}
	}

	public static string ProfileLabel
	{
		get
		{
			if (!Active)
			{
				return "vanilla";
			}
			return "Combat Extended";
		}
	}
}
