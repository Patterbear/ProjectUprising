using System;
using System.Collections;
using EB;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200055D RID: 1373
public abstract class GameState
{
	// Token: 0x17000605 RID: 1541
	// (get) Token: 0x06002B92 RID: 11154 RVA: 0x000FEBB0 File Offset: 0x000FCDB0
	public static GameStateManager Mgr
	{
		get
		{
			return GameStateManager.Instance;
		}
	}

	// Token: 0x06002B93 RID: 11155 RVA: 0x000FEBB8 File Offset: 0x000FCDB8
	public virtual IEnumerator Start(eGameState oldStateEnum, System.Action onReady)
	{
		yield break;
	}

	// Token: 0x06002B94 RID: 11156 RVA: 0x000FEBCC File Offset: 0x000FCDCC
	public virtual void Update()
	{
	}

	// Token: 0x06002B95 RID: 11157 RVA: 0x000FEBD0 File Offset: 0x000FCDD0
	public virtual void End(GameState newState, System.Action onComplete)
	{
	}

	// Token: 0x06002B96 RID: 11158 RVA: 0x000FEBD4 File Offset: 0x000FCDD4
	protected virtual Coroutine LoadLevel(string levelName)
	{
		return Assets.LoadLevel(levelName, null);
	}

	// Token: 0x06002B97 RID: 11159 RVA: 0x000FEBE0 File Offset: 0x000FCDE0
	protected virtual Coroutine LoadLevelAdditive(string levelName)
	{
		return Assets.LoadLevelAdditive(levelName, null);
	}

	// Token: 0x06002B98 RID: 11160 RVA: 0x000FEBEC File Offset: 0x000FCDEC
	protected virtual void LoadLevelReplicated(string levelName)
	{
		EB.Replication.Manager.LoadLevel(levelName, false, false);
	}

	// Token: 0x06002B99 RID: 11161 RVA: 0x000FEBF8 File Offset: 0x000FCDF8
	public virtual void ShowLoadingScreen(System.Action onReady)
	{
		UIUtils.ShowLoadingScreen(onReady, null, null);
	}

	// Token: 0x06002B9A RID: 11162 RVA: 0x000FEC04 File Offset: 0x000FCE04
	protected Coroutine BlockForLowDevices()
	{
		return GameEngine.Instance.StartCoroutine(this.LowDeviceWarning());
	}

	// Token: 0x06002B9B RID: 11163 RVA: 0x000FEC18 File Offset: 0x000FCE18
	public static void ShowAndroidQuitDialog(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		GameEngine.Instance.ApplicationQuit();
	}

	// Token: 0x06002B9C RID: 11164 RVA: 0x000FEC2C File Offset: 0x000FCE2C
	private IEnumerator LowDeviceWarning()
	{
		yield return GameEngine.Instance.StartCoroutine(this.ShowLowDeviceDialog());
		yield break;
	}

