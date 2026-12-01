using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200045B RID: 1115
public class Interaction
{
	// Token: 0x060023D7 RID: 9175 RVA: 0x000D95BC File Offset: 0x000D77BC
	public static bool CanDialogueContinue(DialogueActionContainer currentDialoguePointActions)
	{
		return (!(null != PlayerCameraComponent.Instance) || !PlayerCameraComponent.Instance.IsCameraTransitioning()) && currentDialoguePointActions.HaveAllActionsExecuted();
	}

	// Token: 0x060023D8 RID: 9176 RVA: 0x000D95F8 File Offset: 0x000D77F8
	public void StopCoroutines()
	{
		this._allowCoroutines = false;
	}

	// Token: 0x060023D9 RID: 9177 RVA: 0x000D9604 File Offset: 0x000D7804
	public bool IsTapToProgress()
	{
		return this._dialogueData == null || Dialogue.DialogueData.Progression.tap == this._dialogueData.progressionMethod;
	}

	// Token: 0x060023DA RID: 9178 RVA: 0x000D9624 File Offset: 0x000D7824
	public bool IsDuringGameplay()
	{
		return this._dialogueData != null && this._dialogueData.isDuringGameplay;
	}

	// Token: 0x060023DB RID: 9179 RVA: 0x000D9640 File Offset: 0x000D7840
	public void Update()
	{
		if (this.ShouldAdvanceDialogue())
		{
			this.StepInteraction(true);
		}
		else
		{
			Dialogue.DialogueData.DialoguePoint currentDialoguePoint = this.GetCurrentDialoguePoint();
			if (currentDialoguePoint != null)
			{
				currentDialoguePoint.actions.Update();
			}
		}
	}

	// Token: 0x060023DC RID: 9180 RVA: 0x000D967C File Offset: 0x000D787C
	public void TryRaiseDialogueEvent()
	{
		Dialogue.DialogueData.DialoguePoint currentDialoguePoint = this.GetCurrentDialoguePoint();
		if (currentDialoguePoint != null)
		{
			currentDialoguePoint.actions.ForEachScriptableType<DialogueActionEvent>(delegate(DialogueActionEvent actionEvent)
			{
				actionEvent.Raise();
			});
		}
	}

	// Token: 0x060023DD RID: 9181 RVA: 0x000D96C0 File Offset: 0x000D78C0
	public void StepInteraction(bool stepForward)
	{
		if (this._dialogueData != null)
		{
			this.StepDialogue(stepForward);
		}
	}

	// Token: 0x060023DE RID: 9182 RVA: 0x000D96D4 File Offset: 0x000D78D4
	public Dialogue.DialogueData GetDialogueData()
	{
		return this._dialogueData;
	}

