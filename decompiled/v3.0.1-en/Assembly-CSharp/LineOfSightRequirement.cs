using System;
using UnityEngine;

// Token: 0x020001EA RID: 490
[AbilityRequirement("LOS to Target", "Require a line of sight to the targeted location")]
public class LineOfSightRequirement : AbilityRequirement
{
	// Token: 0x060010B3 RID: 4275 RVA: 0x00085EC4 File Offset: 0x000840C4
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		Vector3 to;
		if (null != target)
		{
			to = target.transform.position;
		}
		else
		{
			if (targetLocation == null)
			{
				failureCode = Ability.eCastResult.TargetInvalid;
				return false;
			}
			to = targetLocation.GetValueOrDefault();
		}
		return CombatController.HasLineOfSight(ability.Owner.transform.position, to, target);
	}
}
