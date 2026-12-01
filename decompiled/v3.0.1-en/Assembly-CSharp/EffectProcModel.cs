using System;
using System.Collections.Generic;

// Token: 0x02000537 RID: 1335
[EffectModel(typeof(EffectProc), typeof(StatsComponent), "Proc Effect", "Casts its effects after an event is received.", "9A4EAE")]
[Serializable]
public class EffectProcModel : EffectModel
{
	// Token: 0x0400347F RID: 13439
	[Parameter("Events", "")]
	public List<ProcEvent.eType> procEvents;

	// Token: 0x04003480 RID: 13440
	[Parameter("Anim Event Index (optional)", "")]
	public int animEventIndex;

	// Token: 0x04003481 RID: 13441
	[Parameter("Condition (optional)", "")]
	public ConditionComponent.eCondition condition;

	// Token: 0x04003482 RID: 13442
	[Parameter("Buff (optional)", "")]
	public EffectBuff.eEditorBuffType buff;

	// Token: 0x04003483 RID: 13443
	[Parameter("DoT (optional)", "")]
	public EffectDoT.eType dot;

	// Token: 0x04003484 RID: 13444
	[Parameter("Charges", "")]
	public int charges = -1;

	// Token: 0x04003485 RID: 13445
	[Parameter("Effect Target", "")]
	public EffectProcModel.eTargetType effectTarget;

	// Token: 0x04003486 RID: 13446
	[AutoEditIgnore]
	[Parameter("Effect", "")]
	public EffectModel effect;

	// Token: 0x04003487 RID: 13447
	[Parameter("Charge Effect", "")]
	[AutoEditIgnore]
	public EffectModel effectCharge;

	// Token: 0x04003488 RID: 13448
	[Parameter("Proc Cooldown", "")]
	public float procCooldown;

	// Token: 0x02000538 RID: 1336
	public enum eTargetType
	{
		// Token: 0x0400348A RID: 13450
		Source,
		// Token: 0x0400348B RID: 13451
		ProcSource,
		// Token: 0x0400348C RID: 13452
		ProcTarget
	}
}
