using System;
using UnityEngine;

// Token: 0x020001EF RID: 495
[AbilityRequirement("Distance", "Checks whether the target/target location satisfies the specified comparison.")]
public class TargetDistanceRequirement : AbilityRequirement
{
	// Token: 0x060010BE RID: 4286 RVA: 0x000861FC File Offset: 0x000843FC
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		Vector3 position;
		if (null != target)
		{
			position = target.transform.position;
		}
		else
		{
			if (targetLocation == null)
			{
				failureCode = Ability.eCastResult.TargetInvalid;
				return false;
			}
			position = targetLocation.Value;
		}
		if (ValueComparison.Evaluate((position - ability.Owner.transform.position).sqrMagnitude, this.value * this.value, this.compType, 0f))
		{
			return true;
		}
		failureCode = Ability.eCastResult.TargetOutOfRange;
		return false;
	}

	// Token: 0x04000D77 RID: 3447
	[AbilityRequirementParameter("Comparison Type")]
	public ValueComparison.eComparisonType compType;

	// Token: 0x04000D78 RID: 3448
	[AbilityRequirementParameter("Value")]
	public float value;
}
