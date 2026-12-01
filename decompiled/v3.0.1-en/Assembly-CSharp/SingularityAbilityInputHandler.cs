using System;
using UnityEngine;

// Token: 0x0200026F RID: 623
[InputHandler(typeof(SingularityAbilityInputHandler), AbilityModel.eInputMode.Singularity)]
public class SingularityAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x0600143A RID: 5178 RVA: 0x00095658 File Offset: 0x00093858
	public SingularityAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x0600143B RID: 5179 RVA: 0x00095668 File Offset: 0x00093868
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x0600143C RID: 5180 RVA: 0x00095670 File Offset: 0x00093870
	public void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._character = this._playerController.GetComponent<CharacterComponent>();
	}

	// Token: 0x0600143D RID: 5181 RVA: 0x0009568C File Offset: 0x0009388C
	public bool HandleInputEvent(GameEvent e)
	{
		if (e is TouchUpdateEvent)
		{
			if (this._ability.State == Ability.eState.Inactive || this._ability.State == Ability.eState.PreparingToCast)
			{
				this._character.FaceToward((e as TouchUpdateEvent).groundPosition, true);
				this._ability.UpdatePreparingTarget((e as TouchUpdateEvent).groundPosition);
			}
			else if (this._ability.State == Ability.eState.InProgress || this._ability.State == Ability.eState.WindDown)
			{
				this._playerController.InterruptAbility();
				return false;
			}
		}
		else if (e is TouchEndEvent)
		{
			if (this._ability.State == Ability.eState.Inactive || this._ability.State == Ability.eState.PreparingToCast)
			{
				this._playerController.CastAbility(this._ability.Index, null, new Vector3?((e as TouchEndEvent).groundPosition));
			}
		}
		else if (e is TapEvent)
		{
			if (this._ability.State == Ability.eState.Inactive || this._ability.State == Ability.eState.PreparingToCast)
			{
				this._character.FaceToward((e as TapEvent).groundPosition, true);
				this._ability.UpdatePreparingTarget((e as TapEvent).groundPosition);
				this._playerController.CastAbility(this._ability.Index, null, new Vector3?((e as TapEvent).groundPosition));
			}
			else if (this._ability.State == Ability.eState.InProgress || this._ability.State == Ability.eState.WindDown)
			{
				this._playerController.InterruptAbility();
				return false;
			}
		}
		else if (e is AbilityButtonEvent && (e as AbilityButtonEvent).Type == AbilityButtonEvent.eType.Release && UserData.ControlScheme != VpadInput.eControlScheme.TouchOnly && this._playerController.VpadInput != null && this._playerController.VpadInput.JoystickPosition != null)
		{
			this._character.FaceToward(this._playerController.Targeting.MovementTarget.Value, true);
			this._ability.UpdatePreparingTarget(this._playerController.Targeting.MovementTarget.Value);
			this._playerController.CastAbility(this._ability.Index, null, this._playerController.Targeting.MovementTarget);
		}
		return true;
	}

	// Token: 0x0600143E RID: 5182 RVA: 0x00095904 File Offset: 0x00093B04
	public void Update()
	{
		if (UserData.ControlScheme != VpadInput.eControlScheme.TouchOnly && this._playerController.VpadInput != null && this._playerController.VpadInput.JoystickPosition != null)
		{
			this._character.FaceToward(this._playerController.Targeting.MovementTarget.Value, true);
			this._ability.UpdatePreparingTarget(this._playerController.Targeting.MovementTarget.Value);
		}
	}

	// Token: 0x0600143F RID: 5183 RVA: 0x00095998 File Offset: 0x00093B98
	public void End()
	{
	}

	// Token: 0x06001440 RID: 5184 RVA: 0x0009599C File Offset: 0x00093B9C
	public void OnAbilityEvent(eEffectEvent eventType)
	{
		if (eventType == eEffectEvent.AbilityEnd)
		{
			this._finished = true;
		}
	}

	// Token: 0x040010E1 RID: 4321
	private bool _finished;

	// Token: 0x040010E2 RID: 4322
	private PlayerController _playerController;

	// Token: 0x040010E3 RID: 4323
	private CharacterComponent _character;

	// Token: 0x040010E4 RID: 4324
	private Ability _ability;

	// Token: 0x040010E5 RID: 4325
	private Vector3 vpadTarget;
}
