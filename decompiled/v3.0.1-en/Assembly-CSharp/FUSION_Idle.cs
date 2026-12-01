using System;
using HutongGames.PlayMaker;

// Token: 0x02000653 RID: 1619
[ActionCategory("Fusion AI")]
public class FUSION_Idle : FUSION_AIAction
{
	// Token: 0x06003349 RID: 13129 RVA: 0x00124160 File Offset: 0x00122360
	protected override void OnTargetChanged()
	{
		base.OnTargetChanged();
		if (this._aiTarget.Value != null)
		{
			base.Fsm.Event(this.hasTargetEvent);
		}
	}

	// Token: 0x0600334A RID: 13130 RVA: 0x0012419C File Offset: 0x0012239C
	public override void OnEnter()
	{
		base.OnEnter();
		this._controller.CharacterComponent.State = eCharacterState.Idle;
	}

	// Token: 0x0600334B RID: 13131 RVA: 0x001241B8 File Offset: 0x001223B8
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this._aiTarget.Value != null)
		{
			base.Fsm.Event(this.hasTargetEvent);
		}
	}

	// Token: 0x04003B44 RID: 15172
	public FsmEvent hasTargetEvent;
}
