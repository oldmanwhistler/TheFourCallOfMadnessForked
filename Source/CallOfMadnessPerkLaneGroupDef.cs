using System.Collections.Generic;
using Verse;

namespace CallOfMadness;

public class CallOfMadnessPerkLaneGroupDef : Def
{
    public int uiOrder;

    public List<string> lanes = new List<string>();

    public int LaneOrder(string lane)
    {
        int index = lanes?.IndexOf(lane) ?? -1;
        return index < 0 ? int.MaxValue : index;
    }
}
