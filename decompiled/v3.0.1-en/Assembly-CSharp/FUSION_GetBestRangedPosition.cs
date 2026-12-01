using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200067C RID: 1660
[ActionCategory("Fusion AI")]
public class FUSION_GetBestRangedPosition : FsmStateAction
{
	// Token: 0x060033B5 RID: 13237 RVA: 0x0012591C File Offset: 0x00123B1C
	public override void OnEnter()
	{
		this._targetController = base.Owner.GetComponent<EnemyController>();
		this.ExecuteAction();
		if (!this.everyFrame.Value)
		{
			base.Finish();
		}
	}

	// Token: 0x060033B6 RID: 13238 RVA: 0x00125958 File Offset: 0x00123B58
	private void ExecuteAction()
	{
		Vector3 value = default(Vector3);
		this.wasAssigned.Value = this._targetController.GetBestRangedPosition(this.targetPosition.Value, out value);
		if (this.wasAssigned.Value)
		{
			this.storePosition.Value = value;
		}
	}

	// Token: 0x060033B7 RID: 13239 RVA: 0x001259AC File Offset: 0x00123BAC
	public override void OnUpdate()
	{
		this.ExecuteAction();
	}

	// Token: 0x04003BAF RID: 15279
	[RequiredField]
	public FsmVector3 targetPosition;

	// Token: 0x04003BB0 RID: 15280
	public FsmVector3 storePosition;

	// Token: 0x04003BB1 RID: 15281
	public FsmBool wasAssigned;

	// Token: 0x04003BB2 RID: 15282
	public FsmBool everyFrame;

	// Token: 0x04003BB3 RID: 15283
	private EnemyController _targetController;
}
