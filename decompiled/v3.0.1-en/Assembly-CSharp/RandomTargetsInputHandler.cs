using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200026B RID: 619
[InputHandler(typeof(RandomTargetsInputHandler), AbilityModel.eInputMode.RandomTargets, DoesHandleTargetValidation = true, DoesIgnoreHitEvent = true)]
public class RandomTargetsInputHandler : LocationAbilityInputHandler
{
	// Token: 0x0600141B RID: 5147 RVA: 0x00094DD8 File Offset: 0x00092FD8
	public RandomTargetsInputHandler(Ability ability) : base(ability)
	{
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x0600141C RID: 5148 RVA: 0x00094DE4 File Offset: 0x00092FE4
	public float TickTime
	{
		get
		{
			return this._ability.Model.randomTargetInputData.tickRate;
		}
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x00094DFC File Offset: 0x00092FFC
	public override void Start(PlayerController controller)
	{
		base.Start(controller);
		this._animController = this._characterComponent.AnimController;
		this._animController.OnHitEvent += this.OnHitEvent;
		this._selfCast = this._ability.Model.randomTargetInputData.useSelf;
	}

	// Token: 0x0600141E RID: 5150 RVA: 0x00094E54 File Offset: 0x00093054
	public override bool HandleInputEvent(GameEvent e)
	{
		if (this._selfCast)
		{
			return false;
		}
		if (!(e is AbilityButtonEvent))
		{
			return base.HandleInputEvent(e);
		}
		AbilityButtonEvent abilityButtonEvent = e as AbilityButtonEvent;
		if (abilityButtonEvent.Type == AbilityButtonEvent.eType.Press)
		{
			this._rangeTestPercent = 1f;
			base.CastAtLocation(this._characterComponent.transform.position, false);
			return true;
		}
		return false;
	}

	// Token: 0x0600141F RID: 5151 RVA: 0x00094EC0 File Offset: 0x000930C0
	public void OnHitEvent()
	{
		if (!this._hasStarted)
		{
			this.Fire();
			this._hasStarted = true;
		}
	}

	// Token: 0x06001420 RID: 5152 RVA: 0x00094EDC File Offset: 0x000930DC
	public override void Update()
	{
		if (this._hasStarted && this.TickTime > 0f && this._hasStarted && Time.time >= this._nextTickTime)
		{
			this.Fire();
		}
		if (this._selfCast)
		{
			this._selfCast = false;
			base.CastAtLocation(this._characterComponent.transform.position, false);
		}
	}

	// Token: 0x06001421 RID: 5153 RVA: 0x00094F50 File Offset: 0x00093150
	public override void OnAbilityEvent(eEffectEvent eventType)
	{
		if (eventType == eEffectEvent.AbilityEnd || eventType == eEffectEvent.AbilityInterrupt)
		{
			this._finished = true;
		}
	}

	// Token: 0x06001422 RID: 5154 RVA: 0x00094F70 File Offset: 0x00093170
	private void Fire()
	{
		List<Vector3> list = this.FetchTargets(this._characterComponent.transform.position);
		for (int i = 0; i < list.Count; i++)
		{
			Vector3 value = list[i];
			this._playerController.ApplyAbility(this._ability.Index, null, new Vector3?(value));
		}
		this._nextTickTime = Time.time + this.TickTime;
	}

	// Token: 0x06001423 RID: 5155 RVA: 0x00094FE4 File Offset: 0x000931E4
	private void Finish()
	{
		this._animController.OnHitEvent -= this.OnHitEvent;
		this._finished = true;
		this._playerController.EndAbility(this._ability.Index);
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x00095028 File Offset: 0x00093228
	protected override void CastAndFinish(Vector3 location)
	{
		if (!this._ability.IsInRange(location))
		{
			return;
		}
		this._playerController.CastAbility(this._ability.Index, null, new Vector3?(location));
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x00095064 File Offset: 0x00093264
	private List<Vector3> FetchTargets(Vector3 centerPosition)
	{
		return AStarPathfindingUtils.GetRandomPointsOnNavmesh(centerPosition, UnityEngine.Random.Range(this._ability.Model.randomTargetInputData.minPositions, this._ability.Model.randomTargetInputData.maxPositions), this._ability.Model.range, this._ability.Model.secondaryRange, this._ability.Model.randomTargetInputData.minDistanceBetweenPoints);
	}

	// Token: 0x040010D2 RID: 4306
	private AnimationController _animController;

	// Token: 0x040010D3 RID: 4307
	private bool _hasStarted;

	// Token: 0x040010D4 RID: 4308
	private float _nextTickTime;

	// Token: 0x040010D5 RID: 4309
	private bool _selfCast;
}
