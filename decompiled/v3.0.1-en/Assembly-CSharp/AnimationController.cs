using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x020001F4 RID: 500
public class AnimationController : MonoBehaviour
{
	// Token: 0x14000003 RID: 3
	// (add) Token: 0x060010CA RID: 4298 RVA: 0x00086494 File Offset: 0x00084694
	// (remove) Token: 0x060010CB RID: 4299 RVA: 0x000864B0 File Offset: 0x000846B0
	public event Action<eAnimationEvent> OnAnimationEvent;

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x060010CC RID: 4300 RVA: 0x000864CC File Offset: 0x000846CC
	// (remove) Token: 0x060010CD RID: 4301 RVA: 0x000864E8 File Offset: 0x000846E8
	public event Action OnInterruptComboEvent;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x060010CE RID: 4302 RVA: 0x00086504 File Offset: 0x00084704
	// (remove) Token: 0x060010CF RID: 4303 RVA: 0x00086520 File Offset: 0x00084720
	public event Action OnInterruptMoveEvent;

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x060010D0 RID: 4304 RVA: 0x0008653C File Offset: 0x0008473C
	// (remove) Token: 0x060010D1 RID: 4305 RVA: 0x00086558 File Offset: 0x00084758
	public event Action OnResetComboEvent;

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x060010D2 RID: 4306 RVA: 0x00086574 File Offset: 0x00084774
	// (remove) Token: 0x060010D3 RID: 4307 RVA: 0x00086590 File Offset: 0x00084790
	public event Action OnHitEvent;

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x060010D4 RID: 4308 RVA: 0x000865AC File Offset: 0x000847AC
	// (remove) Token: 0x060010D5 RID: 4309 RVA: 0x000865C8 File Offset: 0x000847C8
	public event Action OnLeaveGroundEvent;

	// Token: 0x14000009 RID: 9
	// (add) Token: 0x060010D6 RID: 4310 RVA: 0x000865E4 File Offset: 0x000847E4
	// (remove) Token: 0x060010D7 RID: 4311 RVA: 0x00086600 File Offset: 0x00084800
	public event Action OnHitGroundEvent;

	// Token: 0x1400000A RID: 10
	// (add) Token: 0x060010D8 RID: 4312 RVA: 0x0008661C File Offset: 0x0008481C
	// (remove) Token: 0x060010D9 RID: 4313 RVA: 0x00086638 File Offset: 0x00084838
	public event Action OnVFXEvent;

	// Token: 0x1400000B RID: 11
	// (add) Token: 0x060010DA RID: 4314 RVA: 0x00086654 File Offset: 0x00084854
	// (remove) Token: 0x060010DB RID: 4315 RVA: 0x00086670 File Offset: 0x00084870
	public event Action OnSoundEvent;

	// Token: 0x1400000C RID: 12
	// (add) Token: 0x060010DC RID: 4316 RVA: 0x0008668C File Offset: 0x0008488C
	// (remove) Token: 0x060010DD RID: 4317 RVA: 0x000866A8 File Offset: 0x000848A8
	public event Action OnFootstepEvent;

	// Token: 0x1400000D RID: 13
	// (add) Token: 0x060010DE RID: 4318 RVA: 0x000866C4 File Offset: 0x000848C4
	// (remove) Token: 0x060010DF RID: 4319 RVA: 0x000866E0 File Offset: 0x000848E0
	public event Action OnSpecialEvent;

	// Token: 0x1400000E RID: 14
	// (add) Token: 0x060010E0 RID: 4320 RVA: 0x000866FC File Offset: 0x000848FC
	// (remove) Token: 0x060010E1 RID: 4321 RVA: 0x00086718 File Offset: 0x00084918
	public event Action<AnimationController> OnShowWeaponEvent;

	// Token: 0x1400000F RID: 15
	// (add) Token: 0x060010E2 RID: 4322 RVA: 0x00086734 File Offset: 0x00084934
	// (remove) Token: 0x060010E3 RID: 4323 RVA: 0x00086750 File Offset: 0x00084950
	public event Action<AnimationController> OnHideWeaponEvent;

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x060010E4 RID: 4324 RVA: 0x0008676C File Offset: 0x0008496C
	// (remove) Token: 0x060010E5 RID: 4325 RVA: 0x00086788 File Offset: 0x00084988
	public event Action<AnimationController> OnShowCommEvent;

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x060010E6 RID: 4326 RVA: 0x000867A4 File Offset: 0x000849A4
	// (remove) Token: 0x060010E7 RID: 4327 RVA: 0x000867C0 File Offset: 0x000849C0
	public event Action<AnimationController> OnHideCommEvent;

