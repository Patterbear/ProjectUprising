using System;
using HutongGames.PlayMaker;

// Token: 0x02000686 RID: 1670
[ActionCategory("Fusion AI")]
public class FUSION_HandleSlot : FsmStateAction
{
	// Token: 0x060033D0 RID: 13264 RVA: 0x00125F68 File Offset: 0x00124168
	public override void OnEnter()
	{
		base.OnEnter();
		this._hasSlot = false;
		if (this.target != null && !this.target.IsNone)
		{
			this._controller = base.Owner.GetComponent<EnemyController>();
			this._hasSlot = this._controller.HasSlotForTarget(this.target.Value);
			return;
		}
		base.Finish();
	}

	// Token: 0x060033D1 RID: 13265 RVA: 0x00125FD8 File Offset: 0x001241D8
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this._controller.Targeting.AttackTarget != null && !this._controller.HasRequestedSlotForTarget(this.target.Value))
		{
			this._controller.RequestSlot(this.target.Value);
		}
		bool flag = this._controller.HasSlot();
		if (this._hasSlot && !flag)
		{
			base.Fsm.Event(this.onLostSlot);
		}
		else if (!this._hasSlot && flag)
		{
			base.Fsm.Event(this.onGotSlot);
		}
		this._hasSlot = flag;
	}

	// Token: 0x04003BCE RID: 15310
	public FsmGameObject target;

	// Token: 0x04003BCF RID: 15311
	public FsmEvent onLostSlot;

	// Token: 0x04003BD0 RID: 15312
	public FsmEvent onGotSlot;

	// Token: 0x04003BD1 RID: 15313
	private EnemyController _controller;

	// Token: 0x04003BD2 RID: 15314
	private bool _hasSlot;
}
