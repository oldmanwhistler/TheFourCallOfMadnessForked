namespace CallOfMadness;

public struct PerkPurchaseCheck
{
	public bool allowed;

	public PerkBlockReason reason;

	public string detail;

	public string ShortMessage
	{
		get
		{
			string message = Message;
			if (message == null)
			{
				return null;
			}
			int num = message.IndexOf('\n');
			if (num >= 0)
			{
				return message.Substring(0, num);
			}
			return message;
		}
	}

	public string Message => reason switch
	{
		PerkBlockReason.None => null, 
		PerkBlockReason.NoImplant => "No implant.", 
		PerkBlockReason.AlreadyOwned => "Already installed.", 
		PerkBlockReason.MissingPrerequisite => "Requires " + detail + ".", 
		PerkBlockReason.TheFourDisabled => "The Four is disabled in mod settings.", 
		PerkBlockReason.PawnUnavailable => detail, 
		PerkBlockReason.InsufficientCI => "Not enough cortical imprints (" + detail + ").", 
		PerkBlockReason.InsufficientAD => "Not enough adaptive data (" + detail + ").", 
		PerkBlockReason.ArchiveCapacityCI => "Archive capacity too small to process this purchase (" + detail + "). Points alone are not enough - expand the archive.", 
		PerkBlockReason.ArchiveCapacityAD => "Archive capacity too small to process this purchase (" + detail + "). Points alone are not enough - expand the archive.", 
		PerkBlockReason.ConflictingTrait => "Blocked by an existing trait: " + detail + ". The implant will not overwrite a personality it did not build.", 
		PerkBlockReason.MasteryGuard => "This mastery has reached its safety limit.", 
		PerkBlockReason.ServiceHasNoEffect => detail, 
		PerkBlockReason.RequiresAnomaly => "Requires the Anomaly DLC - regeneration only heals while Anomaly is active, the same as it does for ghouls.", 
		PerkBlockReason.CombatLock => detail + "\nThe Four cannot restructure a host mid-fight.", 
		_ => "Unavailable.", 
	};

	public static PerkPurchaseCheck Ok()
	{
		return new PerkPurchaseCheck
		{
			allowed = true,
			reason = PerkBlockReason.None
		};
	}

	public static PerkPurchaseCheck Blocked(PerkBlockReason reason, string detail)
	{
		return new PerkPurchaseCheck
		{
			allowed = false,
			reason = reason,
			detail = detail
		};
	}
}
