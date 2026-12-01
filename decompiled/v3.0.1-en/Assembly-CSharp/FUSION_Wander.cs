using System;
using System.Text;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000657 RID: 1623
[ActionCategory("Fusion AI")]
public class FUSION_Wander : FUSION_AIAction
{
	// Token: 0x06003358 RID: 13144 RVA: 0x00124574 File Offset: 0x00122774
	protected override void OnTargetChanged()
	{
		base.OnTargetChanged();
		if (this._aiTarget.Value != null)
		{
			base.Fsm.Event(this.hasTargetEvent);
		}
	}

	// Token: 0x06003359 RID: 13145 RVA: 0x001245B0 File Offset: 0x001227B0
	public override void OnEnter()
	{
		base.OnEnter();
		this._enemyController = (EnemyController)this._controller;
		this._timeToWait = UnityEngine.Random.Range(this.minTimeBetweenEachMove, this.maxTimeBetweenEachMove);
		this._controller.CharacterComponent.State = eCharacterState.Idle;
	}

	// Token: 0x0600335A RID: 13146 RVA: 0x001245FC File Offset: 0x001227FC
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this._aiTarget.Value != null)
		{
			base.Fsm.Event(this.hasTargetEvent);
		}
		this._timeToWait -= Time.deltaTime;
		if (this._timeToWait <= 0f)
		{
			this._timeToWait = UnityEngine.Random.Range(this.minTimeBetweenEachMove, this.maxTimeBetweenEachMove);
			float f = UnityEngine.Random.Range(0f, 6.2831855f);
			Vector2 vector = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * UnityEngine.Random.Range(this.minWanderRadius, this.maxWanderRadius);
			this._latestDestination = this.idleCenterPosition.Value + new Vector3(vector.x, 0f, vector.y);
			this._enemyController.MoveToPosition(new Vector3?(this._latestDestination), true, false);
		}
	}

	// Token: 0x0600335B RID: 13147 RVA: 0x001246F0 File Offset: 0x001228F0
	public override void GetDescriptionString(StringBuilder sb)
	{
		base.GetDescriptionString(sb);
		sb.AppendLine("Wander Center: " + this.idleCenterPosition.Value);
		sb.AppendLine("Latest Destination: " + this._latestDestination);
	}

	// Token: 0x0600335C RID: 13148 RVA: 0x00124744 File Offset: 0x00122944
	public override void OnExit()
	{
		base.OnExit();
		this._controller.Targeting.SetMovementTarget(null, true, false);
	}

	// Token: 0x04003B4E RID: 15182
	public FsmEvent hasTargetEvent;

	// Token: 0x04003B4F RID: 15183
	public float minTimeBetweenEachMove = 3f;

	// Token: 0x04003B50 RID: 15184
	public float maxTimeBetweenEachMove = 5f;

	// Token: 0x04003B51 RID: 15185
	public float minWanderRadius;

	// Token: 0x04003B52 RID: 15186
	public float maxWanderRadius = 5f;

	// Token: 0x04003B53 RID: 15187
	public FsmVector3 idleCenterPosition;

	// Token: 0x04003B54 RID: 15188
	private EnemyController _enemyController;

	// Token: 0x04003B55 RID: 15189
	private float _timeToWait;

	// Token: 0x04003B56 RID: 15190
	private Vector3 _latestDestination;
}
