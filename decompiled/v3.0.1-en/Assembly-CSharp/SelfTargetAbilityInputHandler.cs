using System;
using UnityEngine;

// Token: 0x0200026D RID: 621
[InputHandler(typeof(SelfTargetAbilityInputHandler), AbilityModel.eInputMode.SelfTarget)]
public class SelfTargetAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x0600142A RID: 5162 RVA: 0x00095230 File Offset: 0x00093430
	public SelfTargetAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x0600142B RID: 5163 RVA: 0x00095240 File Offset: 0x00093440
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x0600142C RID: 5164 RVA: 0x00095248 File Offset: 0x00093448
	public void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._readyToCast = true;
	}

	// Token: 0x0600142D RID: 5165 RVA: 0x00095258 File Offset: 0x00093458
	public bool HandleInputEvent(GameEvent e)
	{
		if (this._readyToCast && e is DragFromPlayerGestureStartEvent)
		{
			this._readyToCast = false;
		}
		if (!this._readyToCast && (e is DragFromPlayerGestureEndEvent || e is TwoFingerTouchEndEvent))
		{
			this._readyToCast = true;
		}
		return true;
	}

	// Token: 0x0600142E RID: 5166 RVA: 0x000952AC File Offset: 0x000934AC
	public void Update()
	{
		if (this._readyToCast)
		{
			this._playerController.CastAbility(this._ability.Index, this._playerController.gameObject, new Vector3?(this._playerController.transform.position));
			this._finished = true;
		}
	}

	// Token: 0x0600142F RID: 5167 RVA: 0x00095304 File Offset: 0x00093504
	public void End()
	{
	}

	// Token: 0x06001430 RID: 5168 RVA: 0x00095308 File Offset: 0x00093508
	public void OnAbilityEvent(eEffectEvent eventType)
	{
		if ((eventType & (eEffectEvent.AbilityInterrupt | eEffectEvent.AbilityEnd)) > (eEffectEvent)0)
		{
			this._finished = true;
		}
	}

	// Token: 0x040010D8 RID: 4312
	private bool _finished;

	// Token: 0x040010D9 RID: 4313
	protected PlayerController _playerController;

	// Token: 0x040010DA RID: 4314
	private Ability _ability;

	// Token: 0x040010DB RID: 4315
	private bool _readyToCast;
}
