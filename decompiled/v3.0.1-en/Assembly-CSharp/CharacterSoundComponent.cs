using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002A6 RID: 678
public class CharacterSoundComponent : MonoBehaviour
{
	// Token: 0x06001653 RID: 5715 RVA: 0x000A0F70 File Offset: 0x0009F170
	private void Awake()
	{
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x000A0F74 File Offset: 0x0009F174
	private void OnEnable()
	{
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x000A0F78 File Offset: 0x0009F178
	private void OnDisable()
	{
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x000A0F7C File Offset: 0x0009F17C
	private void OnDestroy()
	{
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x000A0F80 File Offset: 0x0009F180
	public void Initialize(CharacterModel characterModel)
	{
		this._characterModel = characterModel;
		this._characterStateAudioTriggerDict = new Dictionary<eCharacterState, CharacterSoundComponent.CharacterStateAudioTrigger>();
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x000A0F94 File Offset: 0x0009F194
	private void Update()
	{
		foreach (KeyValuePair<eCharacterState, CharacterSoundComponent.CharacterStateAudioTrigger> keyValuePair in this._characterStateAudioTriggerDict)
		{
			CharacterSoundComponent.CharacterStateAudioTrigger value = keyValuePair.Value;
			switch (value._status)
			{
			case CharacterSoundComponent.CharacterStateAudioTrigger.eStatus.EndTimerActive:
				if (AudioSettings.dspTime >= value._audioEventEndTime)
				{
					FusionAudio.PostEvent(value._audioEvent, base.gameObject, false);
					eCharacterState key = keyValuePair.Key;
					if (this._characterModel.showCharacterStateTriggers)
					{
						Debug.Log(string.Format("{0:F4} CharacterSoundComponent.Update: {1} {2} End", AudioSettings.dspTime, this.DebugName, key.ToString()));
					}
					value._audioEvent = FusionAudio.eEvent.None;
					value._status = CharacterSoundComponent.CharacterStateAudioTrigger.eStatus.Idle;
				}
				break;
			}
		}
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x000A106C File Offset: 0x0009F26C
	private eCharacterState AudioTriggerStateToCharState(CharacterStateAudioTriggerModel.eTriggerState audioTriggerState)
	{
		switch (audioTriggerState)
		{
		case CharacterStateAudioTriggerModel.eTriggerState.Idle:
			return eCharacterState.Idle;
		case CharacterStateAudioTriggerModel.eTriggerState.Move:
			return eCharacterState.Move;
		case CharacterStateAudioTriggerModel.eTriggerState.AttackTarget:
			return eCharacterState.AttackTarget;
		case CharacterStateAudioTriggerModel.eTriggerState.ChaseTarget:
			return eCharacterState.ChaseTarget;
		case CharacterStateAudioTriggerModel.eTriggerState.MoveAndAttack:
			return eCharacterState.MoveAndAttack;
		case CharacterStateAudioTriggerModel.eTriggerState.ChargeAttack:
			return eCharacterState.ChargeAttack;
		case CharacterStateAudioTriggerModel.eTriggerState.ChaseTargetSlot:
			return eCharacterState.ChaseTargetSlot;
		case CharacterStateAudioTriggerModel.eTriggerState.PostSpawnLoop:
			return eCharacterState.PostSpawnLoop;
		case CharacterStateAudioTriggerModel.eTriggerState.SpecialAnimation:
			return eCharacterState.SpecialAnimation;
		}
		return eCharacterState.Idle;
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x000A10FC File Offset: 0x0009F2FC
	public void ChangeState(eCharacterState newState)
	{
		if (this._characterModel.showCharacterStateTriggers)
		{
			Debug.Log(string.Format("{0:F4} CharacterSoundComponent.ChangeState: {1} newState={2}", AudioSettings.dspTime, this.DebugName, newState.ToString()));
		}
		foreach (CharacterStateAudioTriggerModel characterStateAudioTriggerModel in this._characterModel.characterStateAudioTriggers)
		{
			eCharacterState eCharacterState = this.AudioTriggerStateToCharState(characterStateAudioTriggerModel.triggerState);
			CharacterSoundComponent.CharacterStateAudioTrigger characterStateAudioTrigger = null;
			if (!this._characterStateAudioTriggerDict.TryGetValue(eCharacterState, out characterStateAudioTrigger))
			{
				characterStateAudioTrigger = new CharacterSoundComponent.CharacterStateAudioTrigger(characterStateAudioTriggerModel.audioEvent);
				this._characterStateAudioTriggerDict.Add(eCharacterState, characterStateAudioTrigger);
			}
			switch (characterStateAudioTrigger._status)
			{
			case CharacterSoundComponent.CharacterStateAudioTrigger.eStatus.Idle:
				if (newState == eCharacterState)
				{
					FusionAudio.PostEvent(characterStateAudioTrigger._audioEvent, base.gameObject, true);
					characterStateAudioTrigger._status = CharacterSoundComponent.CharacterStateAudioTrigger.eStatus.Playing;
					if (this._characterModel.showCharacterStateTriggers)
					{
						Debug.Log(string.Format("{0:F4} CharacterSoundComponent.ChangeState: {1} {2} Begin", AudioSettings.dspTime, this.DebugName, eCharacterState.ToString()));
					}
				}
				break;
			case CharacterSoundComponent.CharacterStateAudioTrigger.eStatus.Playing:
				if (newState != eCharacterState)
				{
					characterStateAudioTrigger._audioEventEndTime = AudioSettings.dspTime + 0.5;
					characterStateAudioTrigger._status = CharacterSoundComponent.CharacterStateAudioTrigger.eStatus.EndTimerActive;
				}
				break;
			case CharacterSoundComponent.CharacterStateAudioTrigger.eStatus.EndTimerActive:
				if (newState == eCharacterState)
				{
					characterStateAudioTrigger._audioEventEndTime = 0.0;
					characterStateAudioTrigger._status = CharacterSoundComponent.CharacterStateAudioTrigger.eStatus.Playing;
				}
				break;
			}
		}
	}

	// Token: 0x1700031B RID: 795
	// (get) Token: 0x0600165B RID: 5723 RVA: 0x000A12A4 File Offset: 0x0009F4A4
	private string DebugName
	{
		get
		{
			if (this._characterModel != null)
			{
				return string.Format("{0}({1})", this._characterModel.name, base.GetInstanceID());
			}
			return string.Format("{0}({1})", base.gameObject.name, base.GetInstanceID());
		}
	}

	// Token: 0x04001261 RID: 4705
	private CharacterModel _characterModel;

	// Token: 0x04001262 RID: 4706
	private Dictionary<eCharacterState, CharacterSoundComponent.CharacterStateAudioTrigger> _characterStateAudioTriggerDict;

	// Token: 0x020002A7 RID: 679
	private class CharacterStateAudioTrigger
	{
		// Token: 0x0600165C RID: 5724 RVA: 0x000A1304 File Offset: 0x0009F504
		public CharacterStateAudioTrigger(FusionAudio.eEvent audioEvent)
		{
			this._status = CharacterSoundComponent.CharacterStateAudioTrigger.eStatus.Idle;
			this._audioEvent = audioEvent;
			this._audioEventEndTime = 0.0;
		}

		// Token: 0x04001263 RID: 4707
		public CharacterSoundComponent.CharacterStateAudioTrigger.eStatus _status;

		// Token: 0x04001264 RID: 4708
		public FusionAudio.eEvent _audioEvent;

		// Token: 0x04001265 RID: 4709
		public double _audioEventEndTime;

		// Token: 0x020002A8 RID: 680
		public enum eStatus
		{
			// Token: 0x04001267 RID: 4711
			Idle,
			// Token: 0x04001268 RID: 4712
			Playing,
			// Token: 0x04001269 RID: 4713
			EndTimerActive
		}
	}
}
