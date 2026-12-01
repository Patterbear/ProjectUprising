using System;
using System.Collections;
using System.Collections.Generic;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000355 RID: 853
public class SpawnerComponent : MonoBehaviour, IInitializable
{
	// Token: 0x14000041 RID: 65
	// (add) Token: 0x06001D33 RID: 7475 RVA: 0x000C2D04 File Offset: 0x000C0F04
	// (remove) Token: 0x06001D34 RID: 7476 RVA: 0x000C2D20 File Offset: 0x000C0F20
	public event SpawnerComponent.OnSpawnEnemy onSpawnEnemy;

	// Token: 0x14000042 RID: 66
	// (add) Token: 0x06001D35 RID: 7477 RVA: 0x000C2D3C File Offset: 0x000C0F3C
	// (remove) Token: 0x06001D36 RID: 7478 RVA: 0x000C2D58 File Offset: 0x000C0F58
	public event SpawnerComponent.OnEnemiesSpawned onEnemiesSpawned;

	// Token: 0x14000043 RID: 67
	// (add) Token: 0x06001D37 RID: 7479 RVA: 0x000C2D74 File Offset: 0x000C0F74
	// (remove) Token: 0x06001D38 RID: 7480 RVA: 0x000C2D90 File Offset: 0x000C0F90
	public event SpawnerComponent.OnEnemiesCleared onEnemiesCleared;

	// Token: 0x14000044 RID: 68
	// (add) Token: 0x06001D39 RID: 7481 RVA: 0x000C2DAC File Offset: 0x000C0FAC
	// (remove) Token: 0x06001D3A RID: 7482 RVA: 0x000C2DC8 File Offset: 0x000C0FC8
	public event Action onWaveCleared;

	// Token: 0x06001D3B RID: 7483 RVA: 0x000C2DE4 File Offset: 0x000C0FE4
	public GameObject GetLocationRoot()
	{
		if (this.spawnerContainer == null)
		{
			return base.gameObject;
		}
		return this.spawnerContainer;
	}

	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x06001D3C RID: 7484 RVA: 0x000C2E04 File Offset: 0x000C1004
	// (set) Token: 0x06001D3D RID: 7485 RVA: 0x000C2E0C File Offset: 0x000C100C
	public List<int> CharactersSpawnedIDs
	{
		get
		{
			return this._locationsCharacterModelIDs;
		}
		set
		{
			this._locationsCharacterModelIDs = value;
		}
	}

	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x06001D3E RID: 7486 RVA: 0x000C2E18 File Offset: 0x000C1018
	// (set) Token: 0x06001D3F RID: 7487 RVA: 0x000C2E20 File Offset: 0x000C1020
	public SpawnerComponent.eSpawnerType SpawnerType
	{
		get
		{
			return this._spawnerType;
		}
		set
		{
			this._spawnerType = value;
		}
	}

	// Token: 0x170003F7 RID: 1015
	// (get) Token: 0x06001D40 RID: 7488 RVA: 0x000C2E2C File Offset: 0x000C102C
	// (set) Token: 0x06001D41 RID: 7489 RVA: 0x000C2E34 File Offset: 0x000C1034
	public DifficultyRatingModel DRModel
	{
		get
		{
			return this._difficultyRating;
		}
		set
		{
			this._difficultyRating = value;
		}
	}

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x06001D42 RID: 7490 RVA: 0x000C2E40 File Offset: 0x000C1040
	public int TotalDRSpawned
	{
		get
		{
			return this._totalDRSpawned;
		}
	}

	// Token: 0x170003F9 RID: 1017
	// (get) Token: 0x06001D43 RID: 7491 RVA: 0x000C2E48 File Offset: 0x000C1048
	public int DRActive
	{
		get
		{
			return this._drActive;
		}
	}

	// Token: 0x170003FA RID: 1018
	// (get) Token: 0x06001D44 RID: 7492 RVA: 0x000C2E50 File Offset: 0x000C1050
	public int WavesSpawned
	{
		get
		{
			return this._wavesSpawned;
		}
	}

	// Token: 0x170003FB RID: 1019
	// (get) Token: 0x06001D45 RID: 7493 RVA: 0x000C2E58 File Offset: 0x000C1058
	public int EnemyCount
	{
		get
		{
			return this._enemyCount;
		}
	}

