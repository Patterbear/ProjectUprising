using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200068E RID: 1678
[ActionCategory("Fusion AI")]
public class FUSION_LeadTo : FsmStateAction
{
	// Token: 0x060033E5 RID: 13285 RVA: 0x00126474 File Offset: 0x00124674
	public override void OnEnter()
	{
		this._controller = base.Owner.GetComponent<EnemyController>();
	}

	// Token: 0x060033E6 RID: 13286 RVA: 0x00126488 File Offset: 0x00124688
	public override void OnUpdate()
	{
		if (this.led.Value == null)
		{
			return;
		}
		float sqrMagnitude = (this.led.Value.transform.position - this._controller.transform.position).sqrMagnitude;
		if (this.stopped)
		{
			this._controller.transform.rotation = Quaternion.LookRotation(this.led.Value.transform.position - this._controller.transform.position, Vector3.up);
			if (sqrMagnitude <= this.followDistance.Value * this.followDistance.Value)
			{
				this._controller.MoveToPosition(new Vector3?(this.destination.Value), true, false);
				this.stopped = false;
			}
		}
		else if (sqrMagnitude > this.followDistance.Value * this.followDistance.Value)
		{
			this._controller.MoveToPosition(new Vector3?(this.led.Value.transform.position), true, false);
			this._controller.StopLocomotion();
			this.stopped = true;
		}
	}

	// Token: 0x04003BEA RID: 15338
	public FsmGameObject led;

	// Token: 0x04003BEB RID: 15339
	public FsmFloat followDistance;

	// Token: 0x04003BEC RID: 15340
	public FsmVector3 destination;

	// Token: 0x04003BED RID: 15341
	public FsmEvent onTargetReached;

	// Token: 0x04003BEE RID: 15342
	private EnemyController _controller;

	// Token: 0x04003BEF RID: 15343
	private bool stopped = true;
}
