using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000678 RID: 1656
[ActionCategory("Fusion AI")]
public class FUSION_Follow : FsmStateAction
{
	// Token: 0x060033A9 RID: 13225 RVA: 0x00125630 File Offset: 0x00123830
	public override void OnEnter()
	{
		this._controller = base.Owner.GetComponent<EnemyController>();
	}

	// Token: 0x060033AA RID: 13226 RVA: 0x00125644 File Offset: 0x00123844
	public override void OnUpdate()
	{
		if (this.followed.Value == null)
		{
			return;
		}
		if ((this.followed.Value.transform.position - this._controller.transform.position).sqrMagnitude > this.followDistance.Value * this.followDistance.Value)
		{
			this._controller.MoveToPosition(new Vector3?(this.followed.Value.transform.position), true, false);
		}
		else if ((this.followed.Value.transform.position - this._controller.transform.position).sqrMagnitude < this.followDistance.Value * this.followDistance.Value)
		{
			this._controller.StopLocomotion();
		}
	}

	// Token: 0x04003BA7 RID: 15271
	public FsmGameObject followed;

	// Token: 0x04003BA8 RID: 15272
	public FsmFloat followDistance;

	// Token: 0x04003BA9 RID: 15273
	private EnemyController _controller;
}