	// Token: 0x170003FC RID: 1020
	// (get) Token: 0x06001D46 RID: 7494 RVA: 0x000C2E60 File Offset: 0x000C1060
	public int MinCount
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x170003FD RID: 1021
	// (get) Token: 0x06001D47 RID: 7495 RVA: 0x000C2E64 File Offset: 0x000C1064
	public int MaxCount
	{
		get
		{
			if (this._difficultyRating != null && this._difficultyRating.isRefilling)
			{
				return 999;
			}
			GameObject locationRoot = this.GetLocationRoot();
			if (locationRoot != null)
			{
				return locationRoot.GetComponentsInChildren<SpawnerLocationComponent>(true).Length;
			}
			return 0;
		}
	}

	// Token: 0x170003FE RID: 1022
	// (get) Token: 0x06001D48 RID: 7496 RVA: 0x000C2EB8 File Offset: 0x000C10B8
	public int MinSingleDR
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x170003FF RID: 1023
	// (get) Token: 0x06001D49 RID: 7497 RVA: 0x000C2EBC File Offset: 0x000C10BC
	public int MaxSingleDR
	{
		get
		{
			return int.MaxValue;
		}
	}

	// Token: 0x17000400 RID: 1024
	// (get) Token: 0x06001D4A RID: 7498 RVA: 0x000C2EC4 File Offset: 0x000C10C4
	// (set) Token: 0x06001D4B RID: 7499 RVA: 0x000C2ECC File Offset: 0x000C10CC
	public ISpawningLogic SpawningLogic
	{
		get
		{
			return this._spawningLogic;
		}
		set
		{
			this._spawningLogic = value;
		}
	}

