using System;
using HutongGames.PlayMaker;

// Token: 0x0200067A RID: 1658
[ActionCategory("Fusion AI")]
public class FUSION_GetBestEscapePosition : FsmStateAction
{
	// Token: 0x060033B0 RID: 13232 RVA: 0x0012584C File Offset: 0x00123A4C
	public override void OnEnter()
	{
		this.storePosition.Value = base.Owner.GetComponent<EnemyController>().GetBestEscapePosition();
		if (!this.everyFrame.Value)
		{
			base.Finish();
		}
	}

	// Token: 0x060033B1 RID: 13233 RVA: 0x0012588C File Offset: 0x00123A8C
	public override void OnUpdate()
	{
		if (this.everyFrame.Value)
		{
			this.storePosition.Value = base.Owner.GetComponent<EnemyController>().GetBestEscapePosition();
		}
	}

	// Token: 0x04003BAB RID: 15275
	public FsmVector3 storePosition;

	// Token: 0x04003BAC RID: 15276
	public FsmBool everyFrame;
}
