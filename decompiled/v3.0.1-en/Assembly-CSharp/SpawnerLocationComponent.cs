using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200035A RID: 858
public class SpawnerLocationComponent : BaseComponent
{
	// Token: 0x14000045 RID: 69
	// (add) Token: 0x06001D71 RID: 7537 RVA: 0x000C3CE4 File Offset: 0x000C1EE4
	// (remove) Token: 0x06001D72 RID: 7538 RVA: 0x000C3D00 File Offset: 0x000C1F00
	public event SpawnerLocationComponent.OnSpawned onSpawned;

	// Token: 0x14000046 RID: 70
	// (add) Token: 0x06001D73 RID: 7539 RVA: 0x000C3D1C File Offset: 0x000C1F1C
	// (remove) Token: 0x06001D74 RID: 7540 RVA: 0x000C3D38 File Offset: 0x000C1F38
	public event SpawnerLocationComponent.OnAIsStarted onAIsStarted;

	// Token: 0x17000401 RID: 1025
	// (get) Token: 0x06001D75 RID: 7541 RVA: 0x000C3D54 File Offset: 0x000C1F54
	public SpawnerComponent Spawner
	{
		get
		{
			return this._spawner;
		}
	}

	// Token: 0x17000402 RID: 1026
	// (get) Token: 0x06001D76 RID: 7542 RVA: 0x000C3D5C File Offset: 0x000C1F5C
	public bool HasValidWaypoint
	{
		get
		{
			return this._hasValidWaypoint;
		}
	}

	// Token: 0x17000403 RID: 1027
	// (get) Token: 0x06001D77 RID: 7543 RVA: 0x000C3D64 File Offset: 0x000C1F64
	public List<GameObject> SpawnerLocationWaypoints
	{
		get
		{
			if (this.newSpawnerLocationWaypoints.Count == 0)
			{
				this.newSpawnerLocationWaypoints.Add(this.spawnerLocationWaypoint);
			}
			return this.newSpawnerLocationWaypoints;
		}
	}

	// Token: 0x06001D78 RID: 7544 RVA: 0x000C3D90 File Offset: 0x000C1F90
	public GameObject SetIndexToNextWaypoint()
	{
		if (this.patrolType == SpawnerLocationComponent.ePatrolType.ONCE)
		{
			if (this._waypointIndex == this.SpawnerLocationWaypoints.Count - 1)
			{
				this._hasValidWaypoint = false;
				return null;
			}
		}
		else if (this.patrolType == SpawnerLocationComponent.ePatrolType.PING_PONG)
		{
			if (this._waypointIndex == this.SpawnerLocationWaypoints.Count - 1)
			{
				this._pingpongReverse = true;
			}
			else if (this._waypointIndex == 0 && this._pingpongReverse)
			{
				this._pingpongReverse = false;
			}
		}
		this._waypointIndex += ((this.patrolType != SpawnerLocationComponent.ePatrolType.PING_PONG || !this._pingpongReverse) ? 1 : -1);
		this._waypointIndex = (this._waypointIndex + this.SpawnerLocationWaypoints.Count) % this.SpawnerLocationWaypoints.Count;
		return this.SpawnerLocationWaypoints[this._waypointIndex];
	}

