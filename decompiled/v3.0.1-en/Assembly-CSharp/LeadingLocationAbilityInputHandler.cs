using System;
using UnityEngine;

// Token: 0x02000258 RID: 600
[InputHandler(typeof(LeadingLocationAbilityInputHandler), AbilityModel.eInputMode.LeadingLocation, DoesStartOnButtonPress = true)]
public class LeadingLocationAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x060013C3 RID: 5059 RVA: 0x00092E6C File Offset: 0x0009106C
	public LeadingLocationAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x060013C4 RID: 5060 RVA: 0x00092E7C File Offset: 0x0009107C
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x00092E84 File Offset: 0x00091084
	public virtual void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._characterComponent = this._playerController.GetComponent<CharacterComponent>();
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x00092EA0 File Offset: 0x000910A0
	public virtual bool HandleInputEvent(GameEvent e)
	{
		return true;
	}

	// Token: 0x060013C7 RID: 5063 RVA: 0x00092EA4 File Offset: 0x000910A4
	public virtual void Update()
	{
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x00092EA8 File Offset: 0x000910A8
	public void End()
	{
	}

	// Token: 0x060013C9 RID: 5065 RVA: 0x00092EAC File Offset: 0x000910AC
	public virtual void OnAbilityEvent(eEffectEvent eventType)
	{
	}

	// Token: 0x060013CA RID: 5066 RVA: 0x00092EB0 File Offset: 0x000910B0
	private void UpdateTargetLocation(Vector3 location)
	{
		this._ability.UpdatePreparingTarget(location);
		if (location != Vector3.zero)
		{
			this._characterComponent.FaceToward(location, false);
		}
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x00092EDC File Offset: 0x000910DC
	protected void CastAtLocation(Vector3 location, bool exactTarget = false)
	{
		if (exactTarget)
		{
			this.TryCasting(location, location, true);
			return;
		}
		if (this._rangeTestPercent <= -1f)
		{
			return;
		}
		if (this._rangeTestPercent <= 0f)
		{
			this.TryCasting(this._characterComponent.transform.position, location, true);
			this._rangeTestPercent = -1f;
			return;
		}
		Vector3 position = this._characterComponent.transform.position;
		float num = (location - position).magnitude;
		num = Mathf.Min(num, this._ability.Model.range);
		Vector3 to = position + this._characterComponent.transform.forward * num * this._rangeTestPercent;
		Vector3 location2 = AStarPathfindingUtils.CalculateExitPointOfNavMeshOptimized(ref position, to, true, null);
		this.TryCasting(location2, location, true);
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x00092FBC File Offset: 0x000911BC
	protected virtual void TryCasting(Vector3 location, Vector3 originalTarget, bool allowRetry = true)
	{
		if (this._finished)
		{
			return;
		}
		this._characterComponent.FaceToward(location, true);
		this._ability.UpdatePreparingTarget(location);
		Ability.eCastResult eCastResult = this._ability.IsValidTarget(null, new Vector3?(location));
		if (eCastResult == Ability.eCastResult.ReadyToCast)
		{
			this.CastAndFinish(location);
		}
		else if (allowRetry && (eCastResult == Ability.eCastResult.TargetOutOfRange || eCastResult == Ability.eCastResult.NoPathToTarget || eCastResult == Ability.eCastResult.TargetInvalid))
		{
			this._rangeTestPercent -= 0.2f;
			this.CastAtLocation(originalTarget, false);
		}
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x0009304C File Offset: 0x0009124C
	protected virtual void CastAndFinish(Vector3 location)
	{
		this._playerController.CastAbility(this._ability.Index, null, new Vector3?(location));
		this._finished = true;
	}

	// Token: 0x0400106F RID: 4207
	protected bool _finished;

	// Token: 0x04001070 RID: 4208
	protected PlayerController _playerController;

	// Token: 0x04001071 RID: 4209
	protected CharacterComponent _characterComponent;

	// Token: 0x04001072 RID: 4210
	protected Ability _ability;

	// Token: 0x04001073 RID: 4211
	protected float _rangeTestPercent;
}
