using System;
using UnityEngine;

// Token: 0x020001EB RID: 491
[AbilityRequirement("Straight Path", "Require a straight line path to the targeted location")]
public class PathToTargetRequirement : AbilityRequirement
{
	// Token: 0x060010B5 RID: 4277 RVA: 0x00085F2C File Offset: 0x0008412C
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		Vector3 vector;
		if (null != target)
		{
			vector = target.transform.position;
		}
		else
		{
			if (targetLocation == null)
			{
				failureCode = Ability.eCastResult.TargetInvalid;
				return false;
			}
			vector = targetLocation.GetValueOrDefault();
		}
		Vector3 position = ability.Owner.transform.position;
		Vector3 v = AStarPathfindingUtils.CalculateExitPoint(ref position, vector, ability.OwnerLocomotion.Simulator, true);
		float distSqXZ = GameUtils.GetDistSqXZ(position, vector);
		float distSqXZ2 = GameUtils.GetDistSqXZ(position, v);
		if (distSqXZ2 < distSqXZ)
		{
			failureCode = Ability.eCastResult.NoPathToTarget;
			return false;
		}
		return true;
	}
}
