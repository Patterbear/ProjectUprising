using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using Fabric;
using UnityEngine;

// Token: 0x020002C9 RID: 713
public class Dialogue : MonoBehaviour
{
	// Token: 0x17000358 RID: 856
	// (get) Token: 0x060017EE RID: 6126 RVA: 0x000A7540 File Offset: 0x000A5740
	public static DialogueHUDLogic HudLogic
	{
		get
		{
			return DialogueHUDLogic.HudLogic;
		}
	}

	// Token: 0x17000359 RID: 857
	// (get) Token: 0x060017EF RID: 6127 RVA: 0x000A7548 File Offset: 0x000A5748
	public static ConversationModel MostRecentOrActiveConversation
	{
		get
		{
			return Dialogue._mostRecentOrActiveConversation;
		}
	}

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x060017F0 RID: 6128 RVA: 0x000A7550 File Offset: 0x000A5750
	private static Interaction Interact
	{
		get
		{
			if (Dialogue._interaction == null)
			{
				Dialogue._interaction = new Interaction();
			}
			return Dialogue._interaction;
		}
	}

	// Token: 0x060017F1 RID: 6129 RVA: 0x000A756C File Offset: 0x000A576C
	public static void Play(ConversationModel conversation)
	{
		Dialogue.LogPlay(conversation.GetId());
		Dialogue.Play(conversation.dialogueData, conversation);
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		QuestModel currentQuest = QuestManager.Instance().GetCurrentQuest();
		QuestObjectiveModel currentObjective = QuestManager.Instance().GetCurrentObjective();
		Hashtable hashtable = FusionTelemetry.CreateEventTable(currentCharacter);
		hashtable["dialogue_name"] = conversation.GetName();
		hashtable["quest_id"] = currentQuest.questGuid;
		hashtable["quest_index"] = currentQuest.QuestIndex;
		hashtable["quest_name"] = currentQuest.questName;
		if (currentObjective != null)
		{
			hashtable["objective_name"] = currentObjective.objectiveName;
			hashtable["objective_index"] = currentQuest.GetQuestObjectiveIndex(currentObjective);
		}
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.DIALOGUE, 1, hashtable, false);
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x000A7640 File Offset: 0x000A5840
	private static void UnloadAudioPrefab()
	{
		if (Dialogue._conversationAudioPrefabIsLoaded)
		{
			if (Dialogue._conversationAudioPrefabInstance != null)
			{
				FabricManager.Instance.UnloadAsset(HierarchyUtils.GetTransformPath(Dialogue._conversationAudioPrefabInstance.transform, '_'), true);
				FusionAudio.LogDebugInfo(string.Format("Dialogue: Unloaded conversation audio prefab {0}", Dialogue._conversationAudioPrefabInstance.name));
				UnityEngine.Object.Destroy(Dialogue._conversationAudioPrefabInstance);
			}
			Dialogue._conversationAudioPrefabInstance = null;
			Dialogue._conversationAudioPrefabIsLoaded = false;
		}
	}

