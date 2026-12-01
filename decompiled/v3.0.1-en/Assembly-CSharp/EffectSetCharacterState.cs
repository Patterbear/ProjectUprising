using System;
using UnityEngine;

// Token: 0x0200050D RID: 1293
public class EffectSetCharacterState : Effect
{
	// Token: 0x06002A92 RID: 10898 RVA: 0x000FB5F0 File Offset: 0x000F97F0
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002A93 RID: 10899 RVA: 0x000FB5FC File Offset: 0x000F97FC
	protected override void Reset()
	{
		base.Reset();
		this._setCharacterStateModel = null;
		this._characterComponent = null;
		this._inState = false;
		this._isFinished = false;
	}

	// Token: 0x170005F2 RID: 1522
	// (get) Token: 0x06002A94 RID: 10900 RVA: 0x000FB62C File Offset: 0x000F982C
	public override bool IsFinished
	{
		get
		{
			return this._isFinished;
		}
	}

	// Token: 0x06002A95 RID: 10901 RVA: 0x000FB634 File Offset: 0x000F9834
	public override void Start()
	{
		this.SetCharacterState(base.Context.Target);
	}

	// Token: 0x06002A96 RID: 10902 RVA: 0x000FB648 File Offset: 0x000F9848
	protected override void UpdateEffect()
	{
		if (this._inState)
		{
			this._inState = (this._characterComponent.State == this._setCharacterStateModel.characterState);
		}
		else
		{
			this._isFinished = (this._characterComponent.State != this._setCharacterStateModel.characterState || this._characterComponent.GetStateHandler<CharacterStateHandler>().AnimController.HasAnimationFinished(0));
		}
	}

	// Token: 0x06002A97 RID: 10903 RVA: 0x000FB6C0 File Offset: 0x000F98C0
	protected override void ApplyToTarget(GameObject target)
	{
		this.SetCharacterState(target);
	}

	// Token: 0x06002A98 RID: 10904 RVA: 0x000FB6CC File Offset: 0x000F98CC
	private void SetCharacterState(GameObject target)
	{
		this._setCharacterStateModel = (base.Model as EffectSetCharacterStateModel);
		this._characterComponent = target.GetComponent<CharacterComponent>();
		this._characterComponent.State = this._setCharacterStateModel.characterState;
		this._inState = false;
		this._isFinished = false;
	}

	// Token: 0x040033D3 RID: 13267
	private EffectSetCharacterStateModel _setCharacterStateModel;

	// Token: 0x040033D4 RID: 13268
	private CharacterComponent _characterComponent;

	// Token: 0x040033D5 RID: 13269
	private bool _inState;

	// Token: 0x040033D6 RID: 13270
	private bool _isFinished;
}