	// Token: 0x06001D79 RID: 7545 RVA: 0x000C3E7C File Offset: 0x000C207C
	public void Initialize()
	{
		if (this._viewRPC != null)
		{
			UnityEngine.Object.Destroy(this._viewRPC);
		}
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			this._viewRPC = base.gameObject.AddComponent<ReplicationView>();
			this._viewRPC.observed = this;
		}
	}

	// Token: 0x06001D7A RID: 7546 RVA: 0x000C3ED4 File Offset: 0x000C20D4
	public bool HasSpawned()
	{
		return this._spawnedCharacters != null && this._spawnedCharacters.Count > 0;
	}

	// Token: 0x06001D7B RID: 7547 RVA: 0x000C3EF4 File Offset: 0x000C20F4
	public bool GetFirstSpawnedEnemy(ref EnemyController enemyController)
	{
		if (this._spawnedCharacters != null)
		{
			for (int i = 0; i < this._spawnedCharacters.Count; i++)
			{
				if (null != this._spawnedCharacters[i].enemyController)
				{
					enemyController = this._spawnedCharacters[i].enemyController;
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001D7C RID: 7548 RVA: 0x000C3F60 File Offset: 0x000C2160
	private void Awake()
	{
		this._fullEnemyPrefab = (FusionLoader.Load("EnemyCharacter", eFileExtension.PREFAB) as GameObject);
		this._simpleEnemyPrefab = (FusionLoader.Load("EnemyCharacterSimple", eFileExtension.PREFAB) as GameObject);
		this._spawner = base.transform.parent.GetComponent<SpawnerComponent>();
		if (this._spawner == null)
		{
			SpawnerContainer component = base.transform.parent.GetComponent<SpawnerContainer>();
			if (component == null)
			{
				UnityEngine.Debug.Log("Ack -- not in a container");
			}
			this._spawner = component.spawnerComponent.GetComponent<SpawnerComponent>();
		}
		this._viewRPC = base.GetComponent<ReplicationView>();
		this._spawnedCharacters = new List<SpawnerLocationComponent.SpawnedCharacter>();
	}

	// Token: 0x06001D7D RID: 7549 RVA: 0x000C4010 File Offset: 0x000C2210
	private void Start()
	{
		if (Application.isPlaying && base.GetComponent<Renderer>())
		{
			base.GetComponent<Renderer>().enabled = false;
		}
		ObjectManager.instance.Preload(this._fullEnemyPrefab);
		ObjectManager.instance.Preload(this._simpleEnemyPrefab);
	}

	// Token: 0x06001D7E RID: 7550 RVA: 0x000C4068 File Offset: 0x000C2268
	private void OnDestroy()
	{
		base.StopAllCoroutines();
		Assets.Unload(this._fullEnemyPrefab);
		Assets.Unload(this._simpleEnemyPrefab);
	}

	// Token: 0x06001D7F RID: 7551 RVA: 0x000C4088 File Offset: 0x000C2288
	public GameObject Spawn(CharacterModel charModel, eSpawnAnimation spawnAnimation, bool playEffect, SocketData.CharacterData characterData, CharacterTuningData tuningData, bool autoAggro = false)
	{
		if (this == null)
		{
			return null;
		}
		this._waypointIndex = -1;
		this._hasValidWaypoint = true;
		if (!EB.Replication.Manager.IsHost || charModel == null)
		{
			return null;
		}
		if (charModel == null)
		{
			if (this._lastCharModelSpawned == null)
			{
				return null;
			}
			charModel = this._lastCharModelSpawned;
		}
		else
		{
			this._lastCharModelSpawned = charModel;
		}
		GameObject gameObject = this.InstantiateCharacterPrefab(base.transform.position + new Vector3(0f, 0.5f, 0f), base.transform.rotation, charModel, charModel.name);
		ReplicationView replicationView = base.FindReplicationViewForComponent<NPCStatsComponent>(gameObject);
		if (this._viewRPC != null && replicationView != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			this._viewRPC.RPC("OnSpawnRPC", RPCMode.Others, new object[]
			{
				replicationView.viewId,
				charModel.GetId(),
				(int)spawnAnimation,
				playEffect,
				characterData,
				tuningData,
				autoAggro
			});
		}
		this.OnSpawn(gameObject, charModel.GetId(), (int)spawnAnimation, playEffect, characterData, tuningData, false, autoAggro);
		return gameObject;
	}

	// Token: 0x06001D80 RID: 7552 RVA: 0x000C41E0 File Offset: 0x000C23E0
	public void Transform(GameObject sourceEnemy, int transformAnimationIndex, List<TransformData> transformData)
	{
		if (this == null)
		{
			return;
		}
		RewardsComponent component = sourceEnemy.GetComponent<RewardsComponent>();
		List<SocketData.CharacterData> newCharacterDatas = null;
		if (component.PredeterminedCharacterData != null)
		{
			newCharacterDatas = component.PredeterminedCharacterData.SplitNWays(transformData.Count);
		}
		component.PredeterminedXP = 0;
		component.PredeterminedDrops = null;
		base.StartCoroutine(this.InternalSubSpawn(sourceEnemy, transformAnimationIndex, transformData, true, newCharacterDatas));
	}

	// Token: 0x06001D81 RID: 7553 RVA: 0x000C4240 File Offset: 0x000C2440
	public void SubSpawn(GameObject sourceEnemy, int transformAnimationIndex, List<TransformData> transformData)
	{
		if (this == null)
		{
			return;
		}
		base.StartCoroutine(this.InternalSubSpawn(sourceEnemy, transformAnimationIndex, transformData, true, null));
	}

	// Token: 0x06001D82 RID: 7554 RVA: 0x000C426C File Offset: 0x000C246C
	public void ForEachSpawnedCharacter(Func<GameObject, bool> func)
	{
		if (this._spawnedCharacters != null)
		{
			for (int i = 0; i < this._spawnedCharacters.Count; i++)
			{
				if (!func(this._spawnedCharacters[i].gameObject))
				{
					break;
				}
			}
		}
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x000C42C4 File Offset: 0x000C24C4
	public void ForEachSpawnedEnemyController(Func<EnemyController, bool> func)
	{
		if (this._spawnedCharacters != null)
		{
			for (int i = 0; i < this._spawnedCharacters.Count; i++)
			{
				if (null != this._spawnedCharacters[i].enemyController && !func(this._spawnedCharacters[i].enemyController))
				{
					break;
				}
			}
		}
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x000C433C File Offset: 0x000C253C
	[FusionRPC]
	private void OnSpawnRPC(ViewId viewID, int charModelId, int spawnAnimationIndex, bool playEffect, SocketData.CharacterData characterData, CharacterTuningData tuningData, bool autoAggro)
	{
		if (this == null)
		{
			return;
		}
		GameObject objectFromViewId = EB.Replication.Manager.GetObjectFromViewId(viewID);
		this.OnSpawn(objectFromViewId, charModelId, spawnAnimationIndex, playEffect, characterData, tuningData, false, autoAggro);
	}

	// Token: 0x06001D85 RID: 7557 RVA: 0x000C4370 File Offset: 0x000C2570
	private GameObject InstantiateCharacterPrefab(Vector3 position, Quaternion rotation, CharacterModel charMod, string name)
	{
		GameObject prefab;
		if (null == charMod || charMod.fillerType == SocialSpaceFillerSpawnerComponent.FillerType.None)
		{
			prefab = this._fullEnemyPrefab;
		}
		else
		{
			prefab = this._simpleEnemyPrefab;
			position.y = GameUtils.CalculateGroundHeight(position, RVOController.DefaultGroundCollision, 1f);
		}
		return (GameObject)EB.Replication.Manager.Instantiate(prefab, position, rotation, name);
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x000C43D0 File Offset: 0x000C25D0
	private void OnSpawn(GameObject spawnedEnemy, int charModelId, int spawnAnimationIndex, bool playEffect, SocketData.CharacterData characterData, CharacterTuningData tuningData, bool keepAlive, bool autoAggro)
	{
		if (spawnedEnemy == null)
		{
			DebugSystem.Log(string.Concat(new string[]
			{
				"Spawner ",
				this._spawner.name,
				" location ",
				base.name,
				" trying to initialize null spawned enemy"
			}), "Spanwers", LogType.Error);
			return;
		}
		CharacterComponent component = spawnedEnemy.GetComponent<CharacterComponent>();
		if (GameStateManager.Instance.State != eGameState.Dungeon)
		{
			ReplicationView[] components = spawnedEnemy.GetComponents<ReplicationView>();
			foreach (ReplicationView obj in components)
			{
				UnityEngine.Object.Destroy(obj);
			}
			CharacterTargetingComponent component2 = spawnedEnemy.GetComponent<CharacterTargetingComponent>();
			if (component2 != null)
			{
				component2.ClearViewRPC();
			}
			if (component != null)
			{
				component.ClearViewRPC();
			}
			StatsComponent component3 = spawnedEnemy.GetComponent<StatsComponent>();
			if (component3 != null)
			{
				component3.ClearViewRPC();
			}
			NetworkOwnershipComponent component4 = spawnedEnemy.GetComponent<NetworkOwnershipComponent>();
			if (component4 != null)
			{
				component4.ClearViewRPC();
			}
			NetworkLocomotionComponent component5 = spawnedEnemy.GetComponent<NetworkLocomotionComponent>();
			if (component5 != null)
			{
				component5.ClearViewRPC();
			}
			LocomotionComponentAPP component6 = spawnedEnemy.GetComponent<LocomotionComponentAPP>();
			if (component6 != null)
			{
				component6.ClearViewRPC();
			}
		}
		spawnedEnemy.SetActive(true);
		CharacterModel model = CharacterCatalog.Instance.GetModel(charModelId);
		if (model == null)
		{
			DebugSystem.Log(string.Concat(new object[]
			{
				"Spawner ",
				this._spawner.name,
				" location ",
				base.name,
				" --  can't get model for character model id ",
				charModelId
			}), "Spanwers", LogType.Error);
			return;
		}
		model.TryTurnOffShadowPlane(spawnedEnemy);
		EnemyController component7 = spawnedEnemy.GetComponent<EnemyController>();
		if (component7 != null)
		{
			component7.onAiStarted += this.OnChildAIStarted;
			component7.onDestroy += this.OnCharacterDies;
			component7.OnSpawn(model, this, spawnAnimationIndex, playEffect, tuningData);
		}
		else
		{
			EnemyController.SetUpSkeleton(model, spawnedEnemy.transform, null);
		}
		RewardsComponent component8 = spawnedEnemy.GetComponent<RewardsComponent>();
		if (null != component8)
		{
			if (characterData != null)
			{
				component8.PredeterminedCharacterData = characterData;
				if (!model.onlyDropsLootFromChildren)
				{
					component8.PredeterminedDrops = characterData.GetDropsForPlayer(Hub.Instance.LoginManager.LocalUserId.ToString());
					component8.PredeterminedXP = characterData.XP;
				}
				else
				{
					component8.PredeterminedDrops = null;
					component8.PredeterminedXP = 0;
				}
				component8.SetDropHealthAndMana(characterData.DropGroup.DropHealth, characterData.DropGroup.DropMana);
			}
			else
			{
				component8.PredeterminedDrops = null;
				component8.PredeterminedXP = 0;
			}
		}
		if (autoAggro)
		{
			CharacterTargetingComponent component9 = spawnedEnemy.GetComponent<CharacterTargetingComponent>();
			if (component9 != null)
			{
				component9.SetAttackTarget(global::PlayerManager.LocalPlayerController().gameObject, false);
			}
		}
		this.OnCharacterSpawned(component7, spawnedEnemy, model);
		DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
		if (dungeonTelemetryManager != null && model.team != eTeamId.Player)
		{
			dungeonTelemetryManager.CountSpawn();
		}
		this.onSpawned(spawnedEnemy, this, keepAlive);
		if (model.monsterType == eMonsterType.Boss)
		{
			GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
			if (gameState != null && !gameState.HaveAnyBossesSpawned)
			{
				gameState.HaveAnyBossesSpawned = true;
				FUSION_ShowBossNotification.CreateNotification(string.Empty);
			}
			EventManager.instance.Raise(new BossesSpawnedEvent());
		}
		if (spawnAnimationIndex < 0)
		{
			if (this.staggerAIActivation)
			{
				base.StartCoroutine(this.StaggerAIActivation(spawnedEnemy));
			}
			else
			{
				EventManager.instance.Raise(new SpawnEndedEvent(spawnedEnemy));
			}
		}
		NetworkLocomotionComponent component10 = spawnedEnemy.GetComponent<NetworkLocomotionComponent>();
		if (null != component10)
		{
			component10.OnSpawn();
		}
		InteractableComponent component11 = spawnedEnemy.GetComponent<InteractableComponent>();
		if (null != component11)
		{
			component11.interactionPoints.Clear();
			if (null != this.spawnerLocationInteractionPoint)
			{
				component11.interactionRange = 0.2f;
				component11.interactionPoints.Add(this.spawnerLocationInteractionPoint.transform);
			}
			else
			{
				component11.interactionRange = 3f;
			}
		}
		Holstering component12 = spawnedEnemy.GetComponent<Holstering>();
		if (component12 != null)
		{
			component12.OnSpawn();
		}
		RVOController component13 = spawnedEnemy.GetComponent<RVOController>();
		if (component13 != null)
		{
			component13.ShouldSnapToGround = this.enableGroundSnapping;
		}
		if (null != component)
		{
			component.ConversationTag = this.conversationTag;
		}
	}

	// Token: 0x06001D87 RID: 7559 RVA: 0x000C4854 File Offset: 0x000C2A54
	private IEnumerator StaggerAIActivation(GameObject spawnedEnemy)
	{
		float staggerTime = UnityEngine.Random.Range(0f, 0.25f);
		while (staggerTime > 0f)
		{
			staggerTime -= UnityEngine.Time.deltaTime;
			yield return null;
		}
		EventManager.instance.Raise(new SpawnEndedEvent(spawnedEnemy));
		yield break;
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x000C4878 File Offset: 0x000C2A78
	private IEnumerator InternalSubSpawn(GameObject sourceEnemy, int transformAnimationIndex, List<TransformData> transformData, bool keepAlive = true, List<SocketData.CharacterData> newCharacterDatas = null)
	{
		WaitForSeconds wait = new WaitForSeconds(0.1f);
		ViewId sourceEnemyViewId;
		if (sourceEnemy.GetComponent<NPCStatsComponent>() != null)
		{
			sourceEnemyViewId = base.FindReplicationViewForComponent<NPCStatsComponent>(sourceEnemy).viewId;
		}
		else
		{
			sourceEnemyViewId = base.FindReplicationViewForComponent<StatsComponent>(sourceEnemy).viewId;
		}
		for (int i = 0; i < transformData.Count; i++)
		{
			GameObject spawnedEnemy = this.InstantiateCharacterPrefab(transformData[i].position, transformData[i].rotation, transformData[i].characterModel, string.Empty);
			SocketData.CharacterData newCharacterData = (newCharacterDatas == null) ? null : newCharacterDatas[i];
			CharacterTuningData tuningData = new CharacterTuningData();
			tuningData.Roll(transformData[i].characterModel.GetId());
			ReplicationView enemySpawnedView = base.FindReplicationViewForComponent<NPCStatsComponent>(spawnedEnemy);
			if (this._viewRPC != null && enemySpawnedView != null)
			{
				if (keepAlive)
				{
					this._viewRPC.RPC("OnTransformRPC", RPCMode.Others, new object[]
					{
						sourceEnemyViewId,
						enemySpawnedView.viewId,
						transformData[i].characterModel.GetId(),
						tuningData,
						transformAnimationIndex,
						newCharacterData
					});
				}
				else
				{
					this._viewRPC.RPC("OnSubSpawnRPC", RPCMode.Others, new object[]
					{
						sourceEnemyViewId,
						enemySpawnedView.viewId,
						transformData[i].characterModel.GetId(),
						tuningData,
						transformAnimationIndex,
						newCharacterData
					});
				}
			}
			this.OnSubSpawn(sourceEnemy, spawnedEnemy, transformData[i].characterModel.GetId(), tuningData, transformAnimationIndex, keepAlive, newCharacterData);
			yield return wait;
		}
		yield break;
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x000C48E0 File Offset: 0x000C2AE0
	[FusionRPC]
	private void OnTransformRPC(ViewId sourceEnemyViewID, ViewId spawnedEnemyViewID, int charModelId, CharacterTuningData tuningData, int transformAnimationIndex, SocketData.CharacterData characterData)
	{
		if (this == null)
		{
			return;
		}
		GameObject objectFromViewId = EB.Replication.Manager.GetObjectFromViewId(sourceEnemyViewID);
		GameObject objectFromViewId2 = EB.Replication.Manager.GetObjectFromViewId(spawnedEnemyViewID);
		this.OnSubSpawn(objectFromViewId, objectFromViewId2, charModelId, tuningData, transformAnimationIndex, true, characterData);
	}

	// Token: 0x06001D8A RID: 7562 RVA: 0x000C4918 File Offset: 0x000C2B18
	[FusionRPC]
	private void OnSubSpawnRPC(ViewId sourceEnemyViewID, ViewId spawnedEnemyViewID, int charModelId, CharacterTuningData tuningData, int transformAnimationIndex, SocketData.CharacterData newCharacterData)
	{
		if (this == null)
		{
			return;
		}
		GameObject objectFromViewId = EB.Replication.Manager.GetObjectFromViewId(sourceEnemyViewID);
		GameObject objectFromViewId2 = EB.Replication.Manager.GetObjectFromViewId(spawnedEnemyViewID);
		this.OnSubSpawn(objectFromViewId, objectFromViewId2, charModelId, tuningData, transformAnimationIndex, false, newCharacterData);
	}

	// Token: 0x06001D8B RID: 7563 RVA: 0x000C4950 File Offset: 0x000C2B50
	private void OnSubSpawn(GameObject sourceEnemy, GameObject spawnedEnemy, int charModelId, CharacterTuningData tuningData, int spawnAnimationIndex, bool keepAlive = true, SocketData.CharacterData characterData = null)
	{
		DebugSystem.Log(string.Concat(new object[]
		{
			"OnSubSpawn Spawner ",
			this._spawner.name,
			" location ",
			base.name,
			" transforming from ",
			sourceEnemy.name,
			" to ",
			spawnedEnemy.name,
			" keepalive=",
			keepAlive
		}), "Spawners", LogType.Log);
		Controller component = sourceEnemy.GetComponent<Controller>();
		this.OnSpawn(spawnedEnemy, charModelId, spawnAnimationIndex, false, characterData, tuningData, keepAlive, false);
		if (keepAlive)
		{
			component.AddSpawnedCharacter(spawnedEnemy);
		}
		else
		{
			this.OnCharacterDies(component as EnemyController, sourceEnemy);
		}
	}

	// Token: 0x06001D8C RID: 7564 RVA: 0x000C4A0C File Offset: 0x000C2C0C
	private void OnChildAIStarted(EnemyController controller)
	{
		controller.onAiStarted -= this.OnChildAIStarted;
		if (this.onAIsStarted != null)
		{
			this.onAIsStarted(this);
		}
	}

	// Token: 0x06001D8D RID: 7565 RVA: 0x000C4A38 File Offset: 0x000C2C38
	private void OnCharacterSpawned(EnemyController enemyCtrl, GameObject spawnedCharacterGameObject, CharacterModel charMod)
	{
		if (charMod.team != eTeamId.Player && null != spawnedCharacterGameObject)
		{
			this._spawnedCharacters.Add(new SpawnerLocationComponent.SpawnedCharacter
			{
				gameObject = spawnedCharacterGameObject,
				enemyController = enemyCtrl
			});
		}
	}

	// Token: 0x06001D8E RID: 7566 RVA: 0x000C4A80 File Offset: 0x000C2C80
	private void OnCharacterDies(EnemyController destroyed)
	{
		this.OnCharacterDies(destroyed, (!(null != destroyed)) ? null : destroyed.gameObject);
	}

	// Token: 0x06001D8F RID: 7567 RVA: 0x000C4AA4 File Offset: 0x000C2CA4
	private void OnCharacterDies(EnemyController destroyed, GameObject destroyedCharacterGameObject)
	{
		if (this == null)
		{
			return;
		}
		if (destroyed != null)
		{
			destroyed.onAiStarted -= this.OnChildAIStarted;
			destroyed.onDestroy -= this.OnCharacterDies;
		}
		if (null != destroyedCharacterGameObject)
		{
			int num = this._spawnedCharacters.FindIndex((SpawnerLocationComponent.SpawnedCharacter spawned) => spawned.gameObject == destroyedCharacterGameObject);
			if (num >= 0)
			{
				this._spawnedCharacters.RemoveAt(num);
				this._spawner.OnCharacterKilled(destroyedCharacterGameObject);
			}
		}
	}

	// Token: 0x04001707 RID: 5895
	public const string EnemyCharacterPrefab = "EnemyCharacter";

	// Token: 0x04001708 RID: 5896
	public const string EnemyCharacterSimplePrefab = "EnemyCharacterSimple";

	// Token: 0x04001709 RID: 5897
	private SpawnerComponent _spawner;

	// Token: 0x0400170A RID: 5898
	[HideInInspector]
	public List<int> lootListIDs;

	// Token: 0x0400170B RID: 5899
	public bool usableInRefillSpawn = true;

	// Token: 0x0400170C RID: 5900
	public bool usableInInitialSpawn = true;

	// Token: 0x0400170D RID: 5901
	public bool staggerAIActivation;

	// Token: 0x0400170E RID: 5902
	public SpawnerLocationComponent.ePatrolType patrolType;

	// Token: 0x0400170F RID: 5903
	[SerializeField]
	private GameObject spawnerLocationWaypoint;

	// Token: 0x04001710 RID: 5904
	public List<GameObject> newSpawnerLocationWaypoints = new List<GameObject>();

	// Token: 0x04001711 RID: 5905
	public bool enableGroundSnapping = true;

	// Token: 0x04001712 RID: 5906
	public SpawnerLocationComponent.eConversationTag conversationTag;

	// Token: 0x04001713 RID: 5907
	private int _waypointIndex = -1;

	// Token: 0x04001714 RID: 5908
	private bool _pingpongReverse;

	// Token: 0x04001715 RID: 5909
	private bool _hasValidWaypoint = true;

	// Token: 0x04001716 RID: 5910
	public GameObject spawnerLocationInteractionPoint;

	// Token: 0x04001717 RID: 5911
	private GameObject _fullEnemyPrefab;

	// Token: 0x04001718 RID: 5912
	private GameObject _simpleEnemyPrefab;

	// Token: 0x04001719 RID: 5913
	private CharacterModel _lastCharModelSpawned;

	// Token: 0x0400171A RID: 5914
	private ReplicationView _viewRPC;

	// Token: 0x0400171B RID: 5915
	private List<SpawnerLocationComponent.SpawnedCharacter> _spawnedCharacters;

	// Token: 0x0200035B RID: 859
	public enum eConversationTag
	{
		// Token: 0x0400171F RID: 5919
		None,
		// Token: 0x04001720 RID: 5920
		Alpha,
		// Token: 0x04001721 RID: 5921
		Beta,
		// Token: 0x04001722 RID: 5922
		Gamma,
		// Token: 0x04001723 RID: 5923
		delta,
		// Token: 0x04001724 RID: 5924
		epsilon
	}

	// Token: 0x0200035C RID: 860
	public struct SpawnedCharacter
	{
		// Token: 0x04001725 RID: 5925
		public GameObject gameObject;

		// Token: 0x04001726 RID: 5926
		public EnemyController enemyController;
	}

	// Token: 0x0200035D RID: 861
	public enum ePatrolType
	{
		// Token: 0x04001728 RID: 5928
		ONCE,
		// Token: 0x04001729 RID: 5929
		LOOP,
		// Token: 0x0400172A RID: 5930
		PING_PONG
	}

	// Token: 0x02000B7A RID: 2938
	// (Invoke) Token: 0x06005924 RID: 22820
	public delegate void OnSpawned(GameObject spawned, SpawnerLocationComponent comp, bool keepAlive);

	// Token: 0x02000B7B RID: 2939
	// (Invoke) Token: 0x06005928 RID: 22824
	public delegate void OnAIsStarted(SpawnerLocationComponent location);
}