	// Token: 0x060017F3 RID: 6131 RVA: 0x000A76B4 File Offset: 0x000A58B4
	public static void Stop(bool sendEvents = true)
	{
		Dialogue.UnloadAudioPrefab();
		if (Dialogue._activeDialogue != null)
		{
			Dialogue.DialogueData.DialoguePoint currentDialoguePoint = Dialogue.Interact.GetCurrentDialoguePoint();
			if (currentDialoguePoint != null)
			{
				currentDialoguePoint.actions.StopExecute();
			}
			if (!Dialogue._activeDialogue.exitAnimationSequence.ContainsTracks() && !Dialogue.ContainsScriptableAnimationTracks(Dialogue._activeDialogue.exitActions))
			{
				Dialogue.Interact.ExitParticipantsFromDialogue();
			}
			Dialogue._activeDialogue.exitAnimationSequence.Execute();
			Dialogue._activeDialogue.exitActions.StartExecuteAndStopExecute();
			if (Dialogue._conversationAnimators != null)
			{
				for (int i = 0; i < Dialogue._conversationAnimators.Length; i++)
				{
					if (Dialogue._conversationAnimators[i] != null)
					{
						Dialogue._conversationAnimators[i].cullingMode = Dialogue._animatorsCullingMode[i];
					}
				}
			}
			Dialogue.Interact.RenderProxyOverworldPlayers(true);
			if (Dialogue.DoesConversationRequireFullScreenUI(Dialogue._activeDialogue))
			{
				PlayerController.LocalPlayerEnableNavigation();
			}
			Dialogue.Interact.ClearCharacterRotationLocks();
			Dialogue.Interact.SwitchCharactersBackToPreviousTeam();
			Dialogue.Interact.ClearCharacterInfo();
			Dialogue.Interact.OnStopDialogue();
			Dialogue.DialogueData.DialoguePointCamera exitCamera = Dialogue._activeDialogue.GetExitCamera();
			if (exitCamera != null)
			{
				Interaction.SetUpNewCamera(exitCamera, null, Dialogue._activeDialogue.dialoguePoints, PlayerCameraComponent.Instance);
			}
			else if (!Dialogue._activeDialogue.exitActions.ContainsScriptableAction<DialogueActionCamera>() && null != Camera.main && null != PlayerCameraComponent.Instance)
			{
				CameraLerp defaultDialogueLerp = GlobalDialogueData.Instance.defaultDialogueLerp;
				PlayerCameraComponent.Instance.EnterFixedOffsetGameCamera(defaultDialogueLerp);
			}
			if (!Dialogue._activeDialogue.isDuringGameplay && Dialogue._activeDialogue.dialoguePoints.Count > 0 && Dialogue._activeDialogue.removeDialogueHUDOnExit)
			{
				DialogueHUDLogic hudLogic = Dialogue.HudLogic;
				if (null != hudLogic && null != UIWindowingSystem.Instance)
				{
					UIWindowingSystem.Instance.CloseWindow(hudLogic.Window, true);
				}
			}
			Dialogue._activeDialogue = null;
			if (sendEvents)
			{
				if (Dialogue.onInteractionEnd != null)
				{
					Dialogue.onInteractionEnd();
				}
				global::EventManager.instance.Raise(new DialogueEvent(DialogueEvent.EventType.stop, Dialogue.MostRecentOrActiveConversation));
			}
		}
	}

