using System;
using HutongGames.PlayMaker;

// Token: 0x020006EA RID: 1770
[ActionCategory("Fusion")]
public class FUSION_TutorialBIEvent : FsmStateAction
{
	// Token: 0x060034D7 RID: 13527 RVA: 0x001298FC File Offset: 0x00127AFC
	public override void OnEnter()
	{
		FusionTelemetry.PostPrologueEvent(this.eventType);
		base.Finish();
	}

	// Token: 0x04003CDB RID: 15579
	public FusionTelemetry.eTutorialEvent eventType;
}