	// Token: 0x060023DF RID: 9183 RVA: 0x000D96DC File Offset: 0x000D78DC
	public static void SetUpNewCamera(Dialogue.DialogueData.DialoguePointCamera conversation, CharacterModel inputCaller, List<Dialogue.DialogueData.DialoguePoint> dialoguePoints, PlayerCameraComponent playerCam)
	{
		if (null == conversation.camera)
		{
			return;
		}
		Type type = conversation.camera.GetType();
		if (typeof(GameCameraParams) == type)
		{
			if (null != playerCam)
			{
				GameCameraParams gameCameraParams = (GameCameraParams)conversation.camera;
				switch (conversation.targets)
				{
				case Dialogue.DialogueData.DialoguePointCamera.CameraTargets.localPlayer:
					GameCameraParams.EnterLocalPlayerToGameCamera(gameCameraParams, playerCam, conversation.GetCameraLerp());
					break;
				case Dialogue.DialogueData.DialoguePointCamera.CameraTargets.caller:
				{
					GameObject gameObject = CharacterComponent.FindCharacter(inputCaller, SpawnerLocationComponent.eConversationTag.None);
					if (null != gameObject)
					{
						if (inputCaller.isPlayer && gameCameraParams.gameCamera)
						{
							playerCam.EnterFixedOffsetGameCamera(conversation.GetCameraLerp());
						}
						else
						{
							List<GameObject> list = new List<GameObject>();
							list.Add(gameObject);
							playerCam.EnterGameCamera(ref list, ref gameCameraParams, conversation.GetCameraLerp());
						}
					}
					break;
				}
				case Dialogue.DialogueData.DialoguePointCamera.CameraTargets.all:
				{
					List<GameObject> list2 = new List<GameObject>();
					Interaction.GetAllInteractionParticipants(ref list2, dialoguePoints);
					if (list2.Count > 0)
					{
						playerCam.EnterGameCamera(ref list2, ref gameCameraParams, conversation.GetCameraLerp());
					}
					break;
				}
				}
			}
		}
		else if (typeof(CinematicCameraParams) == type)
		{
			if (null != conversation.cinematic)
			{
				if (conversation.IsCinematicAPrefabRequiringInstantiation())
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(conversation.cinematic);
					if (null != gameObject2 && gameObject2.activeInHierarchy)
					{
						Cinematic.Play(gameObject2.GetComponent<Cinematic>(), PlayerManager.LocalPlayerGameObject());
					}
				}
				else
				{
					Cinematic.Play(conversation.cinematic.GetComponent<Cinematic>(), PlayerManager.LocalPlayerGameObject());
				}
			}
		}
		else if (typeof(WorldCameraParams) == type)
		{
			WorldCameraParams worldCamParams = (WorldCameraParams)conversation.camera;
			if (null != playerCam)
			{
				playerCam.EnterWorldCamera(worldCamParams, conversation.GetCameraLerp());
			}
		}
	}

	// Token: 0x060023E0 RID: 9184 RVA: 0x000D98B4 File Offset: 0x000D7AB4
	public void PreStart(ref Dialogue.DialogueData interactionContainer)
	{
		this._dialogueData = interactionContainer;
	}

	// Token: 0x060023E1 RID: 9185 RVA: 0x000D98C0 File Offset: 0x000D7AC0
	public void Start(Interaction.DialogueAdvanceDelegate callback)
	{
		this.Start(ref this._dialogueData.dialoguePoints, callback);
	}

	// Token: 0x060023E2 RID: 9186 RVA: 0x000D98D4 File Offset: 0x000D7AD4
	public void Start(ref List<Dialogue.DialogueData.DialoguePoint> interactions, Interaction.DialogueAdvanceDelegate callback)
	{
		this._onDialogueAdvance = null;
		if (callback != null)
		{
			this._onDialogueAdvance = (Interaction.DialogueAdvanceDelegate)Delegate.Combine(this._onDialogueAdvance, callback);
		}
		else if (this._dialogueData != null && this._dialogueData.isDuringGameplay)
		{
			this._onDialogueAdvance = (Interaction.DialogueAdvanceDelegate)Delegate.Combine(this._onDialogueAdvance, new Interaction.DialogueAdvanceDelegate(this.AdvanceChatBubbles));
		}
		this._dialoguePoints = interactions;
		this._currentInteraction = -1;
		this.StepInteraction(true);
	}

	// Token: 0x060023E3 RID: 9187 RVA: 0x000D9960 File Offset: 0x000D7B60
	public bool IsAtBegining()
	{
		return this._currentInteraction <= 0;
	}

	// Token: 0x060023E4 RID: 9188 RVA: 0x000D9970 File Offset: 0x000D7B70
	public bool IsActiveDialoguePoint(Dialogue.DialogueData.DialoguePoint point)
	{
		return point != null && this.GetCurrentDialoguePoint() == point;
	}

	// Token: 0x060023E5 RID: 9189 RVA: 0x000D9984 File Offset: 0x000D7B84
	public void StepDialogue(bool stepForward)
	{
		if (this.IsAtBegining() && !stepForward)
		{
			return;
		}
		Dialogue.DialogueData.DialoguePoint currentDialoguePoint = this.GetCurrentDialoguePoint();
		if (currentDialoguePoint != null)
		{
			currentDialoguePoint.actions.StopExecute();
		}
		this._currentInteraction += ((!stepForward) ? -1 : 1);
		Dialogue.DialogueData.DialoguePoint currentDialoguePoint2 = this.GetCurrentDialoguePoint();
		if (currentDialoguePoint2 != null)
		{
			currentDialoguePoint2.animationSequence.Execute();
			currentDialoguePoint2.actions.StartExecute();
		}
		if (this._onDialogueAdvance != null)
		{
			this._onDialogueAdvance(currentDialoguePoint2);
		}
		if (currentDialoguePoint2 == null)
		{
			Dialogue.Stop(true);
		}
		this._lastAdvanceTime = UnityEngine.Time.time;
		this.TryRaiseDialogueEvent();
	}

	// Token: 0x060023E6 RID: 9190 RVA: 0x000D9A2C File Offset: 0x000D7C2C
	public void AdvanceChatBubbles(Dialogue.DialogueData.DialoguePoint conversation)
	{
		if (conversation != null)
		{
			GameObject gameObject = CharacterComponent.FindCharacter(conversation.caller, SpawnerLocationComponent.eConversationTag.None);
			if (null != gameObject)
			{
				ShowChatBubble component = gameObject.GetComponent<ShowChatBubble>();
				if (null != component)
				{
					CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
					if (currentCharacter == null || currentCharacter.GeneralRecord.gender == eGender.Male)
					{
						component.Show(GlobalStringData.GetKeyFromCommentedKey(conversation.callForMalePlayerCharacter), 4f);
					}
					else
					{
						component.Show(GlobalStringData.GetKeyFromCommentedKey(conversation.callForFemalePlayerCharacter), 4f);
					}
				}
			}
		}
	}

	// Token: 0x060023E7 RID: 9191 RVA: 0x000D9AC8 File Offset: 0x000D7CC8
	public static void GetAllInteractionParticipants(ref List<GameObject> outParticipants, List<Dialogue.DialogueData.DialoguePoint> dialoguePoints)
	{
		if (dialoguePoints != null)
		{
			for (int i = 0; i < dialoguePoints.Count; i++)
			{
				if (dialoguePoints[i] != null)
				{
					GameObject gameObject = CharacterComponent.FindCharacter(dialoguePoints[i].caller, SpawnerLocationComponent.eConversationTag.None);
					if (null != gameObject && !outParticipants.Contains(gameObject))
					{
						outParticipants.Add(gameObject);
					}
				}
			}
		}
	}

	// Token: 0x060023E8 RID: 9192 RVA: 0x000D9B34 File Offset: 0x000D7D34
	public static bool UsesParticipant(List<Dialogue.DialogueData.DialoguePoint> dialoguePoints, GameObject participant)
	{
		if (dialoguePoints != null)
		{
			for (int i = 0; i < dialoguePoints.Count; i++)
			{
				if (dialoguePoints[i] != null)
				{
					GameObject y = CharacterComponent.FindCharacter(dialoguePoints[i].caller, SpawnerLocationComponent.eConversationTag.None);
					if (null != y && participant == y)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060023E9 RID: 9193 RVA: 0x000D9B98 File Offset: 0x000D7D98
	public Dialogue.DialogueData.DialoguePoint GetCurrentDialoguePoint()
	{
		if (this._dialoguePoints != null && this._currentInteraction >= 0 && this._currentInteraction < this._dialoguePoints.Count)
		{
			return this._dialoguePoints[this._currentInteraction];
		}
		return null;
	}

	// Token: 0x060023EA RID: 9194 RVA: 0x000D9BE8 File Offset: 0x000D7DE8
	public List<Dialogue.DialogueData.DialoguePoint> GetAllDialoguePoints()
	{
		return this._dialoguePoints;
	}

	// Token: 0x060023EB RID: 9195 RVA: 0x000D9BF0 File Offset: 0x000D7DF0
	public void LockCharacterRotation(RotationController roto, Vector3 lookAt, bool isStart)
	{
		if (null != roto)
		{
			if (roto.IsBeingExclusivlyRotated())
			{
				if (!this.IsCharacterRotationLockedForDialogue(roto))
				{
					return;
				}
				roto.ExclusivelyRotate(false);
			}
			else if (!this.IsCharacterRotationLockedForDialogue(roto))
			{
				this._rotationLockedCharacters.Add(roto);
			}
			if (isStart)
			{
				roto.StartLookingAtPosition(new Vector3?(lookAt), RotationController.eRemovalStratagy.OnAlignment);
			}
			else
			{
				roto.UpdateLookAtPosition(new Vector3?(lookAt), RotationController.eRemovalStratagy.OnAlignment);
			}
			roto.ExclusivelyRotate(true);
		}
	}

	// Token: 0x060023EC RID: 9196 RVA: 0x000D9C78 File Offset: 0x000D7E78
	public void ClearCharacterRotationLocks()
	{
		for (int i = 0; i < this._rotationLockedCharacters.Count; i++)
		{
			if (null != this._rotationLockedCharacters[i])
			{
				this._rotationLockedCharacters[i].ExclusivelyRotate(false);
			}
		}
	}

	// Token: 0x060023ED RID: 9197 RVA: 0x000D9CCC File Offset: 0x000D7ECC
	public void SwitchCharacterTeam(NPCStatsComponent stats)
	{
		if (null != stats && stats.Team == eTeamId.Enemy)
		{
			if (!this._teamChangedCharacters.Contains(stats))
			{
				this._teamChangedCharacters.Add(stats);
			}
			stats.ChangeTeamToInteractable();
		}
	}

	// Token: 0x060023EE RID: 9198 RVA: 0x000D9D14 File Offset: 0x000D7F14
	public void SwitchCharactersBackToPreviousTeam()
	{
		for (int i = 0; i < this._teamChangedCharacters.Count; i++)
		{
			if (null != this._teamChangedCharacters[i])
			{
				this._teamChangedCharacters[i].ChangeTeamToEnemy();
			}
		}
	}

	// Token: 0x060023EF RID: 9199 RVA: 0x000D9D68 File Offset: 0x000D7F68
	public void FlagCharacterAsAnimated(CharacterComponent charComp)
	{
		if (null == charComp)
		{
			return;
		}
		this.HideCallerWeapon(charComp.gameObject);
		if (this._animatedCharacters.Find((DialogueParticipantAnimated alreadyAnimated) => alreadyAnimated.StillExists && alreadyAnimated.TheCharComp == charComp) == null)
		{
			this._animatedCharacters.Add(new DialogueParticipantAnimated(charComp));
		}
	}

	// Token: 0x060023F0 RID: 9200 RVA: 0x000D9DDC File Offset: 0x000D7FDC
	public void ClearCharacterInfo()
	{
		this._rotationLockedCharacters.Clear();
		this._teamChangedCharacters.Clear();
		this._animatedCharacters.Clear();
		this._suspendedCharacters.Clear();
	}

	// Token: 0x060023F1 RID: 9201 RVA: 0x000D9E18 File Offset: 0x000D8018
	public void OnStopDialogue()
	{
		DialogueActionLerpTo.OnStopDialogue();
	}

	// Token: 0x060023F2 RID: 9202 RVA: 0x000D9E20 File Offset: 0x000D8020
	public void SetDialogueState(CharacterComponent charComp, bool doEnterDialogueState)
	{
		if (null == charComp)
		{
			return;
		}
		if (doEnterDialogueState)
		{
			this.FlagCharacterAsAnimated(charComp);
			if (charComp.State == eCharacterState.Death)
			{
				UnityEngine.Debug.LogError("Trying to set dialogue state for dead guy");
				return;
			}
			charComp.State = eCharacterState.Dialogue;
			AnimationSequence.SetAnimationState(eDialogueAnimationSubState.None, charComp, false, false, false, false, false, false);
			if (null != charComp.TargetingComponent)
			{
				charComp.TargetingComponent.SetMovementTarget(null, true, false);
				charComp.TargetingComponent.SetAttackTarget(null, true);
			}
			this.SwitchCharacterTeam(charComp.gameObject.GetComponent<NPCStatsComponent>());
			if (charComp.LocomotionComponent != null)
			{
				charComp.LocomotionComponent.Stop();
			}
		}
		else
		{
			if (charComp.State == eCharacterState.Idle)
			{
				return;
			}
			this.StopMonitoringWeaponCommSwapping(charComp.gameObject);
			AnimationSequence.SetAnimationState(eDialogueAnimationSubState.Exit, charComp, false, false, false, false, false, false);
		}
	}

	// Token: 0x060023F3 RID: 9203 RVA: 0x000D9EFC File Offset: 0x000D80FC
	public void EnterParticipantsToDialogue()
	{
		if (this._dialogueData.dialoguePoints != null)
		{
			PlayerController playerController = PlayerManager.LocalPlayerController();
			bool flag = false;
			GameObject gameObject = (!(playerController != null)) ? null : playerController.gameObject;
			for (int i = 0; i < this._dialogueData.dialoguePoints.Count; i++)
			{
				if (this._dialogueData.dialoguePoints[i] != null)
				{
					GameObject gameObject2 = CharacterComponent.FindCharacter(this._dialogueData.dialoguePoints[i].caller, SpawnerLocationComponent.eConversationTag.None);
					this.SetDialogueState((!(null != gameObject2)) ? null : gameObject2.GetComponent<CharacterComponent>(), true);
					this.StartMonitoringWeaponCommSwapping(gameObject2);
					if (gameObject2 == gameObject && gameObject2 != null)
					{
						flag = true;
					}
				}
			}
			if (!flag && null != gameObject)
			{
				this.SetDialogueState(playerController.CharacterComponent, true);
				this.StartMonitoringWeaponCommSwapping(gameObject);
			}
			if (null != playerController)
			{
				playerController.TurnOffAllReticles();
			}
		}
	}

	// Token: 0x060023F4 RID: 9204 RVA: 0x000DA00C File Offset: 0x000D820C
	public void ExitParticipantsFromDialogue()
	{
		for (int i = 0; i < this._animatedCharacters.Count; i++)
		{
			if (null != this._animatedCharacters[i].TheCharComp && this._animatedCharacters[i].TheCharComp.State == eCharacterState.Dialogue)
			{
				this.SetDialogueState(this._animatedCharacters[i].TheCharComp, false);
			}
		}
	}

	// Token: 0x060023F5 RID: 9205 RVA: 0x000DA088 File Offset: 0x000D8288
	public void RenderProxyOverworldPlayers(bool active)
	{
		if (GameStateManager.Instance.GetGameState<GameStateOverworld>() != null)
		{
			OverworldInfoHandler.Instance.RenderAllProxyPlayers(active);
		}
	}

	// Token: 0x060023F6 RID: 9206 RVA: 0x000DA0A4 File Offset: 0x000D82A4
	public void UnSuspendDialogue(GameObject characterToUnSuspend)
	{
		for (int i = 0; i < this._suspendedCharacters.Count; i++)
		{
			if (null != this._suspendedCharacters[i] && this._suspendedCharacters[i].State != eCharacterState.Dialogue && this._suspendedCharacters[i].gameObject == characterToUnSuspend)
			{
				UnityEngine.Debug.Log("Unsuspending " + characterToUnSuspend.name);
				PlayerController playerController = PlayerManager.LocalPlayerController();
				if (null != playerController && playerController.gameObject == this._suspendedCharacters[i].gameObject)
				{
					playerController.TurnOffAllReticles();
				}
				this.SetDialogueState(this._suspendedCharacters[i], true);
				this._suspendedCharacters.Remove(this._suspendedCharacters[i]);
				return;
			}
		}
	}

	// Token: 0x060023F7 RID: 9207 RVA: 0x000DA194 File Offset: 0x000D8394
	public void SuspendDialogue(GameObject gameObject)
	{
		for (int i = 0; i < this._suspendedCharacters.Count; i++)
		{
			if (null != this._suspendedCharacters[i])
			{
				GameObject gameObject2 = this._suspendedCharacters[i].gameObject;
				if (gameObject2.GetInstanceID() == gameObject.GetInstanceID())
				{
					return;
				}
			}
		}
		for (int j = 0; j < this._animatedCharacters.Count; j++)
		{
			if (null != this._animatedCharacters[j].TheCharComp && this._animatedCharacters[j].TheCharComp.State != eCharacterState.Idle)
			{
				GameObject gameObject3 = this._animatedCharacters[j].TheCharComp.gameObject;
				if (gameObject3.GetInstanceID() == gameObject.GetInstanceID())
				{
					this._suspendedCharacters.Add(this._animatedCharacters[j].TheCharComp);
					this.SetDialogueState(this._animatedCharacters[j].TheCharComp, false);
					return;
				}
			}
		}
	}

	// Token: 0x060023F8 RID: 9208 RVA: 0x000DA2AC File Offset: 0x000D84AC
	private bool IsCharacterRotationLockedForDialogue(RotationController roto)
	{
		return this._rotationLockedCharacters.Contains(roto);
	}

	// Token: 0x060023F9 RID: 9209 RVA: 0x000DA2BC File Offset: 0x000D84BC
	private bool ShouldAdvanceDialogue()
	{
		bool flag = !this.IsTapToProgress() && UnityEngine.Time.time - this._lastAdvanceTime > this._dialogueData.progressionTime;
		if (flag)
		{
			return true;
		}
		Dialogue.DialogueData.DialoguePoint currentDialoguePoint = this.GetCurrentDialoguePoint();
		return currentDialoguePoint != null && currentDialoguePoint.actionsOnly && Interaction.CanDialogueContinue(currentDialoguePoint.actions);
	}

	// Token: 0x060023FA RID: 9210 RVA: 0x000DA324 File Offset: 0x000D8524
	private void HideCallerWeapon(GameObject characterGameObject)
	{
		if (null == characterGameObject)
		{
			return;
		}
	}

	// Token: 0x060023FB RID: 9211 RVA: 0x000DA334 File Offset: 0x000D8534
	private void StartMonitoringWeaponCommSwapping(GameObject player)
	{
		if (player != null)
		{
			AnimationController component = player.GetComponent<AnimationController>();
			if (component != null && !this._animatedCharactersBeingMonitoredForWeaponSwapping.ContainsKey(component))
			{
				component.OnShowWeaponEvent += this.UnholsterWeapon;
				component.OnHideWeaponEvent += this.HolsterWeapon;
				component.OnShowCommEvent += this.ShowComm;
				component.OnHideCommEvent += this.HideComm;
				component.OnWeaponSpecialOnEvent += this.WeaponSpecialOn;
				component.OnWeaponSpecialOffEvent += this.WeaponSpecialOff;
				CharacterComponent charComp = component.GetComponent<CharacterComponent>();
				DialogueParticipantAnimated dialogueParticipantAnimated = this._animatedCharacters.Find((DialogueParticipantAnimated alreadyAnimated) => alreadyAnimated.StillExists && alreadyAnimated.TheCharComp == charComp);
				if (dialogueParticipantAnimated != null)
				{
					if (this._animatedCharactersBeingMonitoredForWeaponSwapping.ContainsKey(component))
					{
						this._animatedCharactersBeingMonitoredForWeaponSwapping[component] = dialogueParticipantAnimated;
					}
					else
					{
						this._animatedCharactersBeingMonitoredForWeaponSwapping.Add(component, dialogueParticipantAnimated);
					}
				}
				Coroutines.Run(this.HideWeaponAfterDialogIntro(component));
			}
		}
	}

	// Token: 0x060023FC RID: 9212 RVA: 0x000DA44C File Offset: 0x000D864C
	private IEnumerator HideWeaponAfterDialogIntro(AnimationController animController)
	{
		while (this._allowCoroutines && animController != null && !animController.IsInDialogueState() && this._animatedCharactersBeingMonitoredForWeaponSwapping.ContainsKey(animController))
		{
			yield return null;
		}
		if (this._allowCoroutines && animController != null && this._animatedCharactersBeingMonitoredForWeaponSwapping.ContainsKey(animController))
		{
			eDialogueAnimationSubState targetDialogSubState = animController.GetDialogueAnimationSubState();
			bool usingComm = targetDialogSubState == eDialogueAnimationSubState.Communicator || targetDialogSubState == eDialogueAnimationSubState.CommunicatorListen;
			eCharacterAnimationState introState = (!usingComm) ? eCharacterAnimationState.DialogueEnter : eCharacterAnimationState.DialogueCommunicatorCommunicatorEnter;
			eCharacterAnimationState[] statesToHideWeapon = (!usingComm) ? AnimationController.StatesToHideWeaponAfterDialogEnter : AnimationController.StatesToHideWeaponAfterCommEnter;
			bool playingIntroPrev = animController.IsInCharacterState(new eCharacterAnimationState[]
			{
				introState
			});
			while (this._allowCoroutines && animController != null && animController.IsInDialogueState() && this._animatedCharactersBeingMonitoredForWeaponSwapping.ContainsKey(animController))
			{
				bool playingIntro = animController.IsInCharacterState(new eCharacterAnimationState[]
				{
					introState
				});
				if (playingIntroPrev && !playingIntro)
				{
					if (animController.IsInCharacterState(statesToHideWeapon))
					{
						this.HolsterWeapon(animController);
					}
					break;
				}
				playingIntroPrev = playingIntro;
				yield return null;
			}
		}
		yield break;
	}

	// Token: 0x060023FD RID: 9213 RVA: 0x000DA478 File Offset: 0x000D8678
	private void StopMonitoringWeaponCommSwapping(GameObject player)
	{
		Coroutines.Run(this.DoStopMonitoringWeaponCommSwapping(player));
	}

	// Token: 0x060023FE RID: 9214 RVA: 0x000DA488 File Offset: 0x000D8688
	private IEnumerator DoStopMonitoringWeaponCommSwapping(GameObject player)
	{
		AnimationController animController = player.GetComponent<AnimationController>();
		if (animController != null)
		{
			while (this._allowCoroutines && animController != null && animController.IsInDialogueState())
			{
				yield return null;
			}
			if (animController != null)
			{
				animController.OnShowWeaponEvent -= this.UnholsterWeapon;
				animController.OnHideWeaponEvent -= this.HolsterWeapon;
				animController.OnShowCommEvent -= this.ShowComm;
				animController.OnHideCommEvent -= this.HideComm;
				animController.OnWeaponSpecialOnEvent -= this.WeaponSpecialOn;
				animController.OnWeaponSpecialOffEvent -= this.WeaponSpecialOff;
				this.HideComm(animController);
				if (GameStateManager.Instance.State == eGameState.Overworld)
				{
					this.HolsterWeapon(animController);
				}
				else
				{
					this.UnholsterWeapon(animController);
				}
				if (player != null && this._animatedCharactersBeingMonitoredForWeaponSwapping.ContainsKey(animController))
				{
					this._animatedCharactersBeingMonitoredForWeaponSwapping.Remove(animController);
				}
			}
		}
		yield break;
	}

	// Token: 0x060023FF RID: 9215 RVA: 0x000DA4B4 File Offset: 0x000D86B4
	private void UnholsterWeapon(AnimationController animController)
	{
		if (GameStateManager.Instance.State != eGameState.Overworld)
		{
			Holstering component = animController.GetComponent<Holstering>();
			if (null != component)
			{
				component.Unholster();
			}
		}
	}

	// Token: 0x06002400 RID: 9216 RVA: 0x000DA4EC File Offset: 0x000D86EC
	private void HolsterWeapon(AnimationController animController)
	{
		Holstering component = animController.GetComponent<Holstering>();
		if (null != component)
		{
			component.Holster();
		}
	}

	// Token: 0x06002401 RID: 9217 RVA: 0x000DA514 File Offset: 0x000D8714
	private void ShowComm(AnimationController animController)
	{
		if (this._animatedCharactersBeingMonitoredForWeaponSwapping.ContainsKey(animController))
		{
			DialogueParticipantAnimated dialogueParticipantAnimated = this._animatedCharactersBeingMonitoredForWeaponSwapping[animController];
			if (dialogueParticipantAnimated != null && dialogueParticipantAnimated.StillExists)
			{
				dialogueParticipantAnimated.ShowComm();
			}
		}
	}

	// Token: 0x06002402 RID: 9218 RVA: 0x000DA558 File Offset: 0x000D8758
	private void HideComm(AnimationController animController)
	{
		if (this._animatedCharactersBeingMonitoredForWeaponSwapping.ContainsKey(animController))
		{
			DialogueParticipantAnimated dialogueParticipantAnimated = this._animatedCharactersBeingMonitoredForWeaponSwapping[animController];
			if (dialogueParticipantAnimated != null && dialogueParticipantAnimated.StillExists)
			{
				dialogueParticipantAnimated.HideComm();
			}
		}
	}

	// Token: 0x06002403 RID: 9219 RVA: 0x000DA59C File Offset: 0x000D879C
	private void WeaponSpecialOn(AnimationController animController)
	{
		WeaponController componentInChildren = animController.GetComponentInChildren<WeaponController>();
		if (null != componentInChildren && componentInChildren.IsReady())
		{
			componentInChildren.WeaponSpecialOn(false);
		}
	}

	// Token: 0x06002404 RID: 9220 RVA: 0x000DA5D0 File Offset: 0x000D87D0
	private void WeaponSpecialOff(AnimationController animController)
	{
		WeaponController componentInChildren = animController.GetComponentInChildren<WeaponController>();
		if (null != componentInChildren && componentInChildren.IsReady())
		{
			componentInChildren.WeaponSpecialOff(false);
		}
	}

	// Token: 0x04002FEB RID: 12267
	private const int InteractionNotStarted = -1;

	// Token: 0x04002FEC RID: 12268
	private Interaction.DialogueAdvanceDelegate _onDialogueAdvance;

	// Token: 0x04002FED RID: 12269
	private List<Dialogue.DialogueData.DialoguePoint> _dialoguePoints;

	// Token: 0x04002FEE RID: 12270
	private int _currentInteraction = -1;

	// Token: 0x04002FEF RID: 12271
	private Dialogue.DialogueData _dialogueData;

	// Token: 0x04002FF0 RID: 12272
	private float _lastAdvanceTime = -1f;

	// Token: 0x04002FF1 RID: 12273
	private List<RotationController> _rotationLockedCharacters = new List<RotationController>();

	// Token: 0x04002FF2 RID: 12274
	private List<NPCStatsComponent> _teamChangedCharacters = new List<NPCStatsComponent>();

	// Token: 0x04002FF3 RID: 12275
	private List<DialogueParticipantAnimated> _animatedCharacters = new List<DialogueParticipantAnimated>();

	// Token: 0x04002FF4 RID: 12276
	private List<CharacterComponent> _suspendedCharacters = new List<CharacterComponent>();

	// Token: 0x04002FF5 RID: 12277
	private Dictionary<AnimationController, DialogueParticipantAnimated> _animatedCharactersBeingMonitoredForWeaponSwapping = new Dictionary<AnimationController, DialogueParticipantAnimated>();

	// Token: 0x04002FF6 RID: 12278
	private bool _allowCoroutines = true;

	// Token: 0x02000B7E RID: 2942
	// (Invoke) Token: 0x06005934 RID: 22836
	public delegate void DialogueAdvanceDelegate(Dialogue.DialogueData.DialoguePoint conversation);
}
