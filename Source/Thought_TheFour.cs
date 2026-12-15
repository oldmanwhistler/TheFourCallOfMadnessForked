using RimWorld;
using Verse;

namespace CallOfMadness;

public class Thought_TheFour : Thought_Situational
{
	public override string LabelCap
	{
		get
		{
			if (this.CurStageIndex != 5 || this.pawn == null)
			{
				return base.LabelCap;
			}
			return pawn.LabelShortCap + " we really need this!! my soul is kinda killess";
		}
	}
}
