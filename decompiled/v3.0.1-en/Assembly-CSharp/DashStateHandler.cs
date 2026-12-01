using System;
using UnityEngine;

// Token: 0x0200024C RID: 588
[CharacterStateHandler(eCharacterState.Dash)]
public class DashStateHandler : CharacterStateHandler
{
	// Token: 0x06001380 RID: 4992 RVA: 0x00091E1C File Offset: 0x0009001C
	protected override void Reset()
	{
		base.Reset();
		this._locomotionComponent = null;
		this._previousMaxSpeed = 0f;
		this._previousUpdateSpeedEachFrame = false;
		this._arrivalThresholdRatio = 1f;
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x00091E54 File Offset: 0x00090054
	public void SetDashSpeed(float speed)
	{
		this._locomotionComponent.MaxSpeed = speed;
		this._arrivalThresholdRatio = speed / this._previousMaxSpeed;
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x00091E70 File Offset: 0x00090070
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		this._previousUpdateSpeedEachFrame = base.Character.UpdateSpeedEachFrame;
		base.Character.UpdateSpeedEachFrame = false;
		this._locomotionComponent = (LocomotionComponentAPP)base.Locomotion;
		this._locomotionComponent.GetComponent<NetworkLocomotionComponent>().EnableNetworkSynchronization(false);
		this._locomotionComponent.OverrideHostControl(true);
		this._locomotionComponent.TurnOnAvoidance(false);
		this._previousMaxSpeed = this._locomotionComponent.MaxSpeed;
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x00091EEC File Offset: 0x000900EC
	public override void IssueMoveCommand(Vector3 position)
	{
		EventManager.instance.AddListener<PathTargetReachedEvent>(new EventManager.EventDelegate<PathTargetReachedEvent>(this.OnTargetReached), 0);
		base.Locomotion.Destination = position;
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x00091F14 File Offset: 0x00090114
	public override void Update()
	{
		base.Update();
		this._canInterruptMove = true;
		if (base.Locomotion.PathPending || base.Locomotion.RemainingDistance > base.Locomotion.ArrivalThreshold * this._arrivalThresholdRatio)
		{
			base.AnimController.SetFloat(eCharacterAnimationParameter.Speed, base.Locomotion.CurrentSpeed);
		}
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x00091F78 File Offset: 0x00090178
	private void OnTargetReached(PathTargetReachedEvent evt)
	{
		if (evt.pather == base.Character.gameObject)
		{
			base.Character.transform.position = AStarPathfindingUtils.CalculatePointOnNavMesh(base.Character.transform.position, this._locomotionComponent.Simulator, 0f, null, null);
			base.SetState(eCharacterState.Idle);
		}
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x00091FE8 File Offset: 0x000901E8
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		base.Locomotion.Stop();
		base.Character.UpdateSpeedEachFrame = this._previousUpdateSpeedEachFrame;
		this._locomotionComponent.GetComponent<NetworkLocomotionComponent>().Reset();
		this._locomotionComponent.OverrideHostControl(false);
		this._locomotionComponent.TurnOnAvoidance(true);
		this._locomotionComponent.MaxSpeed = this._previousMaxSpeed;
		EventManager.instance.RemoveListener<PathTargetReachedEvent>(new EventManager.EventDelegate<PathTargetReachedEvent>(this.OnTargetReached));
	}

	// Token: 0x04001055 RID: 4181
	private LocomotionComponentAPP _locomotionComponent;

	// Token: 0x04001056 RID: 4182
	private float _previousMaxSpeed;

	// Token: 0x04001057 RID: 4183
	private bool _previousUpdateSpeedEachFrame;

	// Token: 0x04001058 RID: 4184
	private float _arrivalThresholdRatio = 1f;
}
