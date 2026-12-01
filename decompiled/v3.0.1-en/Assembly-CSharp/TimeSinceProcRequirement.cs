using System;
using UnityEngine;

// Token: 0x020001F1 RID: 497
[AbilityRequirement("Time Since Proc", "Check if the caster recently received a proc.")]
public class TimeSinceProcRequirement : AbilityRequirement
{
	// Token: 0x060010C2 RID: 4290 RVA: 0x000862E8 File Offset: 0x000844E8
	public override bool IsValid(Ability ability, GameObject target, Vector3? targetLocation, ref Ability.eCastResult failureCode)
	{
		return ability.OwnerStats.ProcManager.GetTimeSinceLastProc(this.eventType) < this.timeWindow;
	}

	// Token: 0x04000D7B RID: 3451
	[AbilityRequirementParameter("Event")]
	public ProcEvent.eType eventType;

	// Token: 0x04000D7C RID: 3452
	[AbilityRequirementParameter("Time Window")]
	public float timeWindow = 1f;
}
