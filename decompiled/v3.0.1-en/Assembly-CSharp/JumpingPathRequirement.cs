using System;
using UnityEngine;

// Token: 0x020001E9 RID: 489
[AbilityRequirement("Jumping Path", "Checks target position can be reached by jumping")]
public class JumpingPathRequirement : AbilityRequirement
{
	// Token: 0x060010B1 RID: 4273 RVA: 0x00085DD0 File Offset: 0x00083FD0
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		if (targetLocation == null)
		{
			failureCode = Ability.eCastResult.TargetInvalid;
			return false;
		}
		Vector3 valueOrDefault = targetLocation.GetValueOrDefault();
		Vector3 position = ability.Owner.transform.position;
		float num = this.width / 2f;
		Vector3 vector = position;
		vector.y += this.clearance + num;
		Vector3 point = vector;
		point.y += this.height;
		Vector3 direction = Vector3.Normalize(valueOrDefault - position);
		float maxDistance = Vector3.Distance(valueOrDefault, position);
		int layerMask = 1 << LayerMask.NameToLayer("Ground") | 1 << LayerMask.NameToLayer("Obstacle") | 1 << LayerMask.NameToLayer("Default");
		RaycastHit raycastHit;
		if (Physics.CapsuleCast(vector, point, num, direction, out raycastHit, maxDistance, layerMask))
		{
			DebugSystem.Log("Unable to find a jumping path to target location.", LogType.Log);
			failureCode = Ability.eCastResult.NoPathToTarget;
			return false;
		}
		return true;
	}

	// Token: 0x04000D6A RID: 3434
	[AbilityRequirementParameter("Clearance")]
	public float clearance = 1f;

	// Token: 0x04000D6B RID: 3435
	[AbilityRequirementParameter("Height")]
	public float height = 2f;

	// Token: 0x04000D6C RID: 3436
	[AbilityRequirementParameter("Width")]
	public float width = 2f;
}