	// Token: 0x14000012 RID: 18
	// (add) Token: 0x060010E8 RID: 4328 RVA: 0x000867DC File Offset: 0x000849DC
	// (remove) Token: 0x060010E9 RID: 4329 RVA: 0x000867F8 File Offset: 0x000849F8
	public event Action<int> OnEffectEvent;

	// Token: 0x14000013 RID: 19
	// (add) Token: 0x060010EA RID: 4330 RVA: 0x00086814 File Offset: 0x00084A14
	// (remove) Token: 0x060010EB RID: 4331 RVA: 0x00086830 File Offset: 0x00084A30
	public event Action<AnimationController> OnWeaponSpecialOnEvent;

	// Token: 0x14000014 RID: 20
	// (add) Token: 0x060010EC RID: 4332 RVA: 0x0008684C File Offset: 0x00084A4C
	// (remove) Token: 0x060010ED RID: 4333 RVA: 0x00086868 File Offset: 0x00084A68
	public event Action<AnimationController> OnWeaponSpecialOffEvent;

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x060010EE RID: 4334 RVA: 0x00086884 File Offset: 0x00084A84
	public AnimationSwapSystem SwapSystem
	{
		get
		{
			return this._swapSystem;
		}
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x060010EF RID: 4335 RVA: 0x0008688C File Offset: 0x00084A8C
	public bool IsSwappingAnimations
	{
		get
		{
			return this._swapSystem != null && this._swapSystem.SwappingAnimations();
		}
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x000868B0 File Offset: 0x00084AB0
	public void SendAnimationEvent(eAnimationEvent animEvent)
	{
		if (this.OnAnimationEvent != null)
		{
			this.OnAnimationEvent(animEvent);
		}
		switch (animEvent)
		{
		case eAnimationEvent.Footstep:
			if (this.OnFootstepEvent != null)
			{
				this.OnFootstepEvent();
			}
			break;
		default:
			switch (animEvent)
			{
			case eAnimationEvent.VFX:
				if (this.OnVFXEvent != null)
				{
					this.OnVFXEvent();
				}
				break;
			case eAnimationEvent.Sound:
				if (this.OnSoundEvent != null)
				{
					this.OnSoundEvent();
				}
				break;
			default:
				switch (animEvent)
				{
				case eAnimationEvent.InterruptCombo:
					if (this.OnInterruptComboEvent != null)
					{
						this.OnInterruptComboEvent();
					}
					break;
				case eAnimationEvent.InterruptMove:
					if (this.OnInterruptMoveEvent != null)
					{
						this.OnInterruptMoveEvent();
					}
					break;
				default:
					if (animEvent != eAnimationEvent.LeaveGround)
					{
						if (animEvent != eAnimationEvent.HitGround)
						{
							if (animEvent != eAnimationEvent.ShowComm)
							{
								if (animEvent != eAnimationEvent.HideComm)
								{
									if (animEvent == eAnimationEvent.Hit)
									{
										if (this.OnHitEvent != null)
										{
											this.OnHitEvent();
										}
									}
								}
								else if (this.OnHideCommEvent != null)
								{
									this.OnHideCommEvent(this);
								}
							}
							else if (this.OnShowCommEvent != null)
							{
								this.OnShowCommEvent(this);
							}
						}
						else if (this.OnHitGroundEvent != null)
						{
							this.OnHitGroundEvent();
						}
					}
					else if (this.OnLeaveGroundEvent != null)
					{
						this.OnLeaveGroundEvent();
					}
					break;
				case eAnimationEvent.ResetCombo:
					if (this.OnResetComboEvent != null)
					{
						this.OnResetComboEvent();
					}
					break;
				}
				break;
			case eAnimationEvent.ShowWeapon:
				if (this.OnShowWeaponEvent != null)
				{
					this.OnShowWeaponEvent(this);
				}
				break;
			case eAnimationEvent.HideWeapon:
				if (this.OnHideWeaponEvent != null)
				{
					this.OnHideWeaponEvent(this);
				}
				break;
			}
			break;
		case eAnimationEvent.Special:
			if (this.OnSpecialEvent != null)
			{
				this.OnSpecialEvent();
			}
			break;
		case eAnimationEvent.WeaponSpecialOn:
			if (this.OnWeaponSpecialOnEvent != null)
			{
				this.OnWeaponSpecialOnEvent(this);
			}
			break;
		case eAnimationEvent.WeaponSpecialOff:
			if (this.OnWeaponSpecialOffEvent != null)
			{
				this.OnWeaponSpecialOffEvent(this);
			}
			break;
		}
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x00086B24 File Offset: 0x00084D24
	public void FireEffectEvent(int index)
	{
		if (this.OnEffectEvent != null)
		{
			this.OnEffectEvent(index);
		}
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x00086B40 File Offset: 0x00084D40
	public void Initialize(Animator animator)
	{
		if (animator == null)
		{
			DebugSystem.LogWarning("Animator is Null on -- " + base.gameObject.name + " -- disabling animation controller");
			base.enabled = false;
			return;
		}
		this._animator = animator;
		this._swapSystem = this._animator.GetComponent<AnimationSwapSystem>();
		if (AnimationController.StateValues == null)
		{
			AnimationController.StateValues = AnimationController.ReadEnumStrings(typeof(eCharacterAnimationState));
		}
		if (AnimationController.ParameterValues == null)
		{
			AnimationController.ParameterValues = AnimationController.ReadEnumStrings(typeof(eCharacterAnimationParameter));
		}
		this._animationEvents = (int[])Enum.GetValues(typeof(eAnimationEvent));
		this._lastAnimationEventActive = new Dictionary<eAnimationEvent, bool>();
		foreach (int key in this._animationEvents)
		{
			this._lastAnimationEventActive.Add((eAnimationEvent)key, false);
		}
		AnimationEventListener animationEventListener = this._animator.gameObject.GetComponent<AnimationEventListener>();
		if (animationEventListener == null)
		{
			animationEventListener = this._animator.gameObject.AddComponent<AnimationEventListener>();
		}
		animationEventListener.animationController = this;
		this.AddTransitionalEvents();
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x00086C60 File Offset: 0x00084E60
	private void AddTransitionalEvents()
	{
		this.OnInterruptMoveEvent = (Action)Delegate.Combine(this.OnInterruptMoveEvent, new Action(this._InterruptMove));
		this.OnInterruptComboEvent = (Action)Delegate.Combine(this.OnInterruptComboEvent, new Action(this._InterruptCombo));
		this.OnResetComboEvent = (Action)Delegate.Combine(this.OnResetComboEvent, new Action(this._ResetCombo));
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x00086CD4 File Offset: 0x00084ED4
	private void _InterruptMove()
	{
		this.SetTrigger(eCharacterAnimationParameter.InterruptMove);
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x00086CE0 File Offset: 0x00084EE0
	private void _InterruptCombo()
	{
		this.SetTrigger(eCharacterAnimationParameter.InteruptCombo);
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x00086CEC File Offset: 0x00084EEC
	private void _ResetCombo()
	{
		this.SetTrigger(eCharacterAnimationParameter.ResetCombo);
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x00086CF8 File Offset: 0x00084EF8
	private void _ResetTriggers()
	{
		this.SetBool(eCharacterAnimationParameter.InterruptMove, false);
		this.SetBool(eCharacterAnimationParameter.InteruptCombo, false);
		this.SetBool(eCharacterAnimationParameter.ResetCombo, false);
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x00086D18 File Offset: 0x00084F18
	private void Update()
	{
		if (this._animator == null)
		{
			DebugSystem.LogWarning("Disabling Animation component -- error interrupted Spawner flow -- Aimator is Null" + base.gameObject.name);
			base.enabled = false;
			return;
		}
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x00086D58 File Offset: 0x00084F58
	public bool IsInCharacterState(params eCharacterAnimationState[] states)
	{
		return this.IsInCharacterState(0, states);
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x00086D64 File Offset: 0x00084F64
	public bool IsInCharacterState(int layer, eCharacterAnimationState[] states)
	{
		if (this._animator != null)
		{
			AnimatorStateInfo currentAnimatorStateInfo = this._animator.GetCurrentAnimatorStateInfo(layer);
			foreach (eCharacterAnimationState key in states)
			{
				if (currentAnimatorStateInfo.fullPathHash == AnimationController.StateValues[(int)key].HashValue)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x00086DC8 File Offset: 0x00084FC8
	public bool IsAnimationDefault(string clipName)
	{
		return !(this._animator == null) && !(this._animator.runtimeAnimatorController == null) && AnimationSwapUtils.IsDefaultAnimationInSlot(this._animator.runtimeAnimatorController as AnimatorOverrideController, clipName);
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x00086E18 File Offset: 0x00085018
	public bool IsAnimationOneFrameDefault(string clipName)
	{
		return !(this._animator == null) && !(this._animator.runtimeAnimatorController == null) && AnimationSwapUtils.IsOneFrameAnimationInSlot(this._animator.runtimeAnimatorController as AnimatorOverrideController, clipName);
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x00086E68 File Offset: 0x00085068
	public bool HasAnimator()
	{
		return this._animator != null;
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x00086E80 File Offset: 0x00085080
	public bool IsInCombatState()
	{
		return this.IsInCharacterState(AnimationController._combatStates);
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x00086E90 File Offset: 0x00085090
	public bool IsInDialogueState()
	{
		return this.IsInCharacterState(AnimationController._dialogueStates);
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x00086EA0 File Offset: 0x000850A0
	public bool IsInCastingState()
	{
		return this.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.CastStart,
			eCharacterAnimationState.CastLoop,
			eCharacterAnimationState.CastEnd
		});
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x00086EC0 File Offset: 0x000850C0
	public bool IsInDialogueCommunicatorState()
	{
		return this.IsInCharacterState(AnimationController._dialogueCommunicatorStates);
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x00086ED0 File Offset: 0x000850D0
	public bool IsInState(params int[] stateHashes)
	{
		return this.IsInState(0, stateHashes);
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x00086EDC File Offset: 0x000850DC
	public bool IsInState(int layer, int[] stateHashes)
	{
		AnimatorStateInfo currentAnimatorStateInfo = this._animator.GetCurrentAnimatorStateInfo(layer);
		for (int i = 0; i < stateHashes.Length; i++)
		{
			if (currentAnimatorStateInfo.fullPathHash == stateHashes[i])
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x00086F1C File Offset: 0x0008511C
	public bool IsCharacterStateNext(params eCharacterAnimationState[] states)
	{
		return this.IsCharacterStateNext(0, states);
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x00086F28 File Offset: 0x00085128
	public bool IsCharacterStateNext(int layer, params eCharacterAnimationState[] states)
	{
		AnimatorStateInfo nextAnimatorStateInfo = this._animator.GetNextAnimatorStateInfo(layer);
		foreach (eCharacterAnimationState key in states)
		{
			if (nextAnimatorStateInfo.fullPathHash == AnimationController.StateValues[(int)key].HashValue)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x00086F7C File Offset: 0x0008517C
	public bool IsStateNext(params int[] stateHashes)
	{
		return this.IsStateNext(0, stateHashes);
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x00086F88 File Offset: 0x00085188
	public bool IsStateNext(int layer, params int[] stateHashes)
	{
		AnimatorStateInfo nextAnimatorStateInfo = this._animator.GetNextAnimatorStateInfo(layer);
		for (int i = 0; i < stateHashes.Length; i++)
		{
			if (nextAnimatorStateInfo.fullPathHash == stateHashes[i])
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001108 RID: 4360 RVA: 0x00086FC8 File Offset: 0x000851C8
	public eDialogueAnimationSubState GetDialogueAnimationSubState()
	{
		return (eDialogueAnimationSubState)this.GetInteger(eCharacterAnimationParameter.DialogueAnimationSubState);
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x00086FD4 File Offset: 0x000851D4
	public bool IsEventActive(eAnimationEvent eventType)
	{
		return this._IsEventActive(eventType);
	}

	// Token: 0x0600110A RID: 4362 RVA: 0x00086FE0 File Offset: 0x000851E0
	private bool _IsEventActive(eAnimationEvent eventType)
	{
		if (this._animator != null)
		{
			switch (eventType)
			{
			case eAnimationEvent.InterruptCombo:
				return this.GetBool(eCharacterAnimationParameter.InteruptCombo);
			case eAnimationEvent.InterruptMove:
				return this.GetBool(eCharacterAnimationParameter.InterruptMove);
			case eAnimationEvent.ResetCombo:
				return this.GetBool(eCharacterAnimationParameter.ResetCombo);
			}
			return false;
		}
		return false;
	}

	// Token: 0x0600110B RID: 4363 RVA: 0x00087044 File Offset: 0x00085244
	public void SetDesiredState(eCharacterStateCommand stateCommand)
	{
		this._ResetTriggers();
		if (this.IsSwappingAnimations)
		{
			this._swapSystem.CacheAnimatorInt("State", (int)stateCommand);
		}
		else if (this._animator != null)
		{
			this._animator.SetInteger("State", (int)stateCommand);
		}
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x0008709C File Offset: 0x0008529C
	public void SetDesiredState(eInventoryControllerStateCommand stateCommand)
	{
		if (this._animator != null)
		{
			this.SetDesiredState((eCharacterStateCommand)stateCommand);
		}
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x000870B8 File Offset: 0x000852B8
	public bool IsDesiredState(eCharacterStateCommand stateCommand)
	{
		return this._animator != null && this._animator.GetInteger("State") == (int)stateCommand;
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x000870EC File Offset: 0x000852EC
	public void SetFloat(eCharacterAnimationParameter parameter, float value)
	{
		if (this.IsSwappingAnimations)
		{
			this._swapSystem.CacheAnimatorFloat(AnimationController.ParameterValues[(int)parameter].StringValue, value);
		}
		else if (this._animator != null)
		{
			this._animator.SetFloat(AnimationController.ParameterValues[(int)parameter].HashValue, value);
		}
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x00087154 File Offset: 0x00085354
	public void SetFloat(eCharacterAnimationParameter parameter, float value, float dampTime)
	{
		base.StartCoroutine(this.SetFloatCoroutine(parameter, value, dampTime));
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x00087168 File Offset: 0x00085368
	private IEnumerator SetFloatCoroutine(eCharacterAnimationParameter parameter, float value, float dampTime)
	{
		while (this._animator != null && Mathf.Abs(this._animator.GetFloat(AnimationController.ParameterValues[(int)parameter].HashValue) - value) > 1E-45f)
		{
			if (this.IsSwappingAnimations)
			{
				this._swapSystem.CacheAnimatorFloat(AnimationController.ParameterValues[(int)parameter].StringValue, value);
			}
			else
			{
				this._animator.SetFloat(AnimationController.ParameterValues[(int)parameter].HashValue, value, dampTime, Time.deltaTime);
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x000871B0 File Offset: 0x000853B0
	public void SetInteger(eCharacterAnimationParameter parameter, int value)
	{
		if (this.IsSwappingAnimations)
		{
			this._swapSystem.CacheAnimatorInt(AnimationController.ParameterValues[(int)parameter].StringValue, value);
		}
		else if (this._animator != null)
		{
			this._animator.SetInteger(AnimationController.ParameterValues[(int)parameter].HashValue, value);
		}
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x00087218 File Offset: 0x00085418
	public void SetBool(eCharacterAnimationParameter parameter, bool value)
	{
		if (this.IsSwappingAnimations)
		{
			this._swapSystem.CacheAnimatorBool(AnimationController.ParameterValues[(int)parameter].StringValue, value);
		}
		else if (this._animator != null)
		{
			this._animator.SetBool(AnimationController.ParameterValues[(int)parameter].HashValue, value);
		}
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x00087280 File Offset: 0x00085480
	public float GetFloat(eCharacterAnimationParameter parameter)
	{
		if (this._animator != null)
		{
			return this._animator.GetFloat(AnimationController.ParameterValues[(int)parameter].HashValue);
		}
		return -1f;
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x000872C0 File Offset: 0x000854C0
	public float GetFloat(int id)
	{
		if (this._animator != null)
		{
			return this._animator.GetFloat(id);
		}
		return -1f;
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x000872E8 File Offset: 0x000854E8
	public int GetInteger(eCharacterAnimationParameter parameter)
	{
		if (this._animator != null)
		{
			return this._animator.GetInteger(AnimationController.ParameterValues[(int)parameter].HashValue);
		}
		return -1;
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x00087324 File Offset: 0x00085524
	public int GetInteger(int id)
	{
		if (this._animator != null)
		{
			return this._animator.GetInteger(id);
		}
		return -1;
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x00087348 File Offset: 0x00085548
	public bool GetBool(eCharacterAnimationParameter parameter)
	{
		return this._animator != null && this._animator.GetBool(AnimationController.ParameterValues[(int)parameter].HashValue);
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x00087384 File Offset: 0x00085584
	public bool GetBool(int id)
	{
		return this._animator != null && this._animator.GetBool(id);
	}

	// Token: 0x06001119 RID: 4377 RVA: 0x000873A8 File Offset: 0x000855A8
	public void SetTrigger(eCharacterAnimationParameter parameter)
	{
		if (this.IsSwappingAnimations)
		{
			this._swapSystem.CacheAnimatorBool(AnimationController.ParameterValues[(int)parameter].StringValue, true);
		}
		else if (this._animator != null)
		{
			this._animator.SetTrigger(AnimationController.ParameterValues[(int)parameter].HashValue);
		}
	}

	// Token: 0x0600111A RID: 4378 RVA: 0x00087410 File Offset: 0x00085610
	public void ResetTrigger(eCharacterAnimationParameter parameter)
	{
		if (this._animator != null)
		{
			this._animator.ResetTrigger(AnimationController.ParameterValues[(int)parameter].HashValue);
		}
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x0008744C File Offset: 0x0008564C
	public void SetPlaybackSpeed(float speed)
	{
		if (this._animator != null)
		{
			this._animator.speed = speed;
		}
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x0008746C File Offset: 0x0008566C
	public float GetCurrentStateLength(int layer = 0)
	{
		if (this._animator != null)
		{
			return this._animator.GetCurrentAnimatorStateInfo(layer).length;
		}
		return -1f;
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x000874A4 File Offset: 0x000856A4
	public void RestartCurrentAnimation(int layer = 0)
	{
		if (this._animator != null)
		{
			AnimatorStateInfo currentAnimatorStateInfo = this._animator.GetCurrentAnimatorStateInfo(layer);
			this._animator.Play(currentAnimatorStateInfo.fullPathHash, layer, 0f);
		}
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x000874E8 File Offset: 0x000856E8
	public void ForcePlay(eCharacterAnimationState state, int layer = 0)
	{
		if (this._animator != null)
		{
			this._animator.Play(AnimationController.StateValues[(int)state].HashValue, layer, 0f);
		}
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x00087528 File Offset: 0x00085728
	public void CrossFade(eCharacterAnimationState state, float transitionDuration, int layer = 0)
	{
		if (this._animator != null)
		{
			this._animator.CrossFade(AnimationController.StateValues[(int)state].HashValue, transitionDuration, layer, 0f);
		}
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x00087568 File Offset: 0x00085768
	public bool HasAnimationFinished(int layer = 0)
	{
		return this._animator != null && this._animator.GetCurrentAnimatorStateInfo(layer).normalizedTime >= 1f;
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x000875A8 File Offset: 0x000857A8
	public float GetNormalizedTime(int layer = 0)
	{
		if (this._animator != null)
		{
			return this._animator.GetCurrentAnimatorStateInfo(layer).normalizedTime;
		}
		return -1f;
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x000875E0 File Offset: 0x000857E0
	public static bool IsAnimationPlaying(Animator anim, int layer = 0)
	{
		float num = anim.GetCurrentAnimatorStateInfo(layer).normalizedTime % 1f;
		return num > 0f && num < 1f;
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x0008761C File Offset: 0x0008581C
	public bool IsInTransition()
	{
		return this.IsInTransition(0);
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x00087628 File Offset: 0x00085828
	public bool IsInTransition(int layer)
	{
		return this._animator != null && this._animator.IsInTransition(layer);
	}

	// Token: 0x06001125 RID: 4389 RVA: 0x0008764C File Offset: 0x0008584C
	public AnimationClip GetPrimaryAnimationClip(int layer = 0)
	{
		AnimationClip animationClip = null;
		float num = 0f;
		if (this._animator != null)
		{
			foreach (AnimatorClipInfo animatorClipInfo in this._animator.GetCurrentAnimatorClipInfo(layer))
			{
				if (animationClip == null || animatorClipInfo.weight > num)
				{
					animationClip = animatorClipInfo.clip;
					num = animatorClipInfo.weight;
				}
			}
		}
		return animationClip;
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x000876D0 File Offset: 0x000858D0
	public void SetLayerWeight(int layer, float weight)
	{
		if (this._animator != null)
		{
			this._animator.SetLayerWeight(layer, weight);
		}
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x000876F0 File Offset: 0x000858F0
	public void SetLayerWeight(string layer, float weight)
	{
		if (this._animator != null)
		{
			this.SetLayerWeight(this.GetLayerIndex(layer), weight);
		}
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x00087714 File Offset: 0x00085914
	public float GetLayerWeight(int layer)
	{
		if (this._animator != null)
		{
			return this._animator.GetLayerWeight(layer);
		}
		return -1f;
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x0008773C File Offset: 0x0008593C
	public int GetLayerIndex(string name)
	{
		if (this._animator != null)
		{
			for (int i = 0; i < this._animator.layerCount; i++)
			{
				if (name.Equals(this._animator.GetLayerName(i)))
				{
					return i;
				}
			}
		}
		return 0;
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x00087790 File Offset: 0x00085990
	public AnimatorControllerParameter[] GetAnimatorParameters()
	{
		return this._animator.parameters;
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x000877A0 File Offset: 0x000859A0
	public static Hashtable CacheAnimationParameters(Hashtable hashTable, Animator animator)
	{
		if (animator == null)
		{
			return null;
		}
		AnimatorControllerParameter[] parameters = animator.parameters;
		Hashtable hashtable = new Hashtable();
		if (hashTable != null)
		{
			hashtable = hashTable;
		}
		for (int i = 0; i < parameters.Length; i++)
		{
			AnimatorControllerParameterType type = parameters[i].type;
			switch (type)
			{
			case AnimatorControllerParameterType.Float:
			{
				float @float = animator.GetFloat(parameters[i].nameHash);
				hashtable[parameters[i].name] = @float;
				break;
			}
			default:
				if (type == AnimatorControllerParameterType.Trigger)
				{
					bool @bool = animator.GetBool(parameters[i].nameHash);
					hashtable[parameters[i].name] = @bool;
				}
				break;
			case AnimatorControllerParameterType.Int:
			{
				int integer = animator.GetInteger(parameters[i].nameHash);
				hashtable[parameters[i].name] = integer;
				break;
			}
			case AnimatorControllerParameterType.Bool:
			{
				bool bool2 = animator.GetBool(parameters[i].nameHash);
				hashtable[parameters[i].name] = bool2;
				break;
			}
			}
		}
		return hashtable;
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x000878BC File Offset: 0x00085ABC
	public static void RestoreAnimationParametersToAnimator(Hashtable hashTable, Animator animator, AnimationSwapSystem swapSystem)
	{
		if (hashTable == null || animator == null || swapSystem == null)
		{
			return;
		}
		AnimatorControllerParameter[] parameters = animator.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (hashTable.ContainsKey(parameters[i].name))
			{
				AnimatorControllerParameterType type = parameters[i].type;
				switch (type)
				{
				case AnimatorControllerParameterType.Float:
					swapSystem.ApplyCachedAnimatorFloat(parameters[i].name);
					break;
				default:
					if (type == AnimatorControllerParameterType.Trigger)
					{
						swapSystem.ApplyCachedAnimatorBool(parameters[i].name);
					}
					break;
				case AnimatorControllerParameterType.Int:
					swapSystem.ApplyCachedAnimatorInt(parameters[i].name);
					break;
				case AnimatorControllerParameterType.Bool:
					swapSystem.ApplyCachedAnimatorBool(parameters[i].name);
					break;
				}
			}
		}
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x00087990 File Offset: 0x00085B90
	public static AnimatorStateInfo[] CacheAnimationState(Animator animator)
	{
		AnimatorStateInfo[] array = null;
		if (null != animator)
		{
			array = new AnimatorStateInfo[animator.layerCount];
			for (int i = 0; i < animator.layerCount; i++)
			{
				if (animator.IsInTransition(i))
				{
					AnimatorTransitionInfo animatorTransitionInfo = animator.GetAnimatorTransitionInfo(i);
					if (animatorTransitionInfo.normalizedTime >= 0.5f || animatorTransitionInfo.anyState)
					{
						array[i] = animator.GetNextAnimatorStateInfo(i);
					}
					else
					{
						array[i] = animator.GetCurrentAnimatorStateInfo(i);
					}
				}
				else
				{
					array[i] = animator.GetCurrentAnimatorStateInfo(i);
				}
			}
			return array;
		}
		return array;
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x00087A48 File Offset: 0x00085C48
	public static void RestoreAnimationState(AnimatorStateInfo[] stateInfo, Animator animator)
	{
		if (animator != null && stateInfo != null && animator.layerCount == stateInfo.Length)
		{
			for (int i = 0; i < animator.layerCount; i++)
			{
				if (animator.HasState(i, stateInfo[i].fullPathHash))
				{
					animator.Play(stateInfo[i].fullPathHash, i, stateInfo[i].normalizedTime);
				}
			}
		}
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x00087AC4 File Offset: 0x00085CC4
	private static Dictionary<int, AnimationStringValueAttribute> ReadEnumStrings(Type enumType)
	{
		Dictionary<int, AnimationStringValueAttribute> dictionary = new Dictionary<int, AnimationStringValueAttribute>();
		foreach (FieldInfo fieldInfo in enumType.GetFields())
		{
			Attribute[] array = (Attribute[])fieldInfo.GetCustomAttributes(typeof(AnimationStringValueAttribute), false);
			if (array.Length > 0)
			{
				AnimationStringValueAttribute value = (AnimationStringValueAttribute)array[0];
				dictionary.Add((int)fieldInfo.GetValue(null), value);
			}
		}
		return dictionary;
	}

	// Token: 0x04000D85 RID: 3461
	private Animator _animator;

	// Token: 0x04000D86 RID: 3462
	private AnimationSwapSystem _swapSystem;

	// Token: 0x04000D87 RID: 3463
	public static Dictionary<int, AnimationStringValueAttribute> StateValues = null;

	// Token: 0x04000D88 RID: 3464
	public static Dictionary<int, AnimationStringValueAttribute> ParameterValues = null;

	// Token: 0x04000D89 RID: 3465
	private int[] _animationEvents;

	// Token: 0x04000D8A RID: 3466
	private Dictionary<eAnimationEvent, bool> _lastAnimationEventActive;

	// Token: 0x04000D8B RID: 3467
	private static eCharacterAnimationState[] _combatStates = new eCharacterAnimationState[]
	{
		eCharacterAnimationState.RandomAttack1,
		eCharacterAnimationState.RandomAttack2,
		eCharacterAnimationState.IdleToAim,
		eCharacterAnimationState.ComboAttack1,
		eCharacterAnimationState.ComboAttack2,
		eCharacterAnimationState.ComboAttack3,
		eCharacterAnimationState.ComboAttack4,
		eCharacterAnimationState.ComboAttack5
	};

	// Token: 0x04000D8C RID: 3468
	private static eCharacterAnimationState[] _dialogueStates = new eCharacterAnimationState[]
	{
		eCharacterAnimationState.DialogueEnter,
		eCharacterAnimationState.DialogueExit,
		eCharacterAnimationState.DialogueIdle,
		eCharacterAnimationState.DialogueFallbackIdle,
		eCharacterAnimationState.DialogueCalm,
		eCharacterAnimationState.DialogueAggressive,
		eCharacterAnimationState.DialoguePersuade,
		eCharacterAnimationState.DialogueListen,
		eCharacterAnimationState.DialogueSkeptical,
		eCharacterAnimationState.DialogueCommunicatorCommunicatorEnter,
		eCharacterAnimationState.DialogueCommunicatorCommunicatorTalk,
		eCharacterAnimationState.DialogueCommunicatorCommunicatorListen,
		eCharacterAnimationState.DialogueCommunicatorCommunicatorExit
	};

	// Token: 0x04000D8D RID: 3469
	private static eCharacterAnimationState[] _dialogueCommunicatorStates = new eCharacterAnimationState[]
	{
		eCharacterAnimationState.DialogueCommunicatorCommunicatorEnter,
		eCharacterAnimationState.DialogueCommunicatorCommunicatorTalk,
		eCharacterAnimationState.DialogueCommunicatorCommunicatorListen,
		eCharacterAnimationState.DialogueCommunicatorCommunicatorExit
	};

	// Token: 0x04000D8E RID: 3470
	public static eCharacterAnimationState[] StatesToHideWeaponAfterDialogEnter = new eCharacterAnimationState[]
	{
		eCharacterAnimationState.DialogueIdle
	};

	// Token: 0x04000D8F RID: 3471
	public static eCharacterAnimationState[] StatesToHideWeaponAfterCommEnter = new eCharacterAnimationState[]
	{
		eCharacterAnimationState.DialogueCommunicatorCommunicatorTalk,
		eCharacterAnimationState.DialogueCommunicatorCommunicatorListen
	};
}
