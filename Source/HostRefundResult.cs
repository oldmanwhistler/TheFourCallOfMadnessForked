namespace CallOfMadness;

public struct HostRefundResult
{
	public int refundedCI;

	public int refundedAD;

	public int perkCount;

	public int masteryCount;

	public bool AnythingRefunded
	{
		get
		{
			if (refundedCI <= 0 && refundedAD <= 0 && perkCount <= 0)
			{
				return masteryCount > 0;
			}
			return true;
		}
	}
}
