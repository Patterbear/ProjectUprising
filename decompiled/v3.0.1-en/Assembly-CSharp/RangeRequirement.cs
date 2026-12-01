using System;
using UnityEngine;

// Token: 0x020001EC RID: 492
[AbilityRequirement("Range", "Checks target position against the ability's range")]
public class RangeRequirement : AbilityRequirement
{
	// Token: 0x060010B7 RID: 4279 RVA: 0x00085FC4 File Offset: 0x000841C4
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		if (null != target)
		{
			if (ability.IsInRange(target))
			{
				return true;
			}
			failureCode = Ability.eCastResult.TargetOutOfRange;
			return false;
		}
		else
		{
			if (targetLocation == null)
			{
				failureCode = Ability.eCastResult.TargetInvalid;
				return false;
			}
			if (ability.IsInRange(targetLocation.GetValueOrDefault()))
			{
				return true;
			}
			failureCode = Ability.eCastResult.TargetOutOfRange;
			return false;
		}
	}
}
