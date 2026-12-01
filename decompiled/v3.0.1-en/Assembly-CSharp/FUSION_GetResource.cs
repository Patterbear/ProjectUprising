using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000682 RID: 1666
[ActionCategory("Fusion AI")]
public class FUSION_GetResource : FsmStateAction
{
	// Token: 0x060033C6 RID: 13254 RVA: 0x00125D10 File Offset: 0x00123F10
	public override void OnEnter()
	{
		GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
		if (ownerDefaultTarget != null)
		{
			this._controller = ownerDefaultTarget.GetComponent<Controller>();
		}
		if (this._controller == null)
		{
			base.Finish();
			return;
		}
		this.GetResourceValue();
		if (!this.everyFrame.Value)
		{
			base.Finish();
		}
	}

	// Token: 0x060033C7 RID: 13255 RVA: 0x00125D7C File Offset: 0x00123F7C
	public override void OnUpdate()
	{
		if (this.everyFrame.Value)
		{
			this.GetResourceValue();
		}
	}

	// Token: 0x060033C8 RID: 13256 RVA: 0x00125D94 File Offset: 0x00123F94
	private void GetResourceValue()
	{
		this.storeValue.Value = this._controller.GetResourceValue(this.resourceType, this.percent.Value);
	}

	// Token: 0x04003BC1 RID: 15297
	public FsmOwnerDefault gameObject;

	// Token: 0x04003BC2 RID: 15298
	public eResourceType resourceType;

	// Token: 0x04003BC3 RID: 15299
	public FsmBool percent;

	// Token: 0x04003BC4 RID: 15300
	public FsmFloat storeValue;

	// Token: 0x04003BC5 RID: 15301
	public FsmBool everyFrame;

	// Token: 0x04003BC6 RID: 15302
	private Controller _controller;
}