	// Token: 0x060017F4 RID: 6132 RVA: 0x000A78E0 File Offset: 0x000A5AE0
	public static void ClearActiveDialog()
	{
		Dialogue.UnloadAudioPrefab();
		Dialogue._activeDialogue = null;
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x000A78F0 File Offset: 0x000A5AF0
	public static bool IsConversationActive()
	{
		return null != Dialogue._activeDialogue;
	}

	// Token: 0x060017F6 RID: 6134 RVA: 0x000A7900 File Offset: 0x000A5B00
	public static bool IsGameplayConversationActive()
	{
		return Dialogue.IsConversationActive() && Dialogue._activeDialogue.isDuringGameplay;
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x000A791C File Offset: 0x000A5B1C
	public static bool IsNoneGameplayConversationActive()
	{
		return Dialogue.IsConversationActive() && !Dialogue._activeDialogue.isDuringGameplay;
	}

	// Token: 0x060017F8 RID: 6136 RVA: 0x000A7938 File Offset: 0x000A5B38
	public static Interaction GetActiveInteraction()
	{
		if (Dialogue.IsConversationActive())
		{
			return Dialogue.Interact;
		}
		return null;
	}

	// Token: 0x060017F9 RID: 6137 RVA: 0x000A794C File Offset: 0x000A5B4C
	public static void AddStartCallback(Dialogue.InteractionStartDelegate callback)
	{
		Dialogue.RemoveStartCallback(callback);
		Dialogue.onInteractionStart = (Dialogue.InteractionStartDelegate)Delegate.Combine(Dialogue.onInteractionStart, callback);
	}

	// Token: 0x060017FA RID: 6138 RVA: 0x000A796C File Offset: 0x000A5B6C
	public static void RemoveStartCallback(Dialogue.InteractionStartDelegate callback)
	{
		Dialogue.onInteractionStart = (Dialogue.InteractionStartDelegate)Delegate.Remove(Dialogue.onInteractionStart, callback);
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x000A7984 File Offset: 0x000A5B84
	public static void AddEndCallback(Dialogue.InteractionEndDelegate callback)
	{
		Dialogue.RemoveEndCallback(callback);
		Dialogue.onInteractionEnd = (Dialogue.InteractionEndDelegate)Delegate.Combine(Dialogue.onInteractionEnd, callback);
	}

	// Token: 0x060017FC RID: 6140 RVA: 0x000A79A4 File Offset: 0x000A5BA4
	public static void RemoveEndCallback(Dialogue.InteractionEndDelegate callback)
	{
		Dialogue.onInteractionEnd = (Dialogue.InteractionEndDelegate)Delegate.Remove(Dialogue.onInteractionEnd, callback);
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x000A79BC File Offset: 0x000A5BBC
	public static void SuspendDialogue(GameObject obj, eCharacterState newState)
	{
		if (Dialogue._activeDialogue == null)
		{
			return;
		}
		Dialogue.Interact.SuspendDialogue(obj);
		CharacterComponent component = obj.GetComponent<CharacterComponent>();
		if (component != null)
		{
			component.State = newState;
		}
		DebugSystem.Log("Newstate = " + newState, LogType.Log);
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x000A7A10 File Offset: 0x000A5C10
	public static void UnSuspendDialogue(GameObject obj)
	{
		if (Dialogue._activeDialogue == null)
		{
			return;
		}
		Dialogue.Interact.UnSuspendDialogue(obj);
	}

	// Token: 0x060017FF RID: 6143 RVA: 0x000A7A28 File Offset: 0x000A5C28
	private static void Play(Dialogue.DialogueData data, ConversationModel conversation)
	{
		if (data == null)
		{
			return;
		}
		Dialogue.CreateSingleton();
		if (Dialogue._activeDialogue != null)
		{
			Dialogue.Stop(true);
		}
		Dialogue._mostRecentOrActiveConversation = conversation;
		Dialogue._activeDialogue = data;
		Dialogue._conversationAnimators = Dialogue.CacheDialogAnimators(Dialogue.GetCharacterHashSet(data));
		if (Dialogue._conversationAnimators != null)
		{
			Dialogue._animatorsCullingMode = new AnimatorCullingMode[Dialogue._conversationAnimators.Length];
			for (int i = 0; i < Dialogue._conversationAnimators.Length; i++)
			{
				if (Dialogue._conversationAnimators[i] != null)
				{
					Dialogue._animatorsCullingMode[i] = Dialogue._conversationAnimators[i].cullingMode;
					Dialogue._conversationAnimators[i].cullingMode = AnimatorCullingMode.AlwaysAnimate;
				}
			}
		}
		if (conversation.ContainsNonBlankAudio())
		{
			if (SystemInfo.systemMemorySize > 750)
			{
				string audioPrefabAssetPath = conversation.GetAudioPrefabAssetPath();
				UnityEngine.Object @object = FusionLoader.Load(audioPrefabAssetPath, eFileExtension.PREFAB);
				if (@object != null)
				{
					Dialogue._conversationAudioPrefabInstance = (UnityEngine.Object.Instantiate(@object) as GameObject);
					FabricManager.Instance.LoadAsset(Dialogue._conversationAudioPrefabInstance, ConversationModel.GetAudioScenePos('_'));
					Dialogue._conversationAudioPrefabIsLoaded = true;
				}
				if (Dialogue._conversationAudioPrefabIsLoaded)
				{
					FusionAudio.LogDebugInfo(string.Format("Dialogue: Load conversation audio prefab {0} success", conversation.GetAudioPrefabName()));
				}
				else
				{
					FusionAudio.LogError(string.Format("Dialogue: Error loading conversation audio prefab {0}", conversation.GetAudioPrefabName()));
				}
			}
			else
			{
				DebugSystem.LogWarning("Skipping dialogue audio load to save memory. System memory is " + SystemInfo.systemMemorySize);
			}
		}
		Dialogue.Start(data);
	}

	// Token: 0x06001800 RID: 6144 RVA: 0x000A7B90 File Offset: 0x000A5D90
	private static void Start(Dialogue.DialogueData interactionContainer)
	{
		global::EventManager.instance.Raise(new DialogueEvent(DialogueEvent.EventType.start, Dialogue.MostRecentOrActiveConversation));
		if (!interactionContainer.dontCloseUI)
		{
			UIWindowingSystem.Instance.CloseAllWindows(true);
		}
		Dialogue.Interact.ClearCharacterInfo();
		if (!Dialogue.DoesConversationRequireFullScreenUI(interactionContainer))
		{
			Dialogue.Interact.PreStart(ref interactionContainer);
			if (Dialogue.onInteractionStart != null)
			{
				Dialogue.onInteractionStart(interactionContainer);
			}
			Dialogue.Interact.Start(null);
		}
		else
		{
			DialogueHUDLogic.CreateDialogueHUD();
			DialogueHUDLogic hudLogic = Dialogue.HudLogic;
			if (null == hudLogic)
			{
				return;
			}
			hudLogic.DontHideOtherUI = interactionContainer.dontCloseUI;
			if (null != hudLogic && !hudLogic.IsOnUIStack())
			{
				hudLogic.Window.Open();
			}
			Dialogue.Interact.PreStart(ref interactionContainer);
			Dialogue.Interact.EnterParticipantsToDialogue();
			PlayerController.LocalPlayerDisableNavigation();
			Dialogue.Interact.RenderProxyOverworldPlayers(false);
			if (Dialogue.onInteractionStart != null)
			{
				Dialogue.onInteractionStart(interactionContainer);
			}
		}
	}

	// Token: 0x06001801 RID: 6145 RVA: 0x000A7C90 File Offset: 0x000A5E90
	private static bool DoesConversationRequireFullScreenUI(Dialogue.DialogueData interactionContainer)
	{
		return !interactionContainer.isDuringGameplay && interactionContainer.dialoguePoints.Count > 0;
	}

	// Token: 0x06001802 RID: 6146 RVA: 0x000A7CB0 File Offset: 0x000A5EB0
	private static void CreateSingleton()
	{
		if (null == Dialogue._singletonInstance)
		{
			Dialogue._singletonInstance = new GameObject
			{
				name = "Dialogue"
			}.AddComponent<Dialogue>();
		}
	}

	// Token: 0x06001803 RID: 6147 RVA: 0x000A7CEC File Offset: 0x000A5EEC
	private static bool ContainsScriptableAnimationTracks(DialogueActionContainer container)
	{
		bool doesContainTracks = false;
		container.ForEachScriptableType<DialogueActionAnimation>(delegate(DialogueActionAnimation anim)
		{
			if (anim.animSequence.ContainsTracks())
			{
				doesContainTracks = true;
			}
		});
		return doesContainTracks;
	}

	// Token: 0x06001804 RID: 6148 RVA: 0x000A7D20 File Offset: 0x000A5F20
	private static HashSet<CharacterModel> GetCharacterHashSet(Dialogue.DialogueData data)
	{
		HashSet<CharacterModel> hashSet = new HashSet<CharacterModel>();
		if (data == null)
		{
			return hashSet;
		}
		for (int i = 0; i < data.dialoguePoints.Count; i++)
		{
			data.dialoguePoints[i].actions.CharactersUsed(hashSet);
		}
		return hashSet;
	}

	// Token: 0x06001805 RID: 6149 RVA: 0x000A7D70 File Offset: 0x000A5F70
	private static Animator[] CacheDialogAnimators(HashSet<CharacterModel> characters)
	{
		if (characters == null || characters.Count <= 0)
		{
			return null;
		}
		List<Animator> list = new List<Animator>();
		foreach (CharacterModel characterRequired in characters)
		{
			GameObject gameObject = CharacterComponent.FindCharacter(characterRequired, SpawnerLocationComponent.eConversationTag.None);
			if (null != gameObject)
			{
				Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
				if (componentInChildren != null)
				{
					list.Add(componentInChildren);
				}
			}
		}
		if (list.Count > 0)
		{
			return list.ToArray();
		}
		return null;
	}

	// Token: 0x06001806 RID: 6150 RVA: 0x000A7E2C File Offset: 0x000A602C
	private static void LogPlay(int id)
	{
		CharacterRecord currentCharacterRecord = QuestLog.GetCurrentCharacterRecord();
		if (currentCharacterRecord != null)
		{
			currentCharacterRecord.ConversationsRecord.LogConversationPlay(id);
		}
	}

	// Token: 0x06001807 RID: 6151 RVA: 0x000A7E54 File Offset: 0x000A6054
	private void Update()
	{
		if (this != Dialogue._singletonInstance)
		{
			UnityEngine.Debug.LogError("Dialogue.Update() : There should only be one dialogue singleton component");
		}
		if (Dialogue._activeDialogue != null && Dialogue.Interact.IsDuringGameplay())
		{
			Dialogue.Interact.Update();
			Dialogue.Interact.TryRaiseDialogueEvent();
		}
	}

	// Token: 0x06001808 RID: 6152 RVA: 0x000A7EA8 File Offset: 0x000A60A8
	private void OnAwake()
	{
		if (GameEngine.Instance != null)
		{
			GameEngine instance = GameEngine.Instance;
			instance.OnReturnToLogin = (System.Action)Delegate.Combine(instance.OnReturnToLogin, new System.Action(Dialogue.ClearActiveDialog));
		}
	}

	// Token: 0x06001809 RID: 6153 RVA: 0x000A7EEC File Offset: 0x000A60EC
	private void OnDestroy()
	{
		Dialogue.Stop(false);
		Dialogue._interaction.StopCoroutines();
		Dialogue._interaction = new Interaction();
		DialogueHUDLogic.DestroyDialogueHUD();
		Dialogue._conversationAudioPrefabInstance = null;
		Dialogue._conversationAudioPrefabIsLoaded = false;
		Dialogue._conversationAnimators = null;
		Dialogue._singletonInstance = null;
		if (GameEngine.Instance != null)
		{
			GameEngine instance = GameEngine.Instance;
			instance.OnReturnToLogin = (System.Action)Delegate.Remove(instance.OnReturnToLogin, new System.Action(Dialogue.ClearActiveDialog));
		}
	}

	// Token: 0x0400133D RID: 4925
	private static Dialogue.InteractionStartDelegate onInteractionStart = null;

	// Token: 0x0400133E RID: 4926
	private static Dialogue.InteractionEndDelegate onInteractionEnd = null;

	// Token: 0x0400133F RID: 4927
	private static Dialogue _singletonInstance = null;

	// Token: 0x04001340 RID: 4928
	private static Interaction _interaction = new Interaction();

	// Token: 0x04001341 RID: 4929
	private static ConversationModel _mostRecentOrActiveConversation = null;

	// Token: 0x04001342 RID: 4930
	private static Dialogue.DialogueData _activeDialogue;

	// Token: 0x04001343 RID: 4931
	private static bool _conversationAudioPrefabIsLoaded = false;

	// Token: 0x04001344 RID: 4932
	private static GameObject _conversationAudioPrefabInstance = null;

	// Token: 0x04001345 RID: 4933
	private static Animator[] _conversationAnimators;

	// Token: 0x04001346 RID: 4934
	private static AnimatorCullingMode[] _animatorsCullingMode;

	// Token: 0x020002CA RID: 714
	[System.Serializable]
	public class DialogueData
	{
		// Token: 0x0600180B RID: 6155 RVA: 0x000A7FBC File Offset: 0x000A61BC
		public void AddDefaultDuckingSettings()
		{
			bool flag = true;
			bool flag2 = true;
			this.duckAudio = true;
			if (this.duckingSettings == null)
			{
				this.duckingSettings = new List<AudioManager.DuckingSetting>();
			}
			else
			{
				for (int i = 0; i < this.duckingSettings.Count; i++)
				{
					AudioManager.DuckingSetting duckingSetting = this.duckingSettings[i];
					if (flag)
					{
						flag = !Flag.IsSet<AudioManager.eSoundFolders>(AudioManager.eSoundFolders.Music, duckingSetting.folders);
					}
					if (flag2)
					{
						flag2 = !Flag.IsSet<AudioManager.eSoundFolders>(AudioManager.eSoundFolders.Ambience, duckingSetting.folders);
					}
				}
			}
			if (flag)
			{
				AudioManager.DuckingSetting duckingSetting2 = new AudioManager.DuckingSetting();
				duckingSetting2.duckingAmount = 0.5f;
				duckingSetting2.folders = AudioManager.eSoundFolders.Music;
				this.duckingSettings.Add(duckingSetting2);
			}
			if (flag2)
			{
				AudioManager.DuckingSetting duckingSetting3 = new AudioManager.DuckingSetting();
				duckingSetting3.duckingAmount = 0.5f;
				duckingSetting3.folders = AudioManager.eSoundFolders.Ambience;
				this.duckingSettings.Add(duckingSetting3);
			}
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x000A80A0 File Offset: 0x000A62A0
		public Dialogue.DialogueData.DialoguePointCamera GetExitCamera()
		{
			return (this.exitCamera == null || !this.exitCameraShouldBeUsed) ? null : this.exitCamera;
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x000A80D0 File Offset: 0x000A62D0
		public void Preload()
		{
			if (this.dialoguePoints.Count > 0)
			{
				DialogueParticipantEquipment.Preload();
				Assets.Load("UIPrefabs/General/UI_DialogueBubble_Container");
			}
			for (int i = 0; i < this.dialoguePoints.Count; i++)
			{
				this.dialoguePoints[i].Preload();
			}
		}

		// Token: 0x04001347 RID: 4935
		public bool isExpanded;

		// Token: 0x04001348 RID: 4936
		public bool isDuringGameplay;

		// Token: 0x04001349 RID: 4937
		public CharacterModel trigger;

		// Token: 0x0400134A RID: 4938
		public bool dontCloseUI;

		// Token: 0x0400134B RID: 4939
		public Dialogue.DialogueData.Progression progressionMethod;

		// Token: 0x0400134C RID: 4940
		public float progressionTime = -1f;

		// Token: 0x0400134D RID: 4941
		public bool duckAudio = true;

		// Token: 0x0400134E RID: 4942
		public List<AudioManager.DuckingSetting> duckingSettings;

		// Token: 0x0400134F RID: 4943
		public Dialogue.DialogueData.DialoguePointCamera exitCamera;

		// Token: 0x04001350 RID: 4944
		public bool exitCameraShouldBeUsed = true;

		// Token: 0x04001351 RID: 4945
		public bool removeDialogueHUDOnExit = true;

		// Token: 0x04001352 RID: 4946
		public AnimationSequence exitAnimationSequence = new AnimationSequence();

		// Token: 0x04001353 RID: 4947
		public DialogueActionContainer exitActions = new DialogueActionContainer();

		// Token: 0x04001354 RID: 4948
		public List<Dialogue.DialogueData.DialoguePoint> dialoguePoints = new List<Dialogue.DialogueData.DialoguePoint>();

		// Token: 0x020002CB RID: 715
		public enum Progression
		{
			// Token: 0x04001356 RID: 4950
			tap,
			// Token: 0x04001357 RID: 4951
			time
		}

		// Token: 0x020002CC RID: 716
		[System.Serializable]
		public class DialoguePointCamera
		{
			// Token: 0x0600180F RID: 6159 RVA: 0x000A813C File Offset: 0x000A633C
			public void Execute()
			{
				Interaction activeInteraction = Dialogue.GetActiveInteraction();
				if (activeInteraction != null)
				{
					this.Execute(activeInteraction.GetCurrentDialoguePoint(), activeInteraction.GetAllDialoguePoints());
				}
			}

			// Token: 0x06001810 RID: 6160 RVA: 0x000A8168 File Offset: 0x000A6368
			public void Execute(Dialogue.DialogueData.DialoguePoint dialoguePointAttachedTo, List<Dialogue.DialogueData.DialoguePoint> allDialoguePointsInConversation)
			{
				Interaction.SetUpNewCamera(this, (dialoguePointAttachedTo == null) ? null : dialoguePointAttachedTo.caller, allDialoguePointsInConversation, PlayerCameraComponent.Instance);
			}

			// Token: 0x06001811 RID: 6161 RVA: 0x000A8188 File Offset: 0x000A6388
			public bool IsCinematicAPrefabRequiringInstantiation()
			{
				return !(null == this.cinematic) && !this.cinematic.activeInHierarchy;
			}

			// Token: 0x06001812 RID: 6162 RVA: 0x000A81AC File Offset: 0x000A63AC
			public CameraLerp GetCameraLerp()
			{
				return (!(null != this.cameraLerpOverride)) ? GlobalDialogueData.Instance.defaultDialogueLerp : this.cameraLerpOverride;
			}

			// Token: 0x04001358 RID: 4952
			public CameraLerp cameraLerpOverride;

			// Token: 0x04001359 RID: 4953
			public CameraParams camera;

			// Token: 0x0400135A RID: 4954
			public Dialogue.DialogueData.DialoguePointCamera.CameraTargets targets = Dialogue.DialogueData.DialoguePointCamera.CameraTargets.caller;

			// Token: 0x0400135B RID: 4955
			public GameObject cinematic;

			// Token: 0x020002CD RID: 717
			public enum CameraTargets
			{
				// Token: 0x0400135D RID: 4957
				localPlayer,
				// Token: 0x0400135E RID: 4958
				caller,
				// Token: 0x0400135F RID: 4959
				all
			}
		}

		// Token: 0x020002CE RID: 718
		[System.Serializable]
		public class DialoguePoint
		{
			// Token: 0x06001814 RID: 6164 RVA: 0x000A8238 File Offset: 0x000A6438
			public bool IsPIPScreenRequired()
			{
				return this.bubbleType == Dialogue.DialogueData.DialoguePoint.ConversationBubble.PIP || Dialogue.DialogueData.DialoguePoint.ConversationBubble.PIPAnonymous == this.bubbleType;
			}

			// Token: 0x06001815 RID: 6165 RVA: 0x000A8254 File Offset: 0x000A6454
			public bool IsVoiceAnonymousScreenRequired()
			{
				return Dialogue.DialogueData.DialoguePoint.ConversationBubble.voiceAnonymous == this.bubbleType;
			}

			// Token: 0x06001816 RID: 6166 RVA: 0x000A8260 File Offset: 0x000A6460
			public bool IsDefaultScreenRequired()
			{
				return !this.IsPIPScreenRequired() && !this.IsVoiceAnonymousScreenRequired();
			}

			// Token: 0x06001817 RID: 6167 RVA: 0x000A827C File Offset: 0x000A647C
			public bool HasActionType(Type t)
			{
				return this.actions.HasActionType(t);
			}

			// Token: 0x06001818 RID: 6168 RVA: 0x000A828C File Offset: 0x000A648C
			public void Preload()
			{
				if (null != this.caller)
				{
					if (this.bubbleType == Dialogue.DialogueData.DialoguePoint.ConversationBubble.PIP)
					{
						if (!string.IsNullOrEmpty(this.caller.pipPortraitName) || !string.IsNullOrEmpty(this.caller.portraitName))
						{
							UITextureAsync.PreloadTexture(this.caller.ResourcePIPPortraitPath);
						}
					}
					else if (!string.IsNullOrEmpty(this.caller.dreamPortraitName))
					{
						UITextureAsync.PreloadTexture(this.caller.ResourceDreamPortraitPath);
					}
					else if (!string.IsNullOrEmpty(this.caller.pipPortraitName) || !string.IsNullOrEmpty(this.caller.portraitName))
					{
						UITextureAsync.PreloadTexture(this.caller.ResourcePIPPortraitPath);
					}
				}
			}

			// Token: 0x04001360 RID: 4960
			public bool isExpanded;

			// Token: 0x04001361 RID: 4961
			[Localized(false)]
			public string callForMalePlayerCharacter = "What is your call out for male player character?";

			// Token: 0x04001362 RID: 4962
			[Localized(false)]
			public string callForFemalePlayerCharacter = "What is your call out for female player character?";

			// Token: 0x04001363 RID: 4963
			public string callForMalePlayerCharacterWork = string.Empty;

			// Token: 0x04001364 RID: 4964
			public string callForFemalePlayerCharacterWork = string.Empty;

			// Token: 0x04001365 RID: 4965
			public CharacterModel caller;

			// Token: 0x04001366 RID: 4966
			public CharacterModel recipient;

			// Token: 0x04001367 RID: 4967
			public Dialogue.DialogueData.DialoguePoint.ConversationBubble bubbleType;

			// Token: 0x04001368 RID: 4968
			public AnimationSequence animationSequence = new AnimationSequence();

			// Token: 0x04001369 RID: 4969
			public DialogueActionContainer actions = new DialogueActionContainer();

			// Token: 0x0400136A RID: 4970
			public int num;

			// Token: 0x0400136B RID: 4971
			public bool actionsOnly;

			// Token: 0x020002CF RID: 719
			public enum ConversationBubble
			{
				// Token: 0x0400136D RID: 4973
				speech,
				// Token: 0x0400136E RID: 4974
				thought,
				// Token: 0x0400136F RID: 4975
				PIP,
				// Token: 0x04001370 RID: 4976
				PIPAnonymous,
				// Token: 0x04001371 RID: 4977
				voiceAnonymous
			}
		}
	}

	// Token: 0x02000B65 RID: 2917
	// (Invoke) Token: 0x060058D0 RID: 22736
	public delegate void InteractionStartDelegate(Dialogue.DialogueData interactionContainer);

	// Token: 0x02000B66 RID: 2918
	// (Invoke) Token: 0x060058D4 RID: 22740
	public delegate void InteractionEndDelegate();
}
