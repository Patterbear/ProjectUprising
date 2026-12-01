using System;
using HutongGames.PlayMaker;

// Token: 0x02000665 RID: 1637
[ActionCategory("Fusion AI")]
public class FUSION_CanMove : FsmStateAction
{
	// Token: 0x0600337A RID: 13178 RVA: 0x00124BAC File Offset: 0x00122DAC
	public override void OnEnter()
	{
		this._enemyController = base.Owner.GetComponent<EnemyController>();
		if (this._enemyController == null)
		{
			base.Finish();
			return;
		}
		this.CheckCondition();
		if (!this.everyFrame.Value)
		{
			base.Finish();
		}
	}

	// Token: 0x0600337B RID: 13179 RVA: 0x00124C00 File Offset: 0x00122E00
	public override void OnUpdate()
	{
		if (this.everyFrame.Value)
		{
			this.CheckCondition();
		}
		else
		{
			base.Finish();
		}
	}

	// Token: 0x0600337C RID: 13180 RVA: 0x00124C24 File Offset: 0x00122E24
	private void CheckCondition()
	{
		bool flag = this._enemyController.CanMove();
		this.storeResult.Value = flag;
		base.Fsm.Event((!flag) ? this.callOnFalse : this.callOnTrue);
	}

	// Token: 0x04003B6E RID: 15214
	public FsmBool storeResult;

	// Token: 0x04003B6F RID: 15215
	public FsmBool everyFrame;

	// Token: 0x04003B70 RID: 15216
	public FsmEvent callOnTrue;

	// Token: 0x04003B71 RID: 15217
	public FsmEvent callOnFalse;

	// Token: 0x04003B72 RID: 15218
	private EnemyController _enemyController;
}
