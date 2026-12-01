using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002F4 RID: 756
public class ExitStone : MonoBehaviour
{
	// Token: 0x1700036C RID: 876
	// (get) Token: 0x0600192F RID: 6447 RVA: 0x000AE108 File Offset: 0x000AC308
	private ExitStone.ExitStageData ExitData
	{
		get
		{
			return this._stageData[1];
		}
	}

	// Token: 0x1700036D RID: 877
	// (get) Token: 0x06001930 RID: 6448 RVA: 0x000AE114 File Offset: 0x000AC314
	private ExitStone.ExitStageData PreBossFightData
	{
		get
		{
			return this._stageData[0];
		}
	}

	// Token: 0x06001931 RID: 6449 RVA: 0x000AE120 File Offset: 0x000AC320
	public static bool IsExitStone(GameObject obj)
	{
		return obj.CompareTag("ExitStone");
	}

	// Token: 0x06001932 RID: 6450 RVA: 0x000AE130 File Offset: 0x000AC330
	public static GameObject FindExitStone()
	{
		return GameObject.FindGameObjectWithTag("ExitStone");
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x000AE13C File Offset: 0x000AC33C
	private IEnumerator Start()
	{
		this._stageData[0] = new ExitStone.ExitStageData();
		this._stageData[1] = new ExitStone.ExitStageData();
		EIOHelper.DisableAllEIOs();
		EventManager.instance.AddListener<AllSpawnerEnemiesKilledEvent>(new EventManager.EventDelegate<AllSpawnerEnemiesKilledEvent>(this.OnSpawnerCleared), 0);
		yield return base.StartCoroutine(StoryTaskMonitor.Instance.WaitForTaskMonitor());
		Game currentSparxGame = Hub.Instance.GameManager.Game;
		if (currentSparxGame == null || currentSparxGame.Players.Count <= 1)
		{
			GameStateDungeon dungeonState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
			if (dungeonState != null)
			{
				this._currentTask = dungeonState.GetCurrentTask();
			}
		}
		if (this._currentTask == null)
		{
			this.SetupDefaults();
		}
		else
		{
			this.ExitData.exitObjectType = this._currentTask.ExitObjectType;
			this._exitObjectPrefab = this._currentTask.ExitObjectPrefab;
			this.ExitData.NPCModel = (string.IsNullOrEmpty(this._currentTask.ExitObjectCharacterName) ? null : CharacterCatalog.Instance.GetModel(this._currentTask.ExitObjectCharacterName));
			this.ExitData.conversation = StoryManager.GetDialogue(this._currentTask.ExitDialogueInteract);
			ExitStone.CacheAdditionalNPCs(this.ExitData.additionalNPCModels, this._currentTask.ExitAdditionalNPCs);
			this.PreBossFightData.exitObjectType = ((this._currentTask.PreBossFightObjectType == eExitObjectType.NPC) ? this._currentTask.PreBossFightObjectType : eExitObjectType.None);
			this.PreBossFightData.NPCModel = (string.IsNullOrEmpty(this._currentTask.PreBossFightObjectCharacterName) ? null : CharacterCatalog.Instance.GetModel(this._currentTask.PreBossFightObjectCharacterName));
			this.PreBossFightData.conversation = StoryManager.GetDialogue(this._currentTask.PreBossFightDialogueInteract);
			ExitStone.CacheAdditionalNPCs(this.PreBossFightData.additionalNPCModels, this._currentTask.PreBossFightAdditionalNPCs);
		}
		this.CreateInteractionObject();
		this.CreateVFX();
		EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDialogueEvent), 0);
		if (this.IsUsingPreBossFightConversationNPC())
		{
			EventManager.instance.AddListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent), 0);
		}
		else
		{
			this._exitStage = ExitStone.eExitStage.eExit;
		}
		yield break;
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x000AE158 File Offset: 0x000AC358
	private static void CacheAdditionalNPCs(List<CharacterModel> cached, List<string> inputCharacterNames)
	{
		if (inputCharacterNames != null)
		{
			for (int i = 0; i < inputCharacterNames.Count; i++)
			{
				string text = inputCharacterNames[i];
				cached.Add(string.IsNullOrEmpty(text) ? null : CharacterCatalog.Instance.GetModel(text));
			}
		}
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x000AE1AC File Offset: 0x000AC3AC
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<AllSpawnerEnemiesKilledEvent>(new EventManager.EventDelegate<AllSpawnerEnemiesKilledEvent>(this.OnSpawnerCleared));
		EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDialogueEvent));
		EventManager.instance.RemoveListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent));
		GameUtils.AssignPlayMakerGlobal(null, this.GetExitNPCPlayMakerVariableName());
		GameUtils.AssignPlayMakerGlobal(null, this.GetPreBossFightNPCPlayMakerVariableName());
		ExitStone.DestroyVFXAndRemoveIndicators(this.PreBossFightData);
		ExitStone.DestroyVFXAndRemoveIndicators(this.ExitData);
		base.StopAllCoroutines();
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x000AE230 File Offset: 0x000AC430
	private void SetupDefaults()
	{
		this._exitObjectPrefab = string.Empty;
		this.PreBossFightData.SetDefault();
		this.PreBossFightData.exitObjectType = eExitObjectType.NPC;
		this.ExitData.SetDefault();
		this.ExitData.exitObjectType = eExitObjectType.Location;
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x000AE278 File Offset: 0x000AC478
	public void OnSpawnerCleared(AllSpawnerEnemiesKilledEvent evt)
	{
		base.StartCoroutine(this.ActivateExit(evt));
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x000AE288 File Offset: 0x000AC488
	private void PreloadExitStone()
	{
		Game game = Hub.Instance.GameManager.Game;
		if (game == null || game.Players.Count <= 1)
		{
			GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
			if (gameState != null)
			{
				this._currentTask = gameState.GetCurrentTask();
			}
		}
		if (this._currentTask != null)
		{
			if (!string.IsNullOrEmpty(this._currentTask.ExitObjectCharacterName))
			{
				CharacterCatalog.Instance.GetModel(this._currentTask.ExitObjectCharacterName);
			}
			StoryManager.GetDialogue(this._currentTask.ExitDialogueInteract);
			ExitStone.CacheAdditionalNPCs(this.ExitData.additionalNPCModels, this._currentTask.ExitAdditionalNPCs);
			if (!string.IsNullOrEmpty(this._currentTask.PreBossFightObjectCharacterName))
			{
				CharacterCatalog.Instance.GetModel(this._currentTask.PreBossFightObjectCharacterName);
			}
			StoryManager.GetDialogue(this._currentTask.PreBossFightDialogueInteract);
			ExitStone.CacheAdditionalNPCs(this.PreBossFightData.additionalNPCModels, this._currentTask.PreBossFightAdditionalNPCs);
		}
		eExitObjectType exitObjectType = this.ExitData.exitObjectType;
		if (exitObjectType == eExitObjectType.Location)
		{
			Assets.Load<GameObject>(GlobalPrefabData.Instance.exitLocationVFX.PathWithoutExtension);
		}
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x000AE3C4 File Offset: 0x000AC5C4
	public static void Preload()
	{
		GameObject gameObject = ExitStone.FindExitStone();
		if (null != gameObject)
		{
			ExitStone component = gameObject.GetComponent<ExitStone>();
			if (null != component)
			{
				component.PreloadExitStone();
			}
		}
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x000AE400 File Offset: 0x000AC600
	public IEnumerator ActivateExit(AllSpawnerEnemiesKilledEvent evt)
	{
		SpawnerComponent spawner = evt.GetSpawnerComponent();
		if (spawner == null || spawner.SpawnerType != SpawnerComponent.eSpawnerType.Boss)
		{
			yield break;
		}
		if (this.ExitData.exitObjectType == eExitObjectType.NPC && null == this.ExitData.interactable)
		{
			if (!this.ExitData.haveAttemptedToSpawnNPC)
			{
				base.StartCoroutine(this.SpawnExitNPC());
			}
			while (null == this.ExitData.interactable)
			{
				yield return null;
			}
		}
		if (this.ExitData.exitObjectType != eExitObjectType.None)
		{
			EventManager.instance.Raise(new ExitStoneAppearedEvent(this.ExitData.exitObjectType));
		}
		DungeonStatsCollector.Instance.UpdatePlayerStatuses();
		ExitStone.ActivateVFXAndIndicators(this.ExitData);
		eExitObjectType exitObjectType = this.ExitData.exitObjectType;
		if (exitObjectType != eExitObjectType.Interactable)
		{
			if (exitObjectType == eExitObjectType.Location)
			{
				base.StartCoroutine(this.CheckForPlayerInRadius());
			}
		}
		else if (this.ExitData.interactable != null)
		{
			this.ExitData.interactable.GetComponent<EIOHelper>().EnableFX();
		}
		if (this._currentTask != null)
		{
			ConversationModel conversation = StoryManager.GetDialogue(this._currentTask.ExitDialogueIntro);
			if (null != conversation)
			{
				Dialogue.Play(conversation);
			}
		}
		if (this.ExitData.exitObjectType != eExitObjectType.None)
		{
			EventManager.instance.AddListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent), 0);
		}
		yield break;
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x000AE42C File Offset: 0x000AC62C
	public void CreateInteractionObject()
	{
		if (this.IsUsingPreBossFightConversationNPC() && this.spawnNPCsOnDungeonBegin)
		{
			base.StartCoroutine(this.SpawnPreBossFightNPC());
		}
		switch (this.ExitData.exitObjectType)
		{
		case eExitObjectType.NPC:
			if (this.spawnNPCsOnDungeonBegin)
			{
				base.StartCoroutine(this.SpawnExitNPC());
			}
			break;
		case eExitObjectType.Interactable:
		{
			EIOHelper eiohelper = EIOHelper.FindEIOHelper(base.gameObject, this._exitObjectPrefab);
			if (eiohelper == null)
			{
				DebugSystem.LogError("Unable to find EIO: " + this._exitObjectPrefab + ". Defaulting to location EIO.");
				this.SetupDefaults();
				this.CreateInteractionObject();
			}
			else
			{
				this.ExitData.interactable = eiohelper.gameObject;
				this.ExitData.interactable.transform.position = this.interactableLocator.position;
				this.ExitData.interactable.transform.rotation = this.interactableLocator.rotation;
				this.ExitData.interactable.SetActive(true);
				if (eiohelper.customVFX != null)
				{
					this.ExitData.vfx = eiohelper.customVFX;
				}
				else
				{
					FXPoolable componentInChildren = this.ExitData.interactable.GetComponentInChildren<FXPoolable>();
					if (componentInChildren != null)
					{
						this.ExitData.vfx = componentInChildren.gameObject;
					}
				}
				if (this.ExitData.vfx != null && this.ExitData.vfx.transform.parent != null)
				{
					FXPoolable componentInParent = this.ExitData.vfx.transform.parent.GetComponentInParent<FXPoolable>();
					if (componentInParent != null)
					{
						this.ExitData.vfx = componentInParent.gameObject;
					}
				}
			}
			break;
		}
		}
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x000AE618 File Offset: 0x000AC818
	public void CreateVFX()
	{
		switch (this.ExitData.exitObjectType)
		{
		case eExitObjectType.Location:
			this.ExitData.vfx = GameUtils.LoadInstantiateAddPrefabChild(GlobalPrefabData.Instance.exitLocationVFX.PathWithoutExtension, (!(null != this.locationLocator)) ? base.transform : this.locationLocator);
			break;
		}
		if (this.ExitData.vfx != null)
		{
			this.ExitData.vfx.SetActive(false);
		}
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x000AE6C4 File Offset: 0x000AC8C4
	public void SpawnExitNPCs(bool spawnPreBossfightNPC, bool spawnExitNPC)
	{
		if (spawnPreBossfightNPC && this.IsUsingPreBossFightConversationNPC() && !this.spawnNPCsOnDungeonBegin)
		{
			base.StartCoroutine(this.SpawnPreBossFightNPC());
		}
		eExitObjectType exitObjectType = this.ExitData.exitObjectType;
		if (exitObjectType == eExitObjectType.NPC)
		{
			if (spawnExitNPC && !this.spawnNPCsOnDungeonBegin)
			{
				base.StartCoroutine(this.SpawnExitNPC());
			}
		}
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x000AE738 File Offset: 0x000AC938
	private void OnInteract(GameObject player, GameObject interactedWith)
	{
		if (this._exitStage == ExitStone.eExitStage.ePreBossFight)
		{
			if (this.IsUsingPreBossFightConversationNPC())
			{
				if (this.PreBossFightData.IsInteractObjectOrParent((!(null != interactedWith)) ? null : interactedWith.transform))
				{
					this._exitStage = ExitStone.eExitStage.eExit;
					ExitStone.DestroyVFXAndRemoveIndicators(this.PreBossFightData);
					Dialogue.Play(this.PreBossFightData.conversation);
					EventManager.instance.RemoveListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent));
					return;
				}
			}
			else
			{
				this._exitStage = ExitStone.eExitStage.eExit;
			}
		}
		if (this._exitStage == ExitStone.eExitStage.eExit && player == global::PlayerManager.LocalPlayerGameObject())
		{
			if (this.ExitData.conversation != null)
			{
				Dialogue.Play(this.ExitData.conversation);
				this._finishOnDialogueStop = true;
			}
			else
			{
				this.ShowExitDungeonUI();
			}
			ExitStone.DestroyVFXAndRemoveIndicators(this.ExitData);
			if (this.ExitData.exitObjectType == eExitObjectType.Interactable)
			{
				this.ExitData.interactable.GetComponent<EIOHelper>().DisableFX();
			}
			this._exitStage = ExitStone.eExitStage.eNumStages;
		}
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x000AE854 File Offset: 0x000ACA54
	private void OnInteractEvent(OnInteractEvent evt)
	{
		bool flag = false;
		ExitStone.eExitStage exitStage = this._exitStage;
		if (exitStage != ExitStone.eExitStage.ePreBossFight)
		{
			if (exitStage == ExitStone.eExitStage.eExit)
			{
				flag = this.ExitData.IsInteractObjectOrParent((!(null != evt.interactable)) ? null : evt.interactable.transform);
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			if (this.waitInteractAnimationFinish)
			{
				base.StartCoroutine(this.WaitForInteractFinish(evt.player.GetComponent<AnimationController>(), delegate
				{
					this.OnInteract(evt.player, evt.interactable);
					evt.Use();
				}));
			}
			else
			{
				this.OnInteract(evt.player, evt.interactable);
				evt.Use();
			}
		}
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x000AE93C File Offset: 0x000ACB3C
	private IEnumerator WaitForInteractFinish(AnimationController controller, System.Action callback)
	{
		while (controller.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Interact
		}) && !controller.HasAnimationFinished(0))
		{
			yield return null;
		}
		callback();
		yield break;
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x000AE96C File Offset: 0x000ACB6C
	private void OnDialogueEvent(DialogueEvent evt)
	{
		if (this._finishOnDialogueStop && evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			this._finishOnDialogueStop = false;
			this.ShowExitDungeonUI();
		}
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x000AE9A0 File Offset: 0x000ACBA0
	private IEnumerator CheckForPlayerInRadius()
	{
		if (global::PlayerManager.LocalPlayerGameObject() == null)
		{
			yield break;
		}
		WaitForSeconds wait = new WaitForSeconds(0.33333334f);
		Transform player = global::PlayerManager.LocalPlayerGameObject().transform;
		Vector3 exitPosition = this.locationLocator.position;
		while (!(player != null) || Vector3.SqrMagnitude(exitPosition - player.position) > 9f)
		{
			yield return wait;
		}
		this.OnInteract(player.gameObject, null);
		yield break;
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x000AE9BC File Offset: 0x000ACBBC
	private IEnumerator SpawnExitNPC()
	{
		if (this.ExitData.haveAttemptedToSpawnNPC)
		{
			yield break;
		}
		this.ExitData.haveAttemptedToSpawnNPC = true;
		if (this.IsUsingPreBossFightConversationNPC())
		{
			if (!this.PreBossFightData.haveAttemptedToSpawnNPC)
			{
				base.StartCoroutine(this.SpawnPreBossFightNPC());
			}
			while (null == this.PreBossFightData.interactable)
			{
				yield return null;
			}
		}
		if (this.ExitData.NPCModel == null)
		{
			DebugSystem.LogError("Exit interact object refers to invalid NPC");
			yield break;
		}
		yield return base.StartCoroutine(this.SpawnAdditionalNPCs(this.ExitData, ExitStone.eExitStage.eExit, this.additionalExitNPCs));
		yield return base.StartCoroutine(this.ProcedurallySpawn(this.ExitData.NPCModel, ExitStone.eExitStage.eExit.ToString(), this.npcLocator));
		this.ExitData.interactable = this._allSpawnedCharacters[this.ExitData.NPCModel];
		if (this.ExitData.interactable != null)
		{
			GameUtils.AssignPlayMakerGlobal(this.ExitData.interactable, this.GetExitNPCPlayMakerVariableName());
		}
		yield break;
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x000AE9D8 File Offset: 0x000ACBD8
	private IEnumerator SpawnPreBossFightNPC()
	{
		if (this.PreBossFightData.haveAttemptedToSpawnNPC)
		{
			yield break;
		}
		this.PreBossFightData.haveAttemptedToSpawnNPC = true;
		if (!this.IsUsingPreBossFightConversationNPC())
		{
			yield break;
		}
		yield return base.StartCoroutine(this.SpawnAdditionalNPCs(this.PreBossFightData, ExitStone.eExitStage.ePreBossFight, this.additionalPreBossFightNPCs));
		yield return base.StartCoroutine(this.ProcedurallySpawn(this.PreBossFightData.NPCModel, ExitStone.eExitStage.ePreBossFight.ToString(), this.npcPreBossFightLocator));
		this.PreBossFightData.interactable = this._allSpawnedCharacters[this.PreBossFightData.NPCModel];
		ExitStone.ActivateVFXAndIndicators(this.PreBossFightData);
		GameUtils.AssignPlayMakerGlobal(this.PreBossFightData.interactable, this.GetPreBossFightNPCPlayMakerVariableName());
		yield break;
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x000AE9F4 File Offset: 0x000ACBF4
	private IEnumerator SpawnAdditionalNPCs(ExitStone.ExitStageData data, ExitStone.eExitStage stage, Transform[] spawnPoints)
	{
		if (spawnPoints != null)
		{
			for (int additional = 0; additional < data.additionalNPCModels.Count; additional++)
			{
				if (null != data.additionalNPCModels[additional] && spawnPoints.Length > additional && null != spawnPoints[additional])
				{
					yield return base.StartCoroutine(this.ProcedurallySpawn(data.additionalNPCModels[additional], stage.ToString(), spawnPoints[additional]));
				}
			}
		}
		yield break;
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x000AEA3C File Offset: 0x000ACC3C
	private IEnumerator ProcedurallySpawn(CharacterModel characterModel, string spawnerNamePreFix, Transform spawnerParent)
	{
		if (this._allSpawnedCharacters.ContainsKey(characterModel))
		{
			yield break;
		}
		SpawnerLocationComponent spawnerLocation = SpawnerManager.ProcedurallyCreateSpawnerAndStartSpawn(characterModel, spawnerNamePreFix, spawnerParent, SpawnerComponent.eSpawnTriggerType.Manual);
		while (!spawnerLocation.HasSpawned())
		{
			yield return null;
		}
		EnemyController enemy = null;
		if (spawnerLocation.GetFirstSpawnedEnemy(ref enemy))
		{
			this._allSpawnedCharacters[characterModel] = enemy.gameObject;
		}
		yield break;
	}

	// Token: 0x06001947 RID: 6471 RVA: 0x000AEA84 File Offset: 0x000ACC84
	private static void DestroyVFXAndRemoveIndicators(ExitStone.ExitStageData data)
	{
		if (null != data.vfx)
		{
			UnityEngine.Object.Destroy(data.vfx);
			data.vfx = null;
		}
		if (data.exitObjectType == eExitObjectType.NPC && null != data.interactable)
		{
			StoryQuestGiverManager.Instance.Indicator.RemoveExternal(data.interactable);
		}
	}

	// Token: 0x06001948 RID: 6472 RVA: 0x000AEAE8 File Offset: 0x000ACCE8
	private static void ActivateVFXAndIndicators(ExitStone.ExitStageData data)
	{
		if (data.vfx != null)
		{
			data.vfx.SetActive(true);
			FXPoolable component = data.vfx.GetComponent<FXPoolable>();
			if (component != null)
			{
				component.OnPoolActivate();
			}
		}
		if (data.exitObjectType == eExitObjectType.NPC && null != data.interactable)
		{
			StoryQuestGiverManager.Instance.Indicator.AddExternal(data.interactable);
		}
	}

	// Token: 0x06001949 RID: 6473 RVA: 0x000AEB64 File Offset: 0x000ACD64
	private string GetExitNPCPlayMakerVariableName()
	{
		return "ExitNPC";
	}

	// Token: 0x0600194A RID: 6474 RVA: 0x000AEB78 File Offset: 0x000ACD78
	private string GetPreBossFightNPCPlayMakerVariableName()
	{
		return "PreBossFightNPC";
	}

	// Token: 0x0600194B RID: 6475 RVA: 0x000AEB8C File Offset: 0x000ACD8C
	private bool IsUsingPreBossFightConversationNPC()
	{
		return this.PreBossFightData.exitObjectType == eExitObjectType.NPC && null != this.PreBossFightData.NPCModel && null != this.PreBossFightData.conversation && null != this.npcPreBossFightLocator;
	}

	// Token: 0x0600194C RID: 6476 RVA: 0x000AEBE8 File Offset: 0x000ACDE8
	private void ShowExitDungeonUI()
	{
		GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
		if (gameState != null)
		{
			gameState.ShowExitDungeonUI(null);
		}
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x000AEC10 File Offset: 0x000ACE10
	private static void DrawLineWithArrow(Vector3 pos, Vector3 direction, float arrowHeadLength = 0.5f, float arrowHeadAngle = 20f)
	{
		Gizmos.DrawRay(pos, direction);
		Vector3 a = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f + arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
		Vector3 a2 = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 180f - arrowHeadAngle, 0f) * new Vector3(0f, 0f, 1f);
		Gizmos.DrawRay(pos + direction, a * arrowHeadLength);
		Gizmos.DrawRay(pos + direction, a2 * arrowHeadLength);
	}

	// Token: 0x0600194E RID: 6478 RVA: 0x000AECC0 File Offset: 0x000ACEC0
	private static void DrawShapeAndArrow(Transform tran, Color col, bool drawCube = false, float arrowHeadLength = 0.5f, float arrowHeadAngle = 20f)
	{
		Gizmos.color = col;
		if (drawCube)
		{
			Gizmos.DrawWireCube(tran.position, Vector3.one);
		}
		else
		{
			Gizmos.DrawWireSphere(tran.position, 1f);
		}
		ExitStone.DrawLineWithArrow(tran.position, tran.TransformDirection(Vector3.forward), 0.5f, 20f);
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x000AED20 File Offset: 0x000ACF20
	private void OnDrawGizmos()
	{
		ExitStone.DrawShapeAndArrow(base.transform, Color.yellow, true, 0.5f, 20f);
		ExitStone.DrawShapeAndArrow(this.locationLocator, Color.red, false, 0.5f, 20f);
		ExitStone.DrawShapeAndArrow(this.interactableLocator, Color.green, false, 0.5f, 20f);
		ExitStone.DrawShapeAndArrow(this.npcLocator, Color.blue, false, 0.5f, 20f);
		if (null != this.npcPreBossFightLocator)
		{
			ExitStone.DrawShapeAndArrow(this.npcPreBossFightLocator, Color.white, false, 0.5f, 20f);
		}
		if (this.additionalPreBossFightNPCs != null)
		{
			for (int i = 0; i < this.additionalPreBossFightNPCs.Length; i++)
			{
				ExitStone.DrawShapeAndArrow(this.additionalPreBossFightNPCs[i], Color.blue, true, 0.5f, 20f);
			}
		}
		if (this.additionalExitNPCs != null)
		{
			for (int j = 0; j < this.additionalExitNPCs.Length; j++)
			{
				ExitStone.DrawShapeAndArrow(this.additionalExitNPCs[j], Color.white, true, 0.5f, 20f);
			}
		}
	}

	// Token: 0x04001426 RID: 5158
	public const float kLocationRadius = 3f;

	// Token: 0x04001427 RID: 5159
	private const string ExitStoneTag = "ExitStone";

	// Token: 0x04001428 RID: 5160
	public Transform locationLocator;

	// Token: 0x04001429 RID: 5161
	public Transform npcLocator;

	// Token: 0x0400142A RID: 5162
	public Transform interactableLocator;

	// Token: 0x0400142B RID: 5163
	public Transform npcPreBossFightLocator;

	// Token: 0x0400142C RID: 5164
	public Transform[] additionalPreBossFightNPCs;

	// Token: 0x0400142D RID: 5165
	public Transform[] additionalExitNPCs;

	// Token: 0x0400142E RID: 5166
	public bool spawnNPCsOnDungeonBegin = true;

	// Token: 0x0400142F RID: 5167
	public bool waitInteractAnimationFinish;

	// Token: 0x04001430 RID: 5168
	private TaskBase _currentTask;

	// Token: 0x04001431 RID: 5169
	private string _exitObjectPrefab;

	// Token: 0x04001432 RID: 5170
	private ExitStone.eExitStage _exitStage;

	// Token: 0x04001433 RID: 5171
	private ExitStone.ExitStageData[] _stageData = new ExitStone.ExitStageData[2];

	// Token: 0x04001434 RID: 5172
	private bool _finishOnDialogueStop;

	// Token: 0x04001435 RID: 5173
	private Dictionary<CharacterModel, GameObject> _allSpawnedCharacters = new Dictionary<CharacterModel, GameObject>();

	// Token: 0x020002F5 RID: 757
	private enum eExitStage
	{
		// Token: 0x04001437 RID: 5175
		ePreBossFight,
		// Token: 0x04001438 RID: 5176
		eExit,
		// Token: 0x04001439 RID: 5177
		eNumStages
	}

	// Token: 0x020002F6 RID: 758
	private class ExitStageData
	{
		// Token: 0x06001951 RID: 6481 RVA: 0x000AEE64 File Offset: 0x000AD064
		public void SetDefault()
		{
			this.exitObjectType = eExitObjectType.Location;
			this.NPCModel = null;
			this.conversation = null;
			this.interactable = null;
			this.haveAttemptedToSpawnNPC = false;
			this.vfx = null;
			this.additionalNPCModels.Clear();
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x000AEE9C File Offset: 0x000AD09C
		public bool IsInteractObjectOrParent(Transform obj)
		{
			if (null != this.interactable)
			{
				while (null != obj)
				{
					if (obj == this.interactable.transform)
					{
						return true;
					}
					obj = obj.parent;
				}
			}
			return false;
		}

		// Token: 0x0400143A RID: 5178
		public eExitObjectType exitObjectType = eExitObjectType.Location;

		// Token: 0x0400143B RID: 5179
		public CharacterModel NPCModel;

		// Token: 0x0400143C RID: 5180
		public ConversationModel conversation;

		// Token: 0x0400143D RID: 5181
		public GameObject interactable;

		// Token: 0x0400143E RID: 5182
		public bool haveAttemptedToSpawnNPC;

		// Token: 0x0400143F RID: 5183
		public GameObject vfx;

		// Token: 0x04001440 RID: 5184
		public List<CharacterModel> additionalNPCModels = new List<CharacterModel>();
	}
}
