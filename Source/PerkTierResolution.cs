using System.Collections.Generic;

namespace CallOfMadness;

public static class PerkTierResolution
{
	public static List<int> SelectContributing(IList<PerkEffectKey> keys)
	{
		List<int> list = new List<int>();
		if (keys == null || keys.Count == 0)
		{
			return list;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < keys.Count; i++)
		{
			PerkEffectKey perkEffectKey = keys[i];
			if (!perkEffectKey.additive && !string.IsNullOrEmpty(perkEffectKey.series) && (!dictionary.TryGetValue(perkEffectKey.series, out var value) || perkEffectKey.tier > value))
			{
				dictionary[perkEffectKey.series] = perkEffectKey.tier;
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (int j = 0; j < keys.Count; j++)
		{
			PerkEffectKey perkEffectKey2 = keys[j];
			if (perkEffectKey2.additive || string.IsNullOrEmpty(perkEffectKey2.series))
			{
				list.Add(j);
			}
			else if (perkEffectKey2.tier == dictionary[perkEffectKey2.series] && !hashSet.Contains(perkEffectKey2.series))
			{
				hashSet.Add(perkEffectKey2.series);
				list.Add(j);
			}
		}
		return list;
	}
}
