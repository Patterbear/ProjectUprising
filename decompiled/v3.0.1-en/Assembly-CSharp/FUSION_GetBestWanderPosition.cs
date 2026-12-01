using System;
using HutongGames.PlayMaker;

// Token: 0x0200064F RID: 1615
[ActionCategory("Fusion AI")]
public class FUSION_GetBestWanderPosition : FsmStateAction
{
	// Token: 0x06003339 RID: 13113 RVA: 0x00123B94 File Offset: 0x00121D94
	public override void OnEnter()
	{
		base.OnEnter();
		this._enemyController = base.Owner.GetComponent<EnemyController>();
		this.FindPosition();
		if (!this.everyFrame.Value)
		{
			base.Finish();
		}
	}

	// Token: 0x0600333A RID: 13114 RVA: 0x00123BD4 File Offset: 0x00121DD4
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this.everyFrame.Value)
		{
			this.FindPosition();
		}
		else
		{
			base.Finish();
		}
	}

	// Token: 0x0600333B RID: 13115 RVA: 0x00123C00 File Offset: 0x00121E00
	private void FindPosition()
	{
		this.storeResult.Value = this._enemyController.GetBestWanderPosition(this.aroundPosition.Value, this.maxRadius.Value, this.minRadius.Value);
	}

	// Token: 0x04003B30 RID: 15152
	public FsmVector3 aroundPosition;

	// Token: 0x04003B31 RID: 15153
	public FsmFloat maxRadius;

	// Token: 0x04003B32 RID: 15154
	public FsmFloat minRadius;

	// Token: 0x04003B33 RID: 15155
	public FsmVector3 storeResult;

	// Token: 0x04003B34 RID: 15156
	public FsmBool everyFrame;

	// Token: 0x04003B35 RID: 15157
	private EnemyController _enemyController;
}
