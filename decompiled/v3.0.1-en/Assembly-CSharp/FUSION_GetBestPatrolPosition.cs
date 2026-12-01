using System;
using HutongGames.PlayMaker;

// Token: 0x0200067B RID: 1659
[ActionCategory("Fusion AI")]
public class FUSION_GetBestPatrolPosition : FsmStateAction
{
	// Token: 0x060033B3 RID: 13235 RVA: 0x001258CC File Offset: 0x00123ACC
	public override void OnEnter()
	{
		EnemyController component = base.Owner.GetComponent<EnemyController>();
		if (component != null)
		{
			this.storeResult.Value = component.GetBestPatrolPosition(this.targetPosition.Value);
		}
		base.Finish();
	}

	// Token: 0x04003BAD RID: 15277
	public FsmVector3 targetPosition;

	// Token: 0x04003BAE RID: 15278
	public FsmVector3 storeResult;
}
