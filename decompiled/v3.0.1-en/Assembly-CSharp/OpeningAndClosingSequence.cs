using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000328 RID: 808
public class OpeningAndClosingSequence : MonoBehaviour
{
	// Token: 0x170003C7 RID: 967
	// (get) Token: 0x06001B86 RID: 7046 RVA: 0x000B9CDC File Offset: 0x000B7EDC
	public static OpeningAndClosingSequence instance
	{
		get
		{
			return OpeningAndClosingSequence._instance;
		}
	}

	// Token: 0x06001B87 RID: 7047 RVA: 0x000B9CE4 File Offset: 0x000B7EE4
	public bool PlayClosingSequence()
	{
		if (GameStateManager.Instance && GameStateManager.Instance.IsInHostileDungeon && !GameStateManager.Instance.SkipSuccessWindow)
		{
			if (!this._cameraComponent)
			{
				this._cameraComponent = base.GetComponent<PlayerCameraComponent>();
			}
			PlayerController.LocalPlayerDisableNavigation();
			if (null == this.player)
			{
				this.player = PlayerManager.LocalPlayerController();
			}
			Vector3 vector = Vector3.zero;
			if (this._cameraComponent.CalculateNormalizedCameraForwardXZ(ref vector))
			{
				vector = -vector;
				this.StartSwivel(vector);
			}
			this._closingSequenceStage = OpeningAndClosingSequence.eClosingSequenceStage.autoPinch;
			this._autoPinchStartTime = Time.time;
			this._autoPinchStartZoom = this._cameraComponent.GetZoomDistance();
			if (this._onClosingSequenceBegin != null)
			{
				this._onClosingSequenceBegin();
			}
			return true;
		}
		return false;
	}

	// Token: 0x06001B88 RID: 7048 RVA: 0x000B9DC0 File Offset: 0x000B7FC0
	public void AddClosingSequenceBeginCallback(OpeningAndClosingSequence.ClosingSequenceBeginDelegate callback)
	{
		this.RemoveClosingSequenceBeginCallback(callback);
		this._onClosingSequenceBegin = (OpeningAndClosingSequence.ClosingSequenceBeginDelegate)Delegate.Combine(this._onClosingSequenceBegin, callback);
	}

	// Token: 0x06001B89 RID: 7049 RVA: 0x000B9DE0 File Offset: 0x000B7FE0
	public void RemoveClosingSequenceBeginCallback(OpeningAndClosingSequence.ClosingSequenceBeginDelegate callback)
	{
		this._onClosingSequenceBegin = (OpeningAndClosingSequence.ClosingSequenceBeginDelegate)Delegate.Remove(this._onClosingSequenceBegin, callback);
	}

	// Token: 0x06001B8A RID: 7050 RVA: 0x000B9DFC File Offset: 0x000B7FFC
	public void AddClosingSequenceEndCallback(OpeningAndClosingSequence.ClosingSequenceEndDelegate callback)
	{
		this.RemoveClosingSequenceEndCallback(callback);
		this._onClosingSequenceEnd = (OpeningAndClosingSequence.ClosingSequenceEndDelegate)Delegate.Combine(this._onClosingSequenceEnd, callback);
	}

	// Token: 0x06001B8B RID: 7051 RVA: 0x000B9E1C File Offset: 0x000B801C
	public void RemoveClosingSequenceEndCallback(OpeningAndClosingSequence.ClosingSequenceEndDelegate callback)
	{
		this._onClosingSequenceEnd = (OpeningAndClosingSequence.ClosingSequenceEndDelegate)Delegate.Remove(this._onClosingSequenceEnd, callback);
	}

