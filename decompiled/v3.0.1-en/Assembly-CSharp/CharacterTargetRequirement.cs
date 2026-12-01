using System;
using UnityEngine;

// Token: 0x020001E8 RID: 488
[AbilityRequirement("Character Target", "Require a character to be targeted")]
public class CharacterTargetRequirement : AbilityRequirement
{
	// Token: 0x060010AF RID: 4271 RVA: 0x00085D84 File Offset: 0x00083F84
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		if (target == null)
		{
			failureCode = Ability.eCastResult.TargetInvalid;
			return false;
		}
		return target.GetComponent<StatsComponent>() != null;
	}
}
