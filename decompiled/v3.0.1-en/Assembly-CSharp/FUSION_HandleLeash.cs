using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000652 RID: 1618
[ActionCategory("Fusion AI")]
public class FUSION_HandleLeash : FsmStateAction
{
	// Token: 0x06003346 RID: 13126 RVA: 0x00123FE4 File Offset: 0x001221E4
	public override void OnEnter()
	{
		base.OnEnter();
		EnemyController enemyController = (!(null != base.Owner)) ? null : base.Owner.GetComponent<EnemyController>();
		if (null == enemyController || null == enemyController.ParentSpawnerLoc)
		{
			base.Finish();
			return;
		}
		this._returnPosition = ((!(enemyController.ParentSpawnerLoc.SpawnerLocationWaypoints[0] == null)) ? enemyController.ParentSpawnerLoc.SpawnerLocationWaypoints[0].transform.position : enemyController.ParentSpawnerLoc.transform.position);
		if (enemyController.CharacterModel.overrideLeash)
		{
			this._leashDistanceSq = enemyController.CharacterModel.leashDistance * enemyController.CharacterModel.leashDistance;
		}
		else
		{
			this._leashDistanceSq = GlobalBalanceData.Instance.leashRange * GlobalBalanceData.Instance.leashRange;
		}
		if (this._leashDistanceSq == 0f)
		{
			base.Finish();
		}
	}

	// Token: 0x06003347 RID: 13127 RVA: 0x001240F4 File Offset: 0x001222F4
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this._leashDistanceSq > 0f && (base.Owner.transform.position - this._returnPosition).sqrMagnitude >= this._leashDistanceSq)
		{
			base.Fsm.Event(this.onLeashEvent);
		}
	}

	// Token: 0x04003B41 RID: 15169
	public FsmEvent onLeashEvent;

	// Token: 0x04003B42 RID: 15170
	private Vector3 _returnPosition;

	// Token: 0x04003B43 RID: 15171
	private float _leashDistanceSq;
}
