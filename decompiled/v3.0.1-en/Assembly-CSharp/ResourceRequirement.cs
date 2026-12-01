using System;
using UnityEngine;

// Token: 0x020001ED RID: 493
[AbilityRequirement("Resource", "Checks if the caster has the resources to cast")]
public class ResourceRequirement : AbilityRequirement
{
	// Token: 0x060010B9 RID: 4281 RVA: 0x00086024 File Offset: 0x00084224
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		bool flag;
		switch (this.direction)
		{
		case eResourceRequirementType.GreaterThanOrEqual:
			flag = ability.OwnerStats.HasGreaterThanOrEqual(this.type, this.amount, this.treatAmountAsPercent);
			break;
		case eResourceRequirementType.LessThanOrEqual:
			flag = ability.OwnerStats.HasLessThanOrEqual(this.type, this.amount, this.treatAmountAsPercent);
			break;
		case eResourceRequirementType.Equals:
			flag = ability.OwnerStats.HasEqualTo(this.type, this.amount, this.treatAmountAsPercent);
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			if (this.type == eResourceType.Energy || this.type == eResourceType.Mana)
			{
				failureCode = Ability.eCastResult.ResourcesWrongMana;
			}
			else if (this.type == eResourceType.Health)
			{
				failureCode = Ability.eCastResult.ResourcesWrongHealth;
			}
		}
		return flag;
	}

	// Token: 0x04000D6D RID: 3437
	[AbilityRequirementParameter("Resource Type")]
	public eResourceType type;

	// Token: 0x04000D6E RID: 3438
	[AbilityRequirementParameter("Direction")]
	public eResourceRequirementType direction;

	// Token: 0x04000D6F RID: 3439
	[AbilityRequirementParameter("Amount")]
	public float amount;

	// Token: 0x04000D70 RID: 3440
	[AbilityRequirementParameter("Treat Amount As Percent")]
	public bool treatAmountAsPercent;
}