	// Token: 0x06001D4C RID: 7500 RVA: 0x000C2ED8 File Offset: 0x000C10D8
	public void Initialize()
	{
		if (this._replicationView != null)
		{
			UnityEngine.Object.Destroy(this._replicationView);
		}
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			this._replicationView = base.gameObject.AddComponent<ReplicationView>();
			this._replicationView.observed = this;
		}
		for (int i = 0; i < this._locations.Count; i++)
		{
			this._locations[i].Initialize();
		}
	}

	// Token: 0x06001D4D RID: 7501 RVA: 0x000C2F5C File Offset: 0x000C115C
	public virtual void AutoNameSpawnLocations()
	{
	}

	// Token: 0x06001D4E RID: 7502 RVA: 0x000C2F60 File Offset: 0x000C1160
	public int SpawnEnemies()
	{
		if (!this.CanSpawnInCurrentGameState())
		{
			return 0;
		}
		if (!EB.Replication.Manager.IsHost)
		{
			return 0;
		}
		if (this.spawnTriggerType != SpawnerComponent.eSpawnTriggerType.Manual && this.spawnTriggerType != SpawnerComponent.eSpawnTriggerType.Overworld)
		{
			DebugSystem.Log("Spawner " + base.name + " cannot be triggered because its trigger type is not set to Manual.", "Spawners", LogType.Error);
			return 0;
		}
		if (this.CanSpawn())
		{
			base.StartCoroutine(this.SafeSpawnEnemies());
		}
		return this._enemyCount;
	}

	// Token: 0x06001D4F RID: 7503 RVA: 0x000C2FE0 File Offset: 0x000C11E0
	public void ForceSpawnEnemies(eSpawnAnimation spawnAnimation = eSpawnAnimation.None)
	{
		this._spawnAnimationIndex = spawnAnimation;
		base.StartCoroutine(this.SafeSpawnEnemies());
	}

	// Token: 0x06001D50 RID: 7504 RVA: 0x000C2FF8 File Offset: 0x000C11F8
	public void OnCharacterKilled(GameObject enemy)
	{
		CharacterComponent component = enemy.GetComponent<CharacterComponent>();
		if (null != component && null != component.Model && component.Model.team == eTeamId.Enemy && !component.Model.optionalKill)
		{
			this._enemyCount--;
		}
		if (component != null)
		{
			this._drActive -= component.Model.difficultyRating;
		}
		if (this._difficultyRating != null && this._difficultyRating.isRefilling && this._spawningLogic != null && this._spawningLogic.HasMoreToSpawn)
		{
			if (this._drActive < this._difficultyRating.refillMinConcurrentDR)
			{
				base.StartCoroutine(this.SafeSpawnEnemies());
			}
			return;
		}
		if (this._enemyCount <= 1 && this._allDropData.Count > 0 && !this._dropAssigned)
		{
			GameObject remainingEnemy = null;
			if (this._enemyCount == 1)
			{
				this.ForEachLocation(delegate(SpawnerLocationComponent loc)
				{
					EnemyController enemyController = null;
					if (loc.GetFirstSpawnedEnemy(ref enemyController))
					{
						remainingEnemy = enemyController.gameObject;
					}
				});
			}
			else if (this._enemyCount == 0)
			{
				remainingEnemy = enemy;
			}
			RewardsComponent rewardsComponent = (!(remainingEnemy == null)) ? remainingEnemy.GetComponent<RewardsComponent>() : enemy.GetComponent<RewardsComponent>();
			rewardsComponent.PredeterminedDrops = this._allDropData;
			if (GameConstants.UseHealthAndManaOrbs)
			{
				rewardsComponent.SetDropHealthAndMana(this._dropHealth, this._dropMana);
			}
			else
			{
				rewardsComponent.SetDropHealthAndMana(false, false);
			}
			this._dropAssigned = true;
		}
		if (this._enemyCount == 0)
		{
			if (this.onWaveCleared != null)
			{
				this.onWaveCleared();
			}
			if ((this._difficultyRating != null && this._difficultyRating.isRefilling) || (this._spawningLogic != null && this._wavesSpawned >= this._spawningLogic.TotalWaves))
			{
				this.MarkSpawnerFinished();
			}
		}
	}

	// Token: 0x06001D51 RID: 7505 RVA: 0x000C3214 File Offset: 0x000C1414
	public void ForEachLocation(Action<SpawnerLocationComponent> action)
	{
		foreach (SpawnerLocationComponent obj in this._locations)
		{
			action(obj);
		}
	}

	// Token: 0x06001D52 RID: 7506 RVA: 0x000C327C File Offset: 0x000C147C
	public void FixDRRating()
	{
		if (this.difficultyRatingId == 0 && !string.IsNullOrEmpty(this._difficultyRatingName))
		{
			this._difficultyRating = DifficultyRatingCatalog.Instance.GetModel("DR/" + this._difficultyRatingName);
			this.difficultyRatingId = this._difficultyRating.GetId();
		}
	}

	// Token: 0x06001D53 RID: 7507 RVA: 0x000C32D8 File Offset: 0x000C14D8
	public virtual void Awake()
	{
		this._gameStateContainedIn = GameStateManager.Instance.GetGameState<GameState>();
		this.FixDRRating();
		if (this._difficultyRating == null)
		{
			this._difficultyRating = DifficultyRatingCatalog.Instance.GetModel(this.difficultyRatingId);
		}
		if (this._difficultyRating == null && this._spawnerType == SpawnerComponent.eSpawnerType.MonsterSet)
		{
			DebugSystem.LogError("Spawner: " + base.gameObject + " does not have a difficulty rating!");
		}
		if (this._spawnerType == SpawnerComponent.eSpawnerType.Boss)
		{
			this._difficultyRating = null;
		}
		this._replicationView = base.GetComponent<ReplicationView>();
		this._locations = new List<SpawnerLocationComponent>(this.GetLocationRoot().GetComponentsInChildren<SpawnerLocationComponent>());
		this._locations.Sort((SpawnerLocationComponent loc1, SpawnerLocationComponent loc2) => string.Compare(loc1.name, loc2.name));
		this._locationsRandom = new List<SpawnerLocationComponent>(this._locations);
		foreach (SpawnerLocationComponent spawnerLocationComponent in this._locations)
		{
			spawnerLocationComponent.onSpawned += this.OnSpawned;
		}
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		SpawnerManager.Instance.RegisterSpawner(this);
	}

	// Token: 0x06001D54 RID: 7508 RVA: 0x000C344C File Offset: 0x000C164C
	public int GetDR()
	{
		if (this._difficultyRating == null)
		{
			this.FixDRRating();
			this._difficultyRating = DifficultyRatingCatalog.Instance.GetModel(this.difficultyRatingId);
		}
		if (this._difficultyRating == null)
		{
			Debug.LogError(string.Concat(new object[]
			{
				"Could not find DR for spawner: ",
				base.gameObject,
				" ID: ",
				this.difficultyRatingId,
				" Name: ",
				this._difficultyRatingName
			}));
			return 0;
		}
		return this._difficultyRating.drValue;
	}

	// Token: 0x06001D55 RID: 7509 RVA: 0x000C34EC File Offset: 0x000C16EC
	private void OnEnable()
	{
		if (this.SpawnerType == SpawnerComponent.eSpawnerType.Boss)
		{
			ComponentUpdateManager.StartUpdate(this, new Action(this.CheckEnemies), 30);
		}
		else
		{
			ComponentUpdateManager.StartUpdate(this, new Action(this.CheckEnemies), 3);
		}
	}

	// Token: 0x06001D56 RID: 7510 RVA: 0x000C3534 File Offset: 0x000C1734
	protected virtual void OnDestroy()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x06001D57 RID: 7511 RVA: 0x000C354C File Offset: 0x000C174C
	private void OnLevelStart(LevelStartEvent e)
	{
		this._isLevelStarted = true;
	}

	// Token: 0x06001D58 RID: 7512 RVA: 0x000C3558 File Offset: 0x000C1758
	private void Start()
	{
		this._enemyCount = 0;
		if (this.spawnTriggerType == SpawnerComponent.eSpawnTriggerType.Overworld && GameStateManager.Instance.State == eGameState.Overworld)
		{
			this.SpawnOverworldCharacters();
		}
	}

	// Token: 0x06001D59 RID: 7513 RVA: 0x000C3584 File Offset: 0x000C1784
	protected virtual void SpawnOverworldCharacters()
	{
	}

	// Token: 0x06001D5A RID: 7514 RVA: 0x000C3588 File Offset: 0x000C1788
	private void CheckEnemies()
	{
		if (!EB.Replication.Manager.IsHost || !this._isLevelStarted)
		{
			return;
		}
		this.CheckForEnemyAggro();
		if (this.spawnTriggerType != SpawnerComponent.eSpawnTriggerType.Automatic)
		{
			return;
		}
		if (this.CanSpawn() && this.IsEnemyClose())
		{
			base.StartCoroutine(this.SafeSpawnEnemies());
		}
	}

	// Token: 0x06001D5B RID: 7515 RVA: 0x000C35E0 File Offset: 0x000C17E0
	private bool IsEnemyClose()
	{
		Vector3 position = base.gameObject.transform.position;
		float num = this.spawnRadius * this.spawnRadius;
		for (int i = 0; i < global::PlayerManager.sPlayerControllers.Count; i++)
		{
			PlayerController playerController = global::PlayerManager.sPlayerControllers[i];
			float num2 = Vector3.SqrMagnitude(position - playerController.gameObject.transform.position);
			if (num2 <= num)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001D5C RID: 7516 RVA: 0x000C365C File Offset: 0x000C185C
	private IEnumerator RaiseSpawnerFinishedSpawningEvent(GameObject gameObject)
	{
		yield return null;
		EventManager.instance.Raise(new SpawnerFinishedSpawningEvent(gameObject));
		yield break;
	}

	// Token: 0x06001D5D RID: 7517 RVA: 0x000C3680 File Offset: 0x000C1880
	private bool CanSpawnInCurrentGameState()
	{
		if (this.AreWeLeavingGameState())
		{
			return false;
		}
		if (GameStateManager.Instance.State == eGameState.Overworld && this.spawnTriggerType != SpawnerComponent.eSpawnTriggerType.Overworld)
		{
			DebugSystem.Log(base.name + " is not an overworld spawner. Only Opportunity, story, and filler spawners are allowed in the social space", "Spawners", LogType.Error);
			return false;
		}
		return true;
	}

	// Token: 0x06001D5E RID: 7518 RVA: 0x000C36D4 File Offset: 0x000C18D4
	private bool AreWeLeavingGameState()
	{
		return this._gameStateContainedIn != GameStateManager.Instance.GetGameState<GameState>();
	}

	// Token: 0x06001D5F RID: 7519 RVA: 0x000C36EC File Offset: 0x000C18EC
	private IEnumerator SafeSpawnEnemies()
	{
		if (!this.CanSpawnInCurrentGameState())
		{
			yield break;
		}
		if (this._spawningLogic == null)
		{
			DebugSystem.Log("Spawner " + base.name + " trying to spawn without spawning logic. Try pushing data to server.", "Spawners", LogType.Error);
			yield break;
		}
		while (this._isCurrentlySpawning)
		{
			yield return null;
		}
		this._isCurrentlySpawning = true;
		List<SpawnerLocationComponent> locationsToUse = this._locations;
		if (this._difficultyRating != null)
		{
			if (!this._difficultyRating.isRefilling)
			{
				this._spawningLogic.SetWave(this._wavesSpawned);
			}
			else if (this._hasSpawnedOnce)
			{
				GameUtils.Shuffle<SpawnerLocationComponent>(this._locationsRandom);
				locationsToUse = this._locationsRandom;
			}
		}
		else if (this._spawnerType == SpawnerComponent.eSpawnerType.Boss)
		{
			this._spawningLogic.SetWave(this._wavesSpawned);
		}
		int numberOfEnemies = this._spawningLogic.GetCombination().Length;
		int healthOrbEnemy = UnityEngine.Random.Range(0, numberOfEnemies);
		int manaOrbEnemy = UnityEngine.Random.Range(0, numberOfEnemies);
		int numSpawned = 0;
		int i = -1;
		while (numSpawned < numberOfEnemies)
		{
			i++;
			int location = i % locationsToUse.Count;
			if (numSpawned == 0 && i > locationsToUse.Count)
			{
				DebugSystem.LogError("Spawner has no " + ((!this._hasSpawnedOnce) ? "INITIAL" : "REFILL") + " spawn points: " + base.gameObject.name);
				break;
			}
			if (this._hasSpawnedOnce || locationsToUse[location].usableInInitialSpawn)
			{
				if (!this._hasSpawnedOnce || locationsToUse[location].usableInRefillSpawn)
				{
					if (!this.TrySpawn(locationsToUse[location], numSpawned == healthOrbEnemy, numSpawned == manaOrbEnemy))
					{
						break;
					}
					numSpawned++;
					yield return null;
				}
			}
		}
		this._hasSpawnedOnce = true;
		if (numSpawned > 0)
		{
			this.RaiseSafeSpawnEnemiesEvents();
		}
		base.StartCoroutine(this.RaiseSpawnerFinishedSpawningEvent(base.gameObject));
		if (this.onEnemiesSpawned != null)
		{
			this.onEnemiesSpawned(this, this._enemyCount);
		}
		this._isCurrentlySpawning = false;
		if ((this._difficultyRating != null && !this._difficultyRating.isRefilling) || this._spawnerType == SpawnerComponent.eSpawnerType.Boss)
		{
			this.WavesSpawnedUpdate(this._wavesSpawned + 1);
			if (this._wavesSpawned < this._spawningLogic.TotalWaves)
			{
				bool hasCleared = false;
				Action onClearedDelegate = delegate()
				{
					hasCleared = true;
				};
				this.onWaveCleared = (Action)Delegate.Combine(this.onWaveCleared, onClearedDelegate);
				WaitForSeconds wait = new WaitForSeconds(0.25f);
				while (!hasCleared)
				{
					yield return wait;
				}
				this.onWaveCleared = (Action)Delegate.Remove(this.onWaveCleared, onClearedDelegate);
				base.StartCoroutine(this.SafeSpawnEnemies());
			}
		}
		yield break;
	}

	// Token: 0x06001D60 RID: 7520 RVA: 0x000C3708 File Offset: 0x000C1908
	private void RaiseSafeSpawnEnemiesEvents()
	{
		if (null == this._containedIn)
		{
			this._containedIn = LevelDescriptor.current.GetZoneForPosition(base.transform.position);
		}
		if (null != this._containedIn)
		{
			this._containedIn.SetEnemiesHaveBeenSpawnedInZone();
		}
	}

	// Token: 0x06001D61 RID: 7521 RVA: 0x000C3760 File Offset: 0x000C1960
	private bool TrySpawn(SpawnerLocationComponent loc, bool hasHealthOrb, bool hasManaOrb)
	{
		if (this._difficultyRating != null && this._difficultyRating.isRefilling && this._drActive >= this._difficultyRating.refillMaxConcurrentDR)
		{
			return false;
		}
		SocketData.CharacterData characterData = null;
		CharacterModel characterModel;
		if (this._spawningLogic is ServerSpawning)
		{
			characterData = (this._spawningLogic as ServerSpawning).GetCharacterDataToSpawn();
			if (characterData != null)
			{
				characterModel = CharacterCatalog.Instance.GetModel(characterData.CharacterId);
				if (characterData == null)
				{
					DebugSystem.Log("Spawner " + base.name + " null character data", "Spawners", LogType.Error);
				}
			}
			else
			{
				characterModel = null;
			}
		}
		else
		{
			characterModel = this._spawningLogic.GetModelToSpawn();
		}
		if (characterModel == null)
		{
			return false;
		}
		loc.onAIsStarted += this.OnEnemyStartedAI;
		CharacterTuningData characterTuningData = new CharacterTuningData();
		if (characterData != null)
		{
			if (characterData.DropGroup == null)
			{
				characterData.DropGroup = new SocketData.DropGroupData();
			}
			characterTuningData.Roll(characterData.CharacterId);
			if (GameConstants.UseHealthAndManaOrbs)
			{
				characterData.DropGroup.DropHealth = hasHealthOrb;
				characterData.DropGroup.DropMana = hasManaOrb;
			}
			if (this.dropAllLootOnLastEnemy && EB.Replication.Manager.IsHost)
			{
				if (this._replicationView != null)
				{
					this._replicationView.RPC("OnAddDeferredDropDataRPC", RPCMode.Others, new object[]
					{
						characterData.DropGroup
					});
				}
				this.OnAddDeferredDropDataRPC(characterData.DropGroup);
				characterData.DropGroup = new SocketData.DropGroupData();
			}
		}
		loc.Spawn(characterModel, this._spawnAnimationIndex, this._playSpawnEffects, characterData, characterTuningData, this._hasSpawnedOnce);
		this._totalDRSpawned += characterModel.difficultyRating;
		this._drActive += characterModel.difficultyRating;
		return true;
	}

	// Token: 0x06001D62 RID: 7522 RVA: 0x000C3930 File Offset: 0x000C1B30
	protected void WavesSpawnedUpdate(int wavesSpawned)
	{
		this.WavesSpawnedUpdateRPC(wavesSpawned);
		if (null != this._replicationView)
		{
			this._replicationView.RPC("WavesSpawnedUpdateRPC", RPCMode.Others, new object[]
			{
				wavesSpawned
			});
		}
	}

	// Token: 0x06001D63 RID: 7523 RVA: 0x000C3978 File Offset: 0x000C1B78
	[FusionRPC]
	protected void WavesSpawnedUpdateRPC(int wavesSpawned)
	{
		this._wavesSpawned = wavesSpawned;
	}

	// Token: 0x06001D64 RID: 7524 RVA: 0x000C3984 File Offset: 0x000C1B84
	protected void MarkSpawnerFinished()
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.MarkSpawnerFinishedRPC();
			if (null != this._replicationView)
			{
				this._replicationView.RPC("MarkSpawnerFinishedRPC", RPCMode.Others, new object[0]);
			}
		}
	}

	// Token: 0x06001D65 RID: 7525 RVA: 0x000C39D0 File Offset: 0x000C1BD0
	[FusionRPC]
	protected void MarkSpawnerFinishedRPC()
	{
		if (this.onEnemiesCleared != null)
		{
			this.onEnemiesCleared();
		}
		if (this.notifyOnAllEnemiesKilled)
		{
			EventManager.instance.Raise(new AllSpawnerEnemiesKilledEvent(base.gameObject));
		}
	}

	// Token: 0x06001D66 RID: 7526 RVA: 0x000C3A14 File Offset: 0x000C1C14
	[FusionRPC]
	protected void OnAddDeferredDropDataRPC(SocketData.DropGroupData data)
	{
		string key = Hub.Instance.LoginManager.LocalUserId.ToString();
		if (data.Drops.ContainsKey(key))
		{
			this._allDropData.AddRange(data.Drops[key]);
		}
		this._dropHealth = (this._dropHealth || data.DropHealth);
		this._dropMana = (this._dropMana || data.DropMana);
	}

	// Token: 0x06001D67 RID: 7527 RVA: 0x000C3A94 File Offset: 0x000C1C94
	private bool CanSpawn()
	{
		if (!this.CanSpawnInCurrentGameState())
		{
			return false;
		}
		if (this._isCurrentlySpawning)
		{
			return false;
		}
		if (this._enemyCount != 0)
		{
			return false;
		}
		if (this._wavesSpawned > 0)
		{
			return false;
		}
		if (this._spawningLogic != null)
		{
			if (this._difficultyRating != null && this._difficultyRating.isRefilling && !this._spawningLogic.HasMoreToSpawn)
			{
				return false;
			}
			if (this._wavesSpawned >= this._spawningLogic.TotalWaves)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001D68 RID: 7528 RVA: 0x000C3B30 File Offset: 0x000C1D30
	private void OnSpawned(GameObject spawned, SpawnerLocationComponent comp, bool keepAlive)
	{
		Controller component = spawned.GetComponent<Controller>();
		if (null != component && component.CharacterModel.team == eTeamId.Enemy && !component.CharacterModel.optionalKill)
		{
			this._enemyCount++;
		}
		if (this.onSpawnEnemy != null)
		{
			this.onSpawnEnemy(this, spawned);
		}
	}

	// Token: 0x06001D69 RID: 7529 RVA: 0x000C3B98 File Offset: 0x000C1D98
	private void OnEnemyStartedAI(SpawnerLocationComponent loc)
	{
		loc.onAIsStarted -= this.OnEnemyStartedAI;
	}

	// Token: 0x06001D6A RID: 7530 RVA: 0x000C3BAC File Offset: 0x000C1DAC
	private void CheckForEnemyAggro()
	{
		bool areEnemiesAggroed = this._areEnemiesAggroed;
		this._areEnemiesAggroed = false;
		for (int i = 0; i < this._locations.Count; i++)
		{
			this._locations[i].ForEachSpawnedEnemyController(new Func<EnemyController, bool>(this.SetEnemyAggro));
			if (this._areEnemiesAggroed)
			{
				break;
			}
		}
		if (areEnemiesAggroed != this._areEnemiesAggroed)
		{
			EventManager.instance.Raise(new SpawnerEnemiesAggroEvent(base.gameObject, this._areEnemiesAggroed));
		}
	}

	// Token: 0x06001D6B RID: 7531 RVA: 0x000C3C38 File Offset: 0x000C1E38
	private bool SetEnemyAggro(EnemyController enemyController)
	{
		if (enemyController.Targeting.AttackTarget != null)
		{
			this._areEnemiesAggroed = true;
			return false;
		}
		return true;
	}

	// Token: 0x040016D6 RID: 5846
	public SpawnerComponent.eSpawnTriggerType spawnTriggerType;

	// Token: 0x040016D7 RID: 5847
	public float spawnRadius;

	// Token: 0x040016D8 RID: 5848
	public bool dropAllLootOnLastEnemy;

	// Token: 0x040016D9 RID: 5849
	public bool notifyOnAllEnemiesKilled = true;

	// Token: 0x040016DA RID: 5850
	public GameObject spawnerContainer;

	// Token: 0x040016DB RID: 5851
	[HideInInspector]
	[SerializeField]
	private List<int> _locationsCharacterModelIDs;

	// Token: 0x040016DC RID: 5852
	[SerializeField]
	public SpawnerComponent.eSpawnerType _spawnerType;

	// Token: 0x040016DD RID: 5853
	[SerializeField]
	public DungeonModel.eMonsterSetsList monsterSetsList = DungeonModel.eMonsterSetsList.MonsterSetsA;

	// Token: 0x040016DE RID: 5854
	[SerializeField]
	public eSpawnAnimation _spawnAnimationIndex = eSpawnAnimation.None;

	// Token: 0x040016DF RID: 5855
	[SerializeField]
	public bool _playSpawnEffects;

	// Token: 0x040016E0 RID: 5856
	[SerializeField]
	public string _difficultyRatingName;

	// Token: 0x040016E1 RID: 5857
	public int difficultyRatingId;

	// Token: 0x040016E2 RID: 5858
	private DifficultyRatingModel _difficultyRating;

	// Token: 0x040016E3 RID: 5859
	private bool _areEnemiesAggroed;

	// Token: 0x040016E4 RID: 5860
	private bool _isCurrentlySpawning;

	// Token: 0x040016E5 RID: 5861
	protected List<SpawnerLocationComponent> _locations = new List<SpawnerLocationComponent>();

	// Token: 0x040016E6 RID: 5862
	private List<SpawnerLocationComponent> _locationsRandom;

	// Token: 0x040016E7 RID: 5863
	private int _enemyCount;

	// Token: 0x040016E8 RID: 5864
	private bool _isLevelStarted;

	// Token: 0x040016E9 RID: 5865
	[SerializeField]
	private ReplicationView _replicationView;

	// Token: 0x040016EA RID: 5866
	protected ISpawningLogic _spawningLogic;

	// Token: 0x040016EB RID: 5867
	private List<SocketData.DropData> _allDropData = new List<SocketData.DropData>();

	// Token: 0x040016EC RID: 5868
	private bool _dropHealth;

	// Token: 0x040016ED RID: 5869
	private bool _dropMana;

	// Token: 0x040016EE RID: 5870
	private bool _dropAssigned;

	// Token: 0x040016EF RID: 5871
	private int _totalDRSpawned;

	// Token: 0x040016F0 RID: 5872
	private int _drActive;

	// Token: 0x040016F1 RID: 5873
	private int _wavesSpawned;

	// Token: 0x040016F2 RID: 5874
	private ZoneDescriptor _containedIn;

	// Token: 0x040016F3 RID: 5875
	private bool _hasSpawnedOnce;

	// Token: 0x040016F4 RID: 5876
	private GameState _gameStateContainedIn;

	// Token: 0x02000356 RID: 854
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
	public class SpawnTriggerTypeUsageAttribute : Attribute
	{
		// Token: 0x06001D6D RID: 7533 RVA: 0x000C3C7C File Offset: 0x000C1E7C
		public SpawnTriggerTypeUsageAttribute(bool canBeSetByLevelDesigners)
		{
			this.canBeSetByDesign = canBeSetByLevelDesigners;
		}

		// Token: 0x040016FA RID: 5882
		public bool canBeSetByDesign;
	}

	// Token: 0x02000357 RID: 855
	public enum eSpawnTriggerType
	{
		// Token: 0x040016FC RID: 5884
		[SpawnerComponent.SpawnTriggerTypeUsageAttribute(true)]
		Automatic,
		// Token: 0x040016FD RID: 5885
		[SpawnerComponent.SpawnTriggerTypeUsageAttribute(true)]
		Manual,
		// Token: 0x040016FE RID: 5886
		[SpawnerComponent.SpawnTriggerTypeUsageAttribute(false)]
		Overworld
	}

	// Token: 0x02000358 RID: 856
	public enum eSpawnerType
	{
		// Token: 0x04001700 RID: 5888
		MonsterSet,
		// Token: 0x04001701 RID: 5889
		Character,
		// Token: 0x04001702 RID: 5890
		Boss
	}

	// Token: 0x02000B77 RID: 2935
	// (Invoke) Token: 0x06005918 RID: 22808
	public delegate void OnSpawnEnemy(SpawnerComponent spawnerComp, GameObject enemy);

	// Token: 0x02000B78 RID: 2936
	// (Invoke) Token: 0x0600591C RID: 22812
	public delegate void OnEnemiesSpawned(SpawnerComponent spawnerComp, int enemiesSpawned);

	// Token: 0x02000B79 RID: 2937
	// (Invoke) Token: 0x06005920 RID: 22816
	public delegate void OnEnemiesCleared();
}
