using RimWorld;
using Verse;

namespace CallOfMadness;

public class Thought_TheFour : Thought_Situational
{
	public override string LabelCap
	{
		get
		{
			if (((Thought)this).CurStageIndex != 5 || ((Thought)this).pawn == null)
			{
				return ((Thought_Situational)this).LabelCap;
			}
			return ((Entity)((Thought)this).pawn).LabelShortCap + " we really need this!! my soul is kinda killess";
		}
	}
}
