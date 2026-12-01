using System;
using UnityEngine;

// Token: 0x020001E1 RID: 481
[Serializable]
public abstract class AbilityRequirement : ScriptableObject
{
	// Token: 0x17000264 RID: 612
	// (get) Token: 0x0600108E RID: 4238 RVA: 0x00085A50 File Offset: 0x00083C50
	// (set) Token: 0x0600108F RID: 4239 RVA: 0x00085A58 File Offset: 0x00083C58
	public int? ChangeToType { get; set; }

	// Token: 0x06001090 RID: 4240 RVA: 0x00085A64 File Offset: 0x00083C64
	public virtual bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		failureCode = Ability.eCastResult.TargetInvalid;
		return false;
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00085A6C File Offset: 0x00083C6C
	public static AbilityRequirementAttribute GetAbilityRequirementAttribute(Type t)
	{
		return (AbilityRequirementAttribute)GameUtils.GetAttributeOfType(t.GetCustomAttributes(true), typeof(AbilityRequirementAttribute));
	}

	// Token: 0x04000D5A RID: 3418
	private Type _requirementType;
}