	// Token: 0x06001B8C RID: 7052 RVA: 0x000B9E38 File Offset: 0x000B8038
	public void PlayOpeningSequence()
	{
		if (GameStateManager.Instance && GameStateManager.Instance.IsInHostileDungeon)
		{
			if (!this._cameraComponent)
			{
				this._cameraComponent = base.GetComponent<PlayerCameraComponent>();
			}
			if (null == this.player)
			{
				this.player = PlayerManager.LocalPlayerController();
			}
			if (this._cameraComponent && this.player)
			{
				this._cameraComponent.SetZoomDistance(0f);
				this._cameraComponent.SetInitialCameraPosition();
				PlayerController.LocalPlayerDisableNavigation();
				Transform transform = this.player.transform;
				this._spawnerFacingDirection = transform.forward;
				Vector3 vector = Vector3.zero;
				if (this._cameraComponent.CalculateNormalizedCameraForwardXZ(ref vector))
				{
					vector = -vector;
					this.player.transform.rotation = Quaternion.LookRotation(vector);
				}
				this._openingSequenceStage = OpeningAndClosingSequence.eOpeningSequenceStage.cutToCloseUp;
			}
		}
	}

	// Token: 0x06001B8D RID: 7053 RVA: 0x000B9F30 File Offset: 0x000B8130
	public void PlayOpeningSequenceAnimation(bool force = false)
	{
		if (force || (GameStateManager.Instance && GameStateManager.Instance.IsInHostileDungeon && this._openingSequenceStage == OpeningAndClosingSequence.eOpeningSequenceStage.cutToCloseUp))
		{
			CharacterComponent component = this.player.GetComponent<CharacterComponent>();
			if (null != component)
			{
				this.PlayStartOrEndAnimationSound(true);
				SpecialAnimationStateHandler.PlaySpecialAnimation(eSpecialAnimationVariety.DungeonStart, component, false);
			}
		}
	}

	// Token: 0x06001B8E RID: 7054 RVA: 0x000B9F94 File Offset: 0x000B8194
	public void PlayOpeningSequenceAutoPinchOut()
	{
		if (this._openingSequenceStage == OpeningAndClosingSequence.eOpeningSequenceStage.cutToCloseUp)
		{
			this._openingSequenceStage = OpeningAndClosingSequence.eOpeningSequenceStage.autoPinch;
			this._autoPinchStartTime = Time.time;
		}
	}

	// Token: 0x06001B8F RID: 7055 RVA: 0x000B9FB4 File Offset: 0x000B81B4
	public void ConcludeOpeningSequence()
	{
		this._cameraComponent.SetZoomDistance(GlobalCameraData.Instance.CalculateDefaultZoom());
		this._openingSequenceStage = OpeningAndClosingSequence.eOpeningSequenceStage.none;
		if (UIHierarchyHelper.Instance && this.shouldShowHUDAfterOpening)
		{
			UIHierarchyHelper.Instance.ShowRegularHUD(true, 1f);
		}
		EventManager.instance.Raise(new IntroCompleteEvent());
		PlayerController.LocalPlayerEnableNavigation();
		this.StartSwivel(this._spawnerFacingDirection);
	}

	// Token: 0x06001B90 RID: 7056 RVA: 0x000BA028 File Offset: 0x000B8228
	private void OnEnable()
	{
		OpeningAndClosingSequence._instance = this;
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		if (!this._cameraComponent)
		{
			this._cameraComponent = base.GetComponent<PlayerCameraComponent>();
		}
	}

