using System;
using System.Text;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200064C RID: 1612
[ActionCategory("Fusion AI")]
public class FUSION_Attack : FUSION_AIAction
{
	// Token: 0x17000736 RID: 1846
	// (get) Token: 0x06003326 RID: 13094 RVA: 0x00122EAC File Offset: 0x001210AC
	// (set) Token: 0x06003327 RID: 13095 RVA: 0x00122EB4 File Offset: 0x001210B4
	private bool HasAttackSlot
	{
		get
		{
			return this._hasAttackSlot;
		}
		set
		{
			if (this._hasAttackSlot != value)
			{
				this._hasAttackSlot = value;
				if (!this._hasAttackSlot)
				{
					this._timeToWait = UnityEngine.Random.Range(this.minSlotWanderTime, this.maxSlotWanderTime);
				}
			}
		}
	}

	// Token: 0x06003328 RID: 13096 RVA: 0x00122EEC File Offset: 0x001210EC
	protected override void OnTargetChanged()
	{
		base.OnTargetChanged();
		if (this._aiTarget.Value == null)
		{
			base.Fsm.Event(this.lostTargetEvent);
		}
		else
		{
			base.Fsm.Event(this.newTargetEvent);
		}
	}

	// Token: 0x06003329 RID: 13097 RVA: 0x00122F3C File Offset: 0x0012113C
	public override void OnEnter()
	{
		base.OnEnter();
		EventManager.instance.AddListener<SlotLayerChangedEvent>(new EventManager.EventDelegate<SlotLayerChangedEvent>(this.OnSlotTypeChanged), 0);
		if (this._controller is EnemyController)
		{
			this._enemyController = (EnemyController)this._controller;
			this._enemyController.SetAttackTarget(this._aiTarget.Value, true);
		}
		else
		{
			base.Finish();
		}
	}

	// Token: 0x0600332A RID: 13098 RVA: 0x00122FAC File Offset: 0x001211AC
	public override void OnUpdate()
	{
		base.OnUpdate();
		if (this._controller.CharacterComponent.State == eCharacterState.Idle && this._controller.CharacterComponent.AnimController.IsInCharacterState(new eCharacterAnimationState[1]))
		{
			this._enemyController.SetAttackTarget(this._aiTarget.Value, true);
		}
		if (!this.HasAttackSlot)
		{
			this._timeToWait -= Time.deltaTime;
			if (this._timeToWait <= 0f)
			{
				this._enemyController.MoveToPosition(new Vector3?(this._enemyController.GetBestPatrolPosition(this._aiTarget.Value.transform.position)), true, false);
				this._timeToWait = UnityEngine.Random.Range(this.minSlotWanderTime, this.maxSlotWanderTime);
			}
		}
	}

	// Token: 0x0600332B RID: 13099 RVA: 0x00123084 File Offset: 0x00121284
	public override void GetDescriptionString(StringBuilder sb)
	{
		base.GetDescriptionString(sb);
		sb.AppendLine("AITarget: " + ((!(this._aiTarget.Value == null)) ? this._aiTarget.Value.ToString() : "null"));
		sb.AppendLine("Has Slot: " + this.HasAttackSlot);
	}

	// Token: 0x0600332C RID: 13100 RVA: 0x001230F8 File Offset: 0x001212F8
	public override void OnExit()
	{
		base.OnExit();
		EventManager.instance.RemoveListener<SlotLayerChangedEvent>(new EventManager.EventDelegate<SlotLayerChangedEvent>(this.OnSlotTypeChanged));
		if (this._controller is EnemyController)
		{
			this._enemyController.SetAttackTarget(null, true);
		}
		this.storeLastPosition.Value = base.Owner.transform.position;
	}

	// Token: 0x0600332D RID: 13101 RVA: 0x0012315C File Offset: 0x0012135C
	private void OnSlotTypeChanged(SlotLayerChangedEvent e)
	{
		if (e.character == base.Owner)
		{
			this.HasAttackSlot = e.isAttackSlot;
		}
	}

	// Token: 0x04003B12 RID: 15122
	public FsmEvent newTargetEvent;

	// Token: 0x04003B13 RID: 15123
	public FsmEvent lostTargetEvent;

	// Token: 0x04003B14 RID: 15124
	public float minSlotWanderTime = 3f;

	// Token: 0x04003B15 RID: 15125
	public float maxSlotWanderTime = 5f;

	// Token: 0x04003B16 RID: 15126
	public FsmVector3 storeLastPosition;

	// Token: 0x04003B17 RID: 15127
	private EnemyController _enemyController;

	// Token: 0x04003B18 RID: 15128
	private bool _hasAttackSlot;

	// Token: 0x04003B19 RID: 15129
	private float _timeToWait;
}