	// Token: 0x06002B9D RID: 11165 RVA: 0x000FEC48 File Offset: 0x000FCE48
	private IEnumerator ShowLowDeviceDialog()
	{
		bool proceed = false;
		UIModalModel model = new UIModalModel();
		model.visualStyle = eModalVisualStyle.GeneralConfirmation;
		model.textBody = "ID_UI_LOW_DEVICE_BODY";
		model.textTitle = "ID_UI_LOW_DEVICE_TITLE";
		model.ShowOverLoadingScreen();
		model.action = delegate(eModalButtons Button)
		{
			proceed = true;
		};
		GameState.ShowInSceneOrModalModel(model, "UI_GeneralConfirmation");
		while (!proceed)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06002B9E RID: 11166 RVA: 0x000FEC5C File Offset: 0x000FCE5C
	protected void OnOpenedCharacterLoadingScreen()
	{
		global::QuestManager.Instance().OnCharacterOpened();
		DungeonModel dungeonModel = null;
		bool flag = false;
		bool isStoryDungeon = false;
		global::QuestManager.Instance().GetCurrentObjectiveDungeon(ref dungeonModel, ref flag);
		Hashtable hashtable = new Hashtable();
		hashtable["start_event"] = FusionTelemetry.eStartEvent.FirstLoadStarted;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, hashtable, false);
		if (dungeonModel == null)
		{
			QuestLine questLine;
			dungeonModel = StoryLogQuery.GetForcedDungeon(out questLine);
			if (dungeonModel != null)
			{
				flag = true;
				isStoryDungeon = true;
			}
		}
		if (flag && dungeonModel != null)
		{
			LevelManager.SetStartFlow(LevelManager.eLevelStartFlow.MainMenu);
			GameStateManager.ToDungeon(dungeonModel, isStoryDungeon);
		}
		else
		{
			GameStateManager.ToOverworld(true, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
		}
	}

	// Token: 0x06002B9F RID: 11167 RVA: 0x000FED10 File Offset: 0x000FCF10
	protected void OpenCharacterAndStartGame(int characterId, System.Action onCompleted)
	{
		CharacterManager.Instance.OpenCharacter(characterId, false, delegate(eResponseCode response)
		{
			SparxAPI.HideLoadingSpinner();
			if (response.CheckAndShowModal(delegate
			{
				GameStateManager.ToCharacterSelect();
			}))
			{
				this.ShowLoadingScreen(delegate
				{
					onCompleted();
					this.OnOpenedCharacterLoadingScreen();
					this.PostCharacterSelectTelemetryEvent();
				});
			}
		});
	}

	// Token: 0x06002BA0 RID: 11168 RVA: 0x000FED4C File Offset: 0x000FCF4C
	private void PostCharacterSelectTelemetryEvent()
	{
		QuestModel currentQuest = global::QuestManager.Instance().GetCurrentQuest();
		QuestObjectiveModel currentObjective = global::QuestManager.Instance().GetCurrentObjective();
		Hashtable hashtable = new Hashtable();
		if (currentQuest != null && currentObjective != null)
		{
			hashtable["quest_id"] = currentQuest.questGuid;
			hashtable["quest_index"] = currentQuest.QuestIndex;
			hashtable["quest_name"] = currentQuest.questName;
			hashtable["objective_name"] = currentObjective.objectiveName;
			hashtable["objective_index"] = currentQuest.GetQuestObjectiveIndex(currentObjective);
		}
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null)
		{
			hashtable["class"] = currentCharacter.GeneralRecord.CharacterRace;
			hashtable["gender"] = currentCharacter.GeneralRecord.gender;
			hashtable["level"] = currentCharacter.GeneralRecord.level;
			hashtable["created"] = currentCharacter.SparxCharacterData.CreatedOn;
			hashtable["last_dungeon_completed"] = currentCharacter.SparxCharacterData.LastDungeonCompleted;
			DungeonModel model = DungeonCatalog.Instance.GetModel(currentCharacter.SparxCharacterData.LastDungeonCompleted);
			if (model != null)
			{
				hashtable["last_dungeon_completed_name"] = model.biNickname;
			}
		}
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.CHARACTER_SELECT, 1, hashtable, false);
	}

	// Token: 0x06002BA1 RID: 11169 RVA: 0x000FEEC8 File Offset: 0x000FD0C8
	protected void StartCoroutine(IEnumerator coroutine)
	{
		GameStateManager.Instance.StartCoroutine(coroutine);
	}

	// Token: 0x06002BA2 RID: 11170 RVA: 0x000FEED8 File Offset: 0x000FD0D8
	protected IEnumerator WaitForCharacterToInitialize(GameObject characterContainer)
	{
		PlayerController playerController = characterContainer.GetComponent<PlayerController>();
		if (playerController != null)
		{
			AnimationSwapSystem swapSystem = null;
			while (swapSystem == null)
			{
				if (playerController.SkinnedRigPrefab != null)
				{
					swapSystem = playerController.SkinnedRigPrefab.GetComponent<AnimationSwapSystem>();
					if (swapSystem != null)
					{
						while (!swapSystem.Initialized)
						{
							yield return 0;
						}
					}
				}
			}
		}
		yield break;
	}

	// Token: 0x06002BA3 RID: 11171 RVA: 0x000FEEFC File Offset: 0x000FD0FC
	protected static GameObject SetInSceneDialog(string buttonText, string title, string body, UIModalModel.OnButtonClick action, bool cancelButtonEnabled = false, bool acceptButtonEnabled = true, bool showCancelButton = true)
	{
		GameObject gameObject = GameObject.Find("UI_GeneralConfirmation");
		if (gameObject != null)
		{
			UIModalWindow window = gameObject.GetComponent<UIModalWindow>();
			UILabel component = GameObject.Find("Label_OK").GetComponent<UILabel>();
			component.text = buttonText;
			UIModalModel uimodalModel = new UIModalModel();
			uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
			uimodalModel.textTitle = title;
			uimodalModel.PreLocalizedTextBody = body;
			uimodalModel.action = delegate(eModalButtons button)
			{
				window.Reset();
				action(button);
			};
			window.SetModel(uimodalModel);
			window.SetButtonsEnabled(eModalButtons.Accept, acceptButtonEnabled);
			window.SetButtonsEnabled(eModalButtons.Cancel, cancelButtonEnabled);
			window.SetCancelButtonEnabled(showCancelButton);
		}
		return gameObject;
	}

	// Token: 0x06002BA4 RID: 11172 RVA: 0x000FEFC8 File Offset: 0x000FD1C8
	protected static UIModalWindow ShowInSceneOrModalModel(UIModalModel model, string inSceneGOName)
	{
		UIModalWindow window = null;
		GameObject gameObject = GameObject.Find(inSceneGOName);
		if (gameObject != null)
		{
			UIModalModel.OnButtonClick modelAction = model.action;
			UIPanel panel = null;
			model.action = delegate(eModalButtons result)
			{
				if (window != null)
				{
					window.Reset();
				}
				GameState.HideDialog(panel);
				modelAction(result);
			};
			window = gameObject.GetComponent<UIModalWindow>();
			window.SetModel(model);
			panel = GameState.ShowDialog(gameObject);
		}
		else
		{
			window = model.CreateAndShow();
			if (window == null)
			{
				UnityEngine.Debug.LogError(inSceneGOName + " not found");
			}
		}
		return window;
	}

	// Token: 0x06002BA5 RID: 11173 RVA: 0x000FF084 File Offset: 0x000FD284
	protected static UIPanel ShowDialog(GameObject dialog)
	{
		UIPanel uipanel = null;
		if (dialog != null)
		{
			uipanel = dialog.GetComponent<UIPanel>();
		}
		if (uipanel != null)
		{
			uipanel.alpha = 1f;
		}
		return uipanel;
	}

	// Token: 0x06002BA6 RID: 11174 RVA: 0x000FF0C0 File Offset: 0x000FD2C0
	protected static void HideDialog(UIPanel uiPanel)
	{
		if (uiPanel != null)
		{
			uiPanel.alpha = 0f;
		}
	}
}