	// Token: 0x06001B91 RID: 7057 RVA: 0x000BA064 File Offset: 0x000B8264
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		OpeningAndClosingSequence._instance = null;
	}

	// Token: 0x06001B92 RID: 7058 RVA: 0x000BA084 File Offset: 0x000B8284
	private void OnLevelStart(LevelStartEvent e)
	{
	}

	// Token: 0x06001B93 RID: 7059 RVA: 0x000BA088 File Offset: 0x000B8288
	private void Update()
	{
		if (this.debugEnd)
		{
			this.debugEnd = false;
			this.PlayClosingSequence();
		}
		if (this.debugStart)
		{
			this.debugStart = false;
			this.PlayOpeningSequence();
			this.PlayOpeningSequenceAutoPinchOut();
		}
		this.OpeningSequenceUpdate();
		this.ClosingSequenceUpdate();
	}

	// Token: 0x06001B94 RID: 7060 RVA: 0x000BA0D8 File Offset: 0x000B82D8
	private void OpeningSequenceUpdate()
	{
		OpeningAndClosingSequence.eOpeningSequenceStage openingSequenceStage = this._openingSequenceStage;
		if (openingSequenceStage != OpeningAndClosingSequence.eOpeningSequenceStage.autoPinch)
		{
			if (openingSequenceStage != OpeningAndClosingSequence.eOpeningSequenceStage.none)
			{
			}
		}
		else
		{
			float num = (Time.time - this._autoPinchStartTime) / this.OpeningAutoPinchTime;
			if (num >= 1f)
			{
				this.ConcludeOpeningSequence();
			}
			else
			{
				this._cameraComponent.SetZoomDistance(Cinematic.Smooth(num * GlobalCameraData.Instance.CalculateDefaultZoom(), CameraLerp.LerpSmoothing.slowFastSlow));
			}
		}
	}

	// Token: 0x06001B95 RID: 7061 RVA: 0x000BA158 File Offset: 0x000B8358
	private void StartSwivel(Vector3 dir)
	{
		RotationController component = this.player.GetComponent<RotationController>();
		if (null != component)
		{
			component.StartLookingAtPosition(new Vector3?(this.player.transform.position + dir), RotationController.eRemovalStratagy.OnAlignment);
		}
	}

	// Token: 0x06001B96 RID: 7062 RVA: 0x000BA1A0 File Offset: 0x000B83A0
	private void StartWalk(Vector3 dir)
	{
		if (Dialogue.IsConversationActive())
		{
			return;
		}
		CharacterTargetingComponent component = this.player.GetComponent<CharacterTargetingComponent>();
		if (null != component)
		{
			component.SetMovementTarget(new Vector3?(this.player.transform.position + dir * 2f), true, false);
			this.player.TurnOffAllReticles();
		}
	}

	// Token: 0x06001B97 RID: 7063 RVA: 0x000BA208 File Offset: 0x000B8408
	private void ClosingSequenceUpdate()
	{
		OpeningAndClosingSequence.eClosingSequenceStage closingSequenceStage = this._closingSequenceStage;
		if (closingSequenceStage != OpeningAndClosingSequence.eClosingSequenceStage.autoPinch)
		{
			if (closingSequenceStage != OpeningAndClosingSequence.eClosingSequenceStage.none)
			{
			}
		}
		else
		{
			float num = (Time.time - this._autoPinchStartTime) / this.ClosingAutoPinchTime;
			if (num >= 1f)
			{
				this._cameraComponent.SetZoomDistance(0f);
				GameObject gameObject = PlayerManager.LocalPlayerGameObject();
				CharacterComponent characterComponent = null;
				if (null != gameObject)
				{
					characterComponent = gameObject.GetComponent<CharacterComponent>();
					if (null != characterComponent)
					{
						this.PlayStartOrEndAnimationSound(false);
						SpecialAnimationStateHandler.PlaySpecialAnimation(eSpecialAnimationVariety.DungeonEnd, characterComponent, true);
					}
				}
				base.StartCoroutine(this.WaitForClosingSequenceEnd(characterComponent));
			}
			else
			{
				num = Cinematic.Smooth(num, CameraLerp.LerpSmoothing.slowFastSlow);
				this._cameraComponent.SetZoomDistance(this._autoPinchStartZoom - num * this._autoPinchStartZoom);
			}
		}
	}

	// Token: 0x06001B98 RID: 7064 RVA: 0x000BA2D8 File Offset: 0x000B84D8
	private IEnumerator WaitForClosingSequenceEnd(CharacterComponent charTarget)
	{
		this._closingSequenceStage = OpeningAndClosingSequence.eClosingSequenceStage.none;
		float playTime = Time.time;
		while (this.IsSpecialAnimationPlaying(charTarget) && Time.time < playTime + 6f)
		{
			yield return null;
		}
		this.ClosingSequenceEnd();
		yield break;
	}

	// Token: 0x06001B99 RID: 7065 RVA: 0x000BA304 File Offset: 0x000B8504
	private void ClosingSequenceEnd()
	{
		PlayerController.LocalPlayerEnableNavigation();
		if (this._onClosingSequenceEnd != null)
		{
			this._onClosingSequenceEnd();
		}
	}

	// Token: 0x06001B9A RID: 7066 RVA: 0x000BA324 File Offset: 0x000B8524
	private void PlayStartOrEndAnimationSound(bool isStart)
	{
		eGender gender = CharacterManager.Instance.CurrentCharacter.GeneralRecord.gender;
		eClass @class = CharacterManager.Instance.CurrentCharacter.GeneralRecord.Class;
		FusionAudio.eEvent dungeonStartOrEndSound = CharacterConstants.GetDungeonStartOrEndSound(@class, gender, isStart);
		if (dungeonStartOrEndSound != FusionAudio.eEvent.None)
		{
			FusionAudio.PostEvent(dungeonStartOrEndSound, PlayerManager.LocalPlayerGameObject());
		}
	}

	// Token: 0x06001B9B RID: 7067 RVA: 0x000BA378 File Offset: 0x000B8578
	private bool IsSpecialAnimationPlaying(CharacterComponent charTarget)
	{
		return null != charTarget && charTarget.State == eCharacterState.SpecialAnimation && !charTarget.AnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.SpecialAnimationLoop
		});
	}

	// Token: 0x040015BA RID: 5562
	public bool debugEnd;

	// Token: 0x040015BB RID: 5563
	public bool debugStart;

	// Token: 0x040015BC RID: 5564
	public float OpeningAutoPinchTime = 1.25f;

	// Token: 0x040015BD RID: 5565
	public float ClosingAutoPinchTime = 1f;

	// Token: 0x040015BE RID: 5566
	private static OpeningAndClosingSequence _instance;

	// Token: 0x040015BF RID: 5567
	private OpeningAndClosingSequence.eClosingSequenceStage _closingSequenceStage = OpeningAndClosingSequence.eClosingSequenceStage.none;

	// Token: 0x040015C0 RID: 5568
	private float _autoPinchStartTime = -1f;

	// Token: 0x040015C1 RID: 5569
	private float _autoPinchStartZoom = -1f;

	// Token: 0x040015C2 RID: 5570
	private OpeningAndClosingSequence.ClosingSequenceBeginDelegate _onClosingSequenceBegin;

	// Token: 0x040015C3 RID: 5571
	private OpeningAndClosingSequence.ClosingSequenceEndDelegate _onClosingSequenceEnd;

	// Token: 0x040015C4 RID: 5572
	private OpeningAndClosingSequence.eOpeningSequenceStage _openingSequenceStage = OpeningAndClosingSequence.eOpeningSequenceStage.none;

	// Token: 0x040015C5 RID: 5573
	private Vector3 _spawnerFacingDirection = Vector3.right;

	// Token: 0x040015C6 RID: 5574
	private PlayerCameraComponent _cameraComponent;

	// Token: 0x040015C7 RID: 5575
	private PlayerController player;

	// Token: 0x040015C8 RID: 5576
	public bool shouldShowHUDAfterOpening = true;

	// Token: 0x02000329 RID: 809
	private enum eClosingSequenceStage
	{
		// Token: 0x040015CA RID: 5578
		autoPinch,
		// Token: 0x040015CB RID: 5579
		none
	}

	// Token: 0x0200032A RID: 810
	private enum eOpeningSequenceStage
	{
		// Token: 0x040015CD RID: 5581
		cutToCloseUp,
		// Token: 0x040015CE RID: 5582
		autoPinch,
		// Token: 0x040015CF RID: 5583
		none
	}

	// Token: 0x02000B74 RID: 2932
	// (Invoke) Token: 0x0600590C RID: 22796
	public delegate void ClosingSequenceBeginDelegate();

	// Token: 0x02000B75 RID: 2933
	// (Invoke) Token: 0x06005910 RID: 22800
	public delegate void ClosingSequenceEndDelegate();
}
