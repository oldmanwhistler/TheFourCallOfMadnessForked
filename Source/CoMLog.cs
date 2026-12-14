using Verse;

namespace CallOfMadness;

public static class CoMLog
{
	private const string Prefix = "[Call of Madness] ";

	public static void Msg(string text)
	{
		Log.Message("[Call of Madness] " + text);
	}

	public static void Warn(string text)
	{
		Log.Warning("[Call of Madness] " + text);
	}

	public static void Error(string text)
	{
		Log.Error("[Call of Madness] " + text);
	}
}
