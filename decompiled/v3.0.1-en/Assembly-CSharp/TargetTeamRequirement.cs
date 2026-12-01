using System;
using UnityEngine;

// Token: 0x020001F0 RID: 496
[AbilityRequirement("Target Team", "Checks the target's team (ally/enemy)")]
public class TargetTeamRequirement : AbilityRequirement
{
	// Token: 0x060010C0 RID: 4288 RVA: 0x00086294 File Offset: 0x00084494
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		this.targetType.teamGroup = this.teamGroup;
		if (target != null && !this.targetType.IsValidTarget(ability.Owner, target))
		{
			failureCode = Ability.eCastResult.TargetInvalid;
			return false;
		}
		return true;
	}

	// Token: 0x04000D79 RID: 3449
	public EffectTargetType targetType;

	// Token: 0x04000D7A RID: 3450
	[AbilityRequirementParameter("Team Group")]
	public EffectTargetType.eTeamGroup teamGroup;
}
