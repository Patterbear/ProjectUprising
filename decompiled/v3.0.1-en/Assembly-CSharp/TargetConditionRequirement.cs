using System;
using UnityEngine;

// Token: 0x020001EE RID: 494
[AbilityRequirement("Target or Source Has Condition", "Checks for a condition on the target or source")]
public class TargetConditionRequirement : AbilityRequirement
{
	// Token: 0x060010BB RID: 4283 RVA: 0x0008610C File Offset: 0x0008430C
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		GameObject owner;
		if (this.ownerType == eOwnerType.Target)
		{
			if (target == null)
			{
				failureCode = Ability.eCastResult.TargetInvalid;
				return false;
			}
			owner = target;
		}
		else
		{
			owner = ability.Owner;
		}
		if (this.IsValidCondition(ability, owner))
		{
			return true;
		}
		failureCode = Ability.eCastResult.TargetInvalid;
		return false;
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x0008615C File Offset: 0x0008435C
	private bool IsValidCondition(Ability ability, GameObject owner)
	{
		if (owner == null)
		{
			return false;
		}
		ConditionComponent component = owner.GetComponent<ConditionComponent>();
		if (component == null)
		{
			return false;
		}
		bool flag = false;
		switch (this.statusType)
		{
		case eTargetConditionRequirementType.Buff:
			flag = component.HasBuffOfType(this.buffType);
			break;
		case eTargetConditionRequirementType.Condition:
			flag = component.HasConditionOfType(this.conditionType);
			break;
		case eTargetConditionRequirementType.DoT:
			flag = component.HasDoTOfType(this.dotType);
			break;
		}
		return this.hasCondition == flag;
	}

	// Token: 0x04000D71 RID: 3441
	[AbilityRequirementParameter("Owner Type")]
	public eOwnerType ownerType;

	// Token: 0x04000D72 RID: 3442
	[AbilityRequirementParameter("Has Condition")]
	public bool hasCondition = true;

	// Token: 0x04000D73 RID: 3443
	[AbilityRequirementParameter("Condition Type")]
	public eTargetConditionRequirementType statusType;

	// Token: 0x04000D74 RID: 3444
	public EffectBuff.eEditorBuffType buffType;

	// Token: 0x04000D75 RID: 3445
	public ConditionComponent.eCondition conditionType;

	// Token: 0x04000D76 RID: 3446
	public EffectDoT.eType dotType;
}
