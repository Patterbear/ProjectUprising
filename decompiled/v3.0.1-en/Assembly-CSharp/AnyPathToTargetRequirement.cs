using System;
using UnityEngine;

// Token: 0x020001E7 RID: 487
[AbilityRequirement("Any Path", "Require any nav path to the targeted location, while passing through permeable obstacles")]
public class AnyPathToTargetRequirement : AbilityRequirement
{
	// Token: 0x060010AD RID: 4269 RVA: 0x00085D24 File Offset: 0x00083F24
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		Vector3 dest;
		if (null != target)
		{
			dest = target.transform.position;
		}
		else
		{
			if (targetLocation == null)
			{
				failureCode = Ability.eCastResult.TargetInvalid;
				return false;
			}
			dest = targetLocation.GetValueOrDefault();
		}
		return ability.OwnerLocomotion.CanPathTo(dest);
	}
}
