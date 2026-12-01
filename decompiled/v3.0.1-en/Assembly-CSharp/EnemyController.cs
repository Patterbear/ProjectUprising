using System;
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using EB;
using EB.Replication;
using EB.Sparx;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x020002F2 RID: 754
public class EnemyController : Controller
{
	// Token: 0x14000030 RID: 48
	// (add) Token: 0x060018CB RID: 6347 RVA: 0x000AAE3C File Offset: 0x000A903C
	// (remove) Token: 0x060018CC RID: 6348 RVA: 0x000AAE58 File Offset: 0x000A9058
	public event EnemyController.OnAiStarted onAiStarted;

	// Token: 0x14000031 RID: 49
	// (add) Token: 0x060018CD RID: 6349 RVA: 0x000AAE74 File Offset: 0x000A9074
	// (remove) Token: 0x060018CE RID: 6350 RVA: 0x000AAE90 File Offset: 0x000A9090
	public event System.Action<EnemyController> onDestroy;

	// Token: 0x17000365 RID: 869
	// (get) Token: 0x060018CF RID: 6351 RVA: 0x000AAEAC File Offset: 0x000A90AC
	public SpawnerLocationComponent ParentSpawnerLoc
	{
		get
		{
			return this._parentSpawnerLoc;
		}
	}

	// Token: 0x17000366 RID: 870
	// (get) Token: 0x060018D0 RID: 6352 RVA: 0x000AAEB4 File Offset: 0x000A90B4
	public int BehaviorTreeID
	{
		get
		{
			if (this._behaviorTree == null)
			{
				return int.MinValue;
			}
			return this._behaviorTree.ExternalBehavior.BehaviorSource.BehaviorID;
		}
	}

	// Token: 0x17000367 RID: 871
	// (get) Token: 0x060018D1 RID: 6353 RVA: 0x000AAEF0 File Offset: 0x000A90F0
	public RangedSlot ActiveRangedSlot
	{
		get
		{
			return this._activeRangedSlot;
		}
	}

	// Token: 0x17000368 RID: 872
	// (get) Token: 0x060018D2 RID: 6354 RVA: 0x000AAEF8 File Offset: 0x000A90F8
	// (set) Token: 0x060018D3 RID: 6355 RVA: 0x000AAF00 File Offset: 0x000A9100
	public bool ControlledByCinematic
	{
		get
		{
			return this._controlledByCinematic;
		}
		set
		{
			this._controlledByCinematic = value;
		}
	}

	// Token: 0x17000369 RID: 873
	// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000AAF0C File Offset: 0x000A910C
	public CharacterTargetingComponent CharacterTargetingComponent
	{
		get
		{
			return this._targetingComponent;
		}
	}

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x060018D5 RID: 6357 RVA: 0x000AAF14 File Offset: 0x000A9114
	// (set) Token: 0x060018D6 RID: 6358 RVA: 0x000AAF1C File Offset: 0x000A911C
	public Ability SelectedAbility { get; set; }

	// Token: 0x1700036B RID: 875
	// (get) Token: 0x060018D7 RID: 6359 RVA: 0x000AAF28 File Offset: 0x000A9128
	public bool IsLocallyOwned
	{
		get
		{
			return NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network);
		}
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x000AAF3C File Offset: 0x000A913C
	private bool CanThink()
	{
		if (this._statsComponent == null || !this._canSearchForTarget || !this._isReadyToSearch)
		{
			return false;
		}
		bool flag = this.IsLocallyOwned && this._statsComponent.IsAlive && this._characterComponent.State != eCharacterState.Casting && this._characterComponent.State != eCharacterState.Fear && this._characterComponent.State != eCharacterState.Spawn && this._characterComponent.State != eCharacterState.Interrupt && this._characterComponent.State != eCharacterState.Transform;
		if (this._conditionComponent != null)
		{
			flag &= this._conditionComponent.CanUseCombat;
		}
		return flag;
	}

	// Token: 0x060018D9 RID: 6361 RVA: 0x000AB008 File Offset: 0x000A9208
	public void SetTargetSearchPaused(bool isPaused)
	{
		if (this.IsLocallyOwned)
		{
			this.SetTargetSearchPausedRPC(isPaused);
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("SetTargetSearchPausedRPC", RPCMode.Others, new object[]
				{
					isPaused
				});
			}
		}
	}

	// Token: 0x060018DA RID: 6362 RVA: 0x000AB058 File Offset: 0x000A9258
	[FusionRPC]
	protected void SetTargetSearchPausedRPC(bool isPaused)
	{
		this._canSearchForTarget = !isPaused;
		if (isPaused)
		{
			this.SendTargetChangedEvent(null);
			this.SetAttackTarget(null, true);
		}
	}

	// Token: 0x060018DB RID: 6363 RVA: 0x000AB07C File Offset: 0x000A927C
	public bool CanMove()
	{
		return !(this._conditionComponent != null) || this._conditionComponent.CanMove;
	}

	// Token: 0x060018DC RID: 6364 RVA: 0x000AB09C File Offset: 0x000A929C
	public override bool CanFireAbilityOn(Ability ability, GameObject target, Vector3? position)
	{
		return ability.IsAvailable(target, position) == Ability.eCastResult.ReadyToCast && this._statsComponent.IsAlive && !this._isAbilityWaiting && (this._characterComponent.State == eCharacterState.Idle || this._characterComponent.State == eCharacterState.ChaseTarget || this._characterComponent.State == eCharacterState.ChaseTargetSlot || this._characterComponent.State == eCharacterState.AttackTarget) && (this._conditionComponent == null || this._conditionComponent.CanUseAbilities);
	}

	// Token: 0x060018DD RID: 6365 RVA: 0x000AB13C File Offset: 0x000A933C
	public bool GetBestRangedPosition(Vector3 targetLocation, out Vector3 bestTarget, float maxRadius, float minRadius)
	{
		float num = 0f;
		bestTarget = base.transform.position;
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		bool result = false;
		List<Vector3> randomPointsOnNavmesh = AStarPathfindingUtils.GetRandomPointsOnNavmesh(targetLocation, 4, maxRadius, minRadius, 0f);
		for (int i = 0; i < randomPointsOnNavmesh.Count; i++)
		{
			float sqrMagnitude = (randomPointsOnNavmesh[i] - targetLocation).sqrMagnitude;
			if (sqrMagnitude > num && AStarPathfindingUtils.IsVisible(randomPointsOnNavmesh[i], targetLocation, simulator, false))
			{
				result = true;
				bestTarget = randomPointsOnNavmesh[i];
				num = sqrMagnitude;
			}
		}
		return result;
	}

	// Token: 0x060018DE RID: 6366 RVA: 0x000AB1E8 File Offset: 0x000A93E8
	public bool GetBestRangedPosition(Vector3 targetLocation, out Vector3 bestTarget)
	{
		return this.GetBestRangedPosition(targetLocation, out bestTarget, base.CombatController.AttackRange, base.CombatController.AttackRange / 2f);
	}

	// Token: 0x060018DF RID: 6367 RVA: 0x000AB21C File Offset: 0x000A941C
	public Vector3 GetBestWanderPosition(Vector3 centerPosition, float radius, float minRadius = 0f)
	{
		List<Vector3> randomPointsOnNavmesh = AStarPathfindingUtils.GetRandomPointsOnNavmesh(centerPosition, 1, radius, minRadius, 0f);
		if (randomPointsOnNavmesh.Count > 0)
		{
			return randomPointsOnNavmesh[0];
		}
		return centerPosition;
	}

	// Token: 0x060018E0 RID: 6368 RVA: 0x000AB250 File Offset: 0x000A9450
	public Vector3 GetBestPatrolPosition(Vector3 targetLocation)
	{
		List<Vector3> randomPointsOnNavmesh = AStarPathfindingUtils.GetRandomPointsOnNavmesh(targetLocation, 1, base.CombatController.AttackRange * 4f, base.CombatController.AttackRange * 2f, 0f);
		if (randomPointsOnNavmesh != null && randomPointsOnNavmesh.Count > 0 && AStarPathfindingUtils.IsVisible(targetLocation, randomPointsOnNavmesh[0], AStarPathfindingUtils.GetSimulator(), false) && (randomPointsOnNavmesh[0] - base.transform.position).sqrMagnitude <= 25f)
		{
			return randomPointsOnNavmesh[0];
		}
		return base.transform.position;
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x000AB2F4 File Offset: 0x000A94F4
	public Vector3 GetBestEscapePosition()
	{
		List<PlayerController> sPlayerControllers = global::PlayerManager.sPlayerControllers;
		Vector3 position = base.transform.position;
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < sPlayerControllers.Count; i++)
		{
			PlayerController playerController = sPlayerControllers[i];
			Vector3 b = position - playerController.transform.position;
			vector += b;
		}
		return position + vector;
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x000AB364 File Offset: 0x000A9564
	private void OnEnable()
	{
		EventManager.instance.AddListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent), 0);
		EventManager.instance.AddListener<HealEffectEvent>(new EventManager.EventDelegate<HealEffectEvent>(this.OnHealEffect), 0);
		EventManager.instance.AddListener<BuffEffectEvent>(new EventManager.EventDelegate<BuffEffectEvent>(this.OnBuffEffect), 0);
		EventManager.instance.AddListener<OnDamageEvent>(new EventManager.EventDelegate<OnDamageEvent>(this.OnDamage), 0);
		EventManager.instance.AddListener<OnDeathEvent>(new EventManager.EventDelegate<OnDeathEvent>(this.OnGlobalDeath), 0);
		EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDialogueEvent), 0);
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x000AB3FC File Offset: 0x000A95FC
	protected override void OnDisable()
	{
		base.OnDisable();
		EventManager.instance.RemoveListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent));
		EventManager.instance.RemoveListener<HealEffectEvent>(new EventManager.EventDelegate<HealEffectEvent>(this.OnHealEffect));
		EventManager.instance.RemoveListener<BuffEffectEvent>(new EventManager.EventDelegate<BuffEffectEvent>(this.OnBuffEffect));
		EventManager.instance.RemoveListener<OnDamageEvent>(new EventManager.EventDelegate<OnDamageEvent>(this.OnDamage));
		EventManager.instance.RemoveListener<OnDeathEvent>(new EventManager.EventDelegate<OnDeathEvent>(this.OnGlobalDeath));
		EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDialogueEvent));
		this._isAITemporarilyDisabled = false;
		if (this._behaviorTree != null)
		{
			this._behaviorTree.StartWhenEnabled = false;
		}
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x000AB4B8 File Offset: 0x000A96B8
	private void SetDialogueAIState(DialogueEvent.EventType state)
	{
		if (state == DialogueEvent.EventType.start)
		{
			this._isAITemporarilyDisabled = true;
			this.SetAIAwake(false);
			this.SetAttackTarget(null, true);
			if (base.Stats != null && base.Stats.Team == eTeamId.Enemy)
			{
				this.StopLocomotion();
			}
		}
		else if (state == DialogueEvent.EventType.stop)
		{
			this._isAITemporarilyDisabled = false;
			this.SetAIAwake(true);
		}
	}

	// Token: 0x060018E5 RID: 6373 RVA: 0x000AB524 File Offset: 0x000A9724
	private void OnDialogueEvent(DialogueEvent evt)
	{
		this.SetDialogueAIState(evt.GetEventType());
	}

	// Token: 0x060018E6 RID: 6374 RVA: 0x000AB534 File Offset: 0x000A9734
	private new void Awake()
	{
		base.Awake();
		EventManager.instance.AddListener<SpawnEndedEvent>(new EventManager.EventDelegate<SpawnEndedEvent>(this.OnSpawnAnimationEnded), 0);
		this._targetChangedEvent.owner = base.gameObject;
		this._fsm = base.GetComponent<PlayMakerFSM>();
		this._behaviorTree = base.gameObject.GetComponent<BehaviorTree>();
		this._network = base.GetComponent<NetworkOwnershipComponent>();
		this._targetingComponent = base.GetComponent<CharacterTargetingComponent>();
		this._rewardsComponent = base.GetComponent<RewardsComponent>();
	}

	// Token: 0x060018E7 RID: 6375 RVA: 0x000AB5B0 File Offset: 0x000A97B0
	public void OnDestroy()
	{
		this.OnDisable();
		EventManager.instance.RemoveListener<SpawnEndedEvent>(new EventManager.EventDelegate<SpawnEndedEvent>(this.OnSpawnAnimationEnded));
		if (this._cachedMaterials != null)
		{
			this._cachedMaterials = null;
		}
		if (this._deathMaterials != null)
		{
			for (int i = 0; i < this._deathMaterials.Length; i++)
			{
				if (this._deathMaterials[i] != null)
				{
					UnityEngine.Object.Destroy(this._deathMaterials[i]);
				}
			}
			this._deathMaterials = null;
		}
		if (this._renderers != null)
		{
			this._renderers = null;
		}
	}

	// Token: 0x060018E8 RID: 6376 RVA: 0x000AB648 File Offset: 0x000A9848
	private void Start()
	{
		this._conditionComponent = base.GetComponent<ConditionComponent>();
		this._statsComponent.onDeath += this.OnDeath;
	}

	// Token: 0x060018E9 RID: 6377 RVA: 0x000AB670 File Offset: 0x000A9870
	public static GameObject SetUpSkeleton(CharacterModel characterModel, Transform trans, EnemyController enemy)
	{
		GameObject gameObject = (GameObject)ObjectManager.instance.GetNext(characterModel.ResourcePrefabName, trans.position, Quaternion.identity, string.Empty);
		if (gameObject == null)
		{
			string str = (!(null != characterModel)) ? "<null character model>" : characterModel.ResourcePrefabName;
			DebugSystem.Log("Could not create spawned character's skinned rig: " + str, LogType.Error);
			return null;
		}
		if (null != enemy && characterModel.isRuntimeGeneratedNPC)
		{
			enemy.GenerateRuntimeNPC(gameObject);
		}
		gameObject.name = characterModel.ModifiedPrefabName;
		gameObject.tag = "CharacterMesh";
		gameObject.transform.parent = trans;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.AddComponent<AnimationEventListener>();
		return gameObject;
	}

	// Token: 0x060018EA RID: 6378 RVA: 0x000AB738 File Offset: 0x000A9938
	public void OnSpawn(CharacterModel characterModel, SpawnerLocationComponent parentSpawnerLoc, int spawnAnimationIndex, bool playEffect, CharacterTuningData tuningData)
	{
		if (GameStateManager.Instance.State != eGameState.Dungeon)
		{
			this._viewRPC = null;
		}
		this._characterModel = characterModel;
		TeamManager.Instance.RegisterTeamMember(this);
		if (base.CharacterModel.team == eTeamId.Player)
		{
			base.gameObject.layer = GameEngine.Instance.playerLayer;
		}
		else if (base.CharacterModel.team == eTeamId.NonInteractable)
		{
			base.gameObject.layer = GameEngine.Instance.nonInteractableLayer;
		}
		else
		{
			base.gameObject.layer = GameEngine.Instance.enemyLayer;
		}
		this._parentSpawnerLoc = parentSpawnerLoc;
		base.Seed = tuningData.Seed;
		base.StartCoroutine(base.RefreshSeedCoroutine());
		this._isReadyToSearch = false;
		base.SkinnedRigPrefab = EnemyController.SetUpSkeleton(characterModel, base.transform, this);
		NPCAnimationSwapSystem component = base.SkinnedRigPrefab.GetComponent<NPCAnimationSwapSystem>();
		if (characterModel.requiresAnimationSwapSystem && null == component)
		{
			base.SkinnedRigPrefab.AddComponent<NPCAnimationSwapSystem>();
		}
		else if (!characterModel.requiresAnimationSwapSystem && null != component)
		{
			UnityEngine.Object.Destroy(component);
		}
		if (characterModel.resourceDirectory == eResourceDirectory.Enemies && GameStateManager.Instance.State != eGameState.Overworld)
		{
			this.SetupMaterials();
		}
		if (this._combatController != null)
		{
			int attackLayerMask = 1 << LayerMask.NameToLayer("Player");
			this._combatController.Initialize(base.SkinnedRigPrefab.transform, this._characterModel, attackLayerMask);
		}
		if (this._rewardsComponent != null)
		{
			this._rewardsComponent.Initialize(this._characterModel);
		}
		if (this._statsComponent != null)
		{
			this._statsComponent.Level = GameStateManager.Instance.GetDungeonLevel();
		}
		if (this._characterComponent != null)
		{
			this._characterComponent.OnSpawn(characterModel, base.SkinnedRigPrefab, spawnAnimationIndex, playEffect, tuningData, true);
		}
		if (this._statsComponent != null)
		{
			base.InitializeSize();
		}
		if (this._abilityComponent != null)
		{
			this._abilityComponent.Initialize(this._characterModel);
			this._abilityComponent.LoadAndCreateAbilities();
		}
		this.SetUpAnimationOverrideSystem(base.SkinnedRigPrefab, this._characterModel, this._statsComponent);
		if (this._behaviorTree != null)
		{
			this._behaviorTree.ExternalBehavior = characterModel.AIBehaviorTree;
			if (characterModel.AIBehaviorTree == null && !characterModel.isNPC)
			{
				DebugSystem.LogWarning("EnemyController :: No assigned behavior tree for : " + characterModel.name + ", will do nothing.");
			}
		}
		if (this._fsm != null)
		{
			this._fsm.Reset();
			this._fsm.SetFsmTemplate(characterModel.AITrigger);
		}
		if (this._behaviorTree != null || this._fsm != null)
		{
			this.SetAIAwake(false);
		}
		this._bestTarget = null;
		if (this._characterComponent != null)
		{
			if (this._characterModel.team == eTeamId.Interactable)
			{
				this._characterComponent.UseAdvancedLocomotionAnimation = true;
			}
			else
			{
				this._characterComponent.UseAdvancedLocomotionAnimation = false;
			}
		}
		if (this._characterModel.showName)
		{
			if (base.nameUI == null)
			{
				base.nameUI = (GameObject)ObjectManager.instance.GetNext("UIPrefabs/GlobalUI_Elements/UI_ObjectText", Vector3.zero, Quaternion.identity, string.Empty);
				base.nameUI.transform.parent = base.transform;
			}
			string text = StringUtils.GetLocalized(characterModel.displayNamesLevelSpecific.GetCurrent().displayName);
			if (!string.IsNullOrEmpty(characterModel.titleId))
			{
				string localized = StringUtils.GetLocalized(characterModel.titleId);
				string token = "#NPC_NAME#";
				TitleData titleData = new TitleData(characterModel.titleId, localized, token, null, null);
				text = UIUtils.GetFormattedTitle(titleData, text, characterModel.nameColor, characterModel.nameColor, true);
			}
			base.nameUI.GetComponent<UIObjectText>().Init(text, characterModel.nameColor, characterModel.yOffset, false);
		}
		if (this._characterModel.yOffset != 0f)
		{
			Transform hudanchor = base.GetHUDAnchor();
			hudanchor.localPosition += new Vector3(0f, this._characterModel.yOffset, 0f);
			hudanchor.localPosition *= this._characterModel.sizeScale;
		}
		if (Dialogue.GetActiveInteraction() != null)
		{
			this.SetDialogueAIState(DialogueEvent.EventType.start);
		}
	}

	// Token: 0x060018EB RID: 6379 RVA: 0x000ABBDC File Offset: 0x000A9DDC
	public void setDynamicNameUI(string newName)
	{
		if (base.nameUI != null)
		{
			string text = newName;
			if (!string.IsNullOrEmpty(base.CharacterModel.titleId))
			{
				string localized = StringUtils.GetLocalized(base.CharacterModel.titleId);
				string token = "#NPC_NAME#";
				TitleData titleData = new TitleData(base.CharacterModel.titleId, localized, token, null, null);
				text = UIUtils.GetFormattedTitle(titleData, text, base.CharacterModel.nameColor, base.CharacterModel.nameColor, true);
			}
			base.nameUI.GetComponent<UIObjectText>().SetLiteralText(text);
		}
	}

	// Token: 0x060018EC RID: 6380 RVA: 0x000ABC70 File Offset: 0x000A9E70
	private void OnSpawnAnimationEnded(SpawnEndedEvent e)
	{
		if (base.gameObject != null && base.gameObject.activeSelf && e.instigator == base.gameObject)
		{
			base.StartCoroutine(this.MoveToNavmesh());
		}
	}

	// Token: 0x060018ED RID: 6381 RVA: 0x000ABCC4 File Offset: 0x000A9EC4
	private IEnumerator MoveToNavmesh()
	{
		float timeElapsed = 0f;
		if (this._parentSpawnerLoc != null && this._parentSpawnerLoc.SpawnerLocationWaypoints[0] != null && !AStarPathfindingUtils.IsPointOnNavMeshOptimized(base.transform.position, null))
		{
			this.MoveToPosition(new Vector3?(this._parentSpawnerLoc.SpawnerLocationWaypoints[0].transform.position), true, false);
			LocomotionComponentAPP locomotion = (LocomotionComponentAPP)this._characterComponent.LocomotionComponent;
			while (!locomotion.HasWalkedOnNavmesh)
			{
				if (!this.ControlledByCinematic)
				{
					if (!locomotion.IsMoving())
					{
						this.StopLocomotion();
						if (this._parentSpawnerLoc != null)
						{
							this.MoveToPosition(new Vector3?(this._parentSpawnerLoc.SpawnerLocationWaypoints[0].transform.position), true, false);
						}
					}
					if (locomotion.CurrentSpeed <= 0.1f)
					{
						timeElapsed += UnityEngine.Time.deltaTime;
						if (timeElapsed >= 3f)
						{
							break;
						}
					}
				}
				yield return null;
			}
		}
		this.SetAIAwake(true);
		yield break;
	}

	// Token: 0x060018EE RID: 6382 RVA: 0x000ABCE0 File Offset: 0x000A9EE0
	public void MoveToPosition(Vector3? position, bool shouldIssueCommand = true, bool forceIssueCommand = false)
	{
		this._targetingComponent.SetMovementTarget(position, shouldIssueCommand, forceIssueCommand);
	}

	// Token: 0x060018EF RID: 6383 RVA: 0x000ABCF0 File Offset: 0x000A9EF0
	public void SetAttackTarget(GameObject target, bool shouldIssueCommand = true)
	{
		this._targetingComponent.SetAttackTarget(target, shouldIssueCommand);
	}

	// Token: 0x060018F0 RID: 6384 RVA: 0x000ABD00 File Offset: 0x000A9F00
	public void StopAttack()
	{
		this.ReleaseSlot();
		this.SetAttackTarget(null, true);
		this.StopLocomotion();
		this.SetBestTarget(null);
		if (this.IsLocallyOwned)
		{
			this.ClearThreatListRPC();
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("ClearThreatListRPC", RPCMode.Others, new object[0]);
			}
		}
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x000ABD64 File Offset: 0x000A9F64
	private void SetUpAnimationOverrideSystem(GameObject skinnedRigPrefab, CharacterModel charModel, StatsComponent statsComponent)
	{
		if (skinnedRigPrefab == null)
		{
			DebugSystem.LogWarning("SkinnedRigPrefab on {0} is Null!", new object[]
			{
				base.gameObject.name
			});
			return;
		}
		Animator component = skinnedRigPrefab.GetComponent<Animator>();
		if (component != null)
		{
			AnimatorOverrideController animatorOverrideController = new AnimatorOverrideController();
			AnimatorOverrideController animatorOverrideController2 = component.runtimeAnimatorController as AnimatorOverrideController;
			if (animatorOverrideController2 != null)
			{
				animatorOverrideController.runtimeAnimatorController = animatorOverrideController2.runtimeAnimatorController;
				animatorOverrideController.clips = animatorOverrideController2.clips;
				animatorOverrideController.name = animatorOverrideController2.name + "(clone)";
				if (animatorOverrideController != null && GameStateManager.Instance.State != eGameState.Overworld)
				{
					AnimationSwapUtils.SetAutoAttackAnimations(component, animatorOverrideController, charModel.autoAttack, charModel.gender);
					List<AbilityModel> abilities = charModel.abilities.GetForLevel(statsComponent.Level).abilities;
					for (int i = 0; i < abilities.Count; i++)
					{
						AnimationSwapUtils.SetAbilityAnimations(component, animatorOverrideController, abilities[i], charModel.abilities.GetForLevel(statsComponent.Level).monsterGender, charModel.abilities.GetForLevel(statsComponent.Level).monsterWeaponType);
					}
					component.runtimeAnimatorController = animatorOverrideController;
					AnimationController animController = this._characterComponent.GetStateHandler<CharacterStateHandler>().AnimController;
					if (animController.HasAnimator())
					{
						AnimationSwapUtils.SetDeathAnimations(animController, animatorOverrideController);
					}
				}
			}
			else
			{
				DebugSystem.LogWarning("[EnemyController] Enemy " + skinnedRigPrefab.gameObject.name + " has no Animator. Animations will likely not work as expected");
			}
		}
		else
		{
			DebugSystem.LogWarning("[EnemyController] Enemy " + skinnedRigPrefab.gameObject.name + " has been spawned without an Animator Override Controller. Abilities and Attack Animations will likely not work as expected");
		}
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x000ABF0C File Offset: 0x000AA10C
	public void RequestSlot(GameObject target)
	{
		if (target != null)
		{
			AttackSlotComponent attackSlotComponent = target.FusionGetComponent<AttackSlotComponent>();
			if (attackSlotComponent != null)
			{
				if (this._previouslyRequestedSlot != null)
				{
					if (!(this._previouslyRequestedSlot != attackSlotComponent))
					{
						return;
					}
					this.ReleaseSlot();
				}
				attackSlotComponent.RequestSlot(this);
				this._previouslyRequestedSlot = attackSlotComponent;
				this._previouslyRequestedSlot.gameObject.FusionGetComponent<BaseStatsComponent>().onDeath += this.OnDeath;
			}
		}
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x000ABF98 File Offset: 0x000AA198
	public void ReleaseSlot()
	{
		if (this._previouslyRequestedSlot != null)
		{
			this._previouslyRequestedSlot.gameObject.FusionGetComponent<BaseStatsComponent>().onDeath -= this.OnDeath;
			this._previouslyRequestedSlot.ReleaseSlot(this);
			this._previouslyRequestedSlot = null;
		}
	}

	// Token: 0x060018F4 RID: 6388 RVA: 0x000ABFEC File Offset: 0x000AA1EC
	public bool HasSlot()
	{
		return this._previouslyRequestedSlot != null && this._previouslyRequestedSlot.GetSlotForController(this) != null;
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x000AC020 File Offset: 0x000AA220
	public bool IsInRangeOfSlot(GameObject target, float range = 1f)
	{
		Vector3? currentSlotPosition = this.GetCurrentSlotPosition(target);
		return currentSlotPosition != null && (base.transform.position - currentSlotPosition.Value).sqrMagnitude < range;
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x000AC06C File Offset: 0x000AA26C
	public Vector3? GetCurrentSlotPosition(GameObject target)
	{
		return (!this.HasSlot()) ? null : new Vector3?(this._previouslyRequestedSlot.GetSlotForController(this).GetTargetSlotPosition(target));
	}

	// Token: 0x060018F7 RID: 6391 RVA: 0x000AC0AC File Offset: 0x000AA2AC
	public bool HasSlotForTarget(GameObject target)
	{
		return this._previouslyRequestedSlot != null && this._previouslyRequestedSlot.gameObject == target && this._previouslyRequestedSlot.GetSlotForController(this) != null;
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x000AC0F8 File Offset: 0x000AA2F8
	public bool HasRequestedSlot()
	{
		return this._previouslyRequestedSlot != null;
	}

	// Token: 0x060018F9 RID: 6393 RVA: 0x000AC108 File Offset: 0x000AA308
	public bool HasRequestedSlotForTarget(GameObject target)
	{
		return this._previouslyRequestedSlot != null && this._previouslyRequestedSlot.gameObject == target;
	}

	// Token: 0x060018FA RID: 6394 RVA: 0x000AC130 File Offset: 0x000AA330
	public void ChaseTarget()
	{
		this.SetAttackTarget(base.Targeting.AttackTarget, true);
	}

	// Token: 0x060018FB RID: 6395 RVA: 0x000AC144 File Offset: 0x000AA344
	public void DodgeToPosition(Vector3 position, eCharacterStateCommand dodgeAnim)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		this.DodgeToPositionFromRPC(position, (int)dodgeAnim);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("DodgeToPositionFromRPC", RPCMode.Others, new object[]
			{
				position,
				(int)dodgeAnim
			});
		}
	}

	// Token: 0x060018FC RID: 6396 RVA: 0x000AC1AC File Offset: 0x000AA3AC
	[FusionRPC]
	private void DodgeToPositionFromRPC(Vector3 position, int dodgeAnim)
	{
		if (base.CharacterComponent != null)
		{
			base.CharacterComponent.Dodge(position, (eCharacterStateCommand)dodgeAnim);
		}
	}

	// Token: 0x060018FD RID: 6397 RVA: 0x000AC1D8 File Offset: 0x000AA3D8
	public void AttackOurTarget()
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		if (base.CharacterComponent.State == eCharacterState.AttackTarget)
		{
			return;
		}
		this.AttackOurTargetFromRPC();
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("AttackOurTargetFromRPC", RPCMode.Others, new object[0]);
		}
	}

	// Token: 0x060018FE RID: 6398 RVA: 0x000AC23C File Offset: 0x000AA43C
	[FusionRPC]
	private void AttackOurTargetFromRPC()
	{
		this.SetCharacterState(eCharacterState.AttackTarget);
	}

	// Token: 0x060018FF RID: 6399 RVA: 0x000AC248 File Offset: 0x000AA448
	public void IdleCharacter()
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		if (base.CharacterComponent.State == eCharacterState.Idle)
		{
			return;
		}
		this.GoToIdleFromRPC();
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("GoToIdleFromRPC", RPCMode.Others, new object[0]);
		}
	}

	// Token: 0x06001900 RID: 6400 RVA: 0x000AC2AC File Offset: 0x000AA4AC
	[FusionRPC]
	private void GoToIdleFromRPC()
	{
		this.SetCharacterState(eCharacterState.Idle);
	}

	// Token: 0x06001901 RID: 6401 RVA: 0x000AC2B8 File Offset: 0x000AA4B8
	public void StopLocomotion()
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		this._targetingComponent.SetMovementTarget(null, true, false);
	}

	// Token: 0x06001902 RID: 6402 RVA: 0x000AC2F4 File Offset: 0x000AA4F4
	public void SetCharacterState(eCharacterState state)
	{
		this._characterComponent.State = state;
	}

	// Token: 0x06001903 RID: 6403 RVA: 0x000AC304 File Offset: 0x000AA504
	private IEnumerator FindBestTarget()
	{
		yield return new WaitForEndOfFrame();
		WaitForSeconds wait = new WaitForSeconds(0.5f);
		this._isReadyToSearch = true;
		while (!(this._statsComponent != null) || this._statsComponent.IsAlive)
		{
			this.PerformTargetSearch();
			yield return wait;
		}
		DebugSystem.LogError("Enemy is still searching for a target while dead.");
		yield break;
		yield break;
	}

	// Token: 0x06001904 RID: 6404 RVA: 0x000AC320 File Offset: 0x000AA520
	public void PerformTargetSearch()
	{
		if (this._conditionComponent == null || this._targetingComponent == null)
		{
			return;
		}
		List<GameObject> targetsWithinDetectionArea = this.GetTargetsWithinDetectionArea();
		for (int i = 0; i < targetsWithinDetectionArea.Count; i++)
		{
			if (!this.IsThreat(targetsWithinDetectionArea[i]))
			{
				this.AddThreat(targetsWithinDetectionArea[i], 0);
			}
		}
		if (this._parentSpawnerLoc != null && base.CharacterModel.team == eTeamId.Enemy)
		{
			this._parentSpawnerLoc.Spawner.ForEachLocation(delegate(SpawnerLocationComponent location)
			{
				location.ForEachSpawnedEnemyController(delegate(EnemyController enemy)
				{
					if (enemy != this && enemy.CharacterModel.team == eTeamId.Enemy && this.IsTargetValid(enemy.Targeting.AttackTarget) && !this.IsThreat(enemy.Targeting.AttackTarget))
					{
						this.AddThreat(enemy.Targeting.AttackTarget, 0);
					}
					return true;
				});
			});
		}
		if (this.CanThink())
		{
			EnemyController.Threat threat = this._bestTarget;
			float num = (this._bestTarget != null) ? ((float)this._bestTarget.threatLevel) : 0f;
			if (this._bestTarget == null || !this.IsThreatValid(this._bestTarget))
			{
				threat = this.FindFirstValidThreat();
			}
			if (this._currentThreatList.Count > 0)
			{
				EnemyController.Threat threat2 = this.FindFirstValidThreat();
				if (threat2 != null && threat2 != this._bestTarget && (float)threat2.threatLevel >= num * 1.3f)
				{
					threat = threat2;
				}
			}
			for (int j = 0; j < this._currentThreatList.Count; j++)
			{
				if (this.IsThreatValid(this._currentThreatList[j]) && (float)this._currentThreatList[j].threatLevel >= num * 1.1f && (this._currentThreatList[j].antagonist.transform.position - base.gameObject.transform.position).sqrMagnitude <= 25f)
				{
					threat = this._currentThreatList[j];
				}
			}
			if (this._conditionComponent.IsTaunted && this._conditionComponent.TauntingGameObject != null && this.IsTargetValid(this._conditionComponent.TauntingGameObject))
			{
				EnemyController.Threat threat3 = this._currentThreatList.Find((EnemyController.Threat match) => match.antagonist == this._conditionComponent.TauntingGameObject);
				if (threat3 == null)
				{
					this.AddThreat(this._conditionComponent.TauntingGameObject, 0);
				}
				threat = threat3;
			}
			GameObject attackTarget = this._targetingComponent.AttackTarget;
			if (threat != this._bestTarget || (this._bestTarget != null && base.Targeting.AttackTarget != this._bestTarget.antagonist))
			{
				this.SetBestTarget((threat != null) ? threat.antagonist : null);
			}
			if (attackTarget != ((threat != null) ? threat.antagonist : null))
			{
				this.SendTargetChangedEvent((threat != null) ? threat.antagonist : null);
			}
		}
	}

	// Token: 0x06001905 RID: 6405 RVA: 0x000AC614 File Offset: 0x000AA814
	public void SetBestTarget(GameObject newBestTarget)
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.SetBestTargetFromRPC(newBestTarget);
			if (this._viewRPC != null)
			{
				if (newBestTarget != null)
				{
					this._viewRPC.RPC("SetBestTargetRPC", RPCMode.Others, new object[]
					{
						newBestTarget.GetComponent<ReplicationView>().viewId
					});
				}
				else
				{
					this._viewRPC.RPC("ClearBestTargetRPC", RPCMode.Others, new object[0]);
				}
			}
		}
	}

	// Token: 0x06001906 RID: 6406 RVA: 0x000AC69C File Offset: 0x000AA89C
	[FusionRPC]
	public void SetBestTargetRPC(ViewId viewId)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			this.SetBestTargetFromRPC(EB.Replication.Manager.GetObjectFromViewId(viewId));
		}
	}

	// Token: 0x06001907 RID: 6407 RVA: 0x000AC6CC File Offset: 0x000AA8CC
	[FusionRPC]
	public void ClearBestTargetRPC()
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			this.SetBestTargetFromRPC(null);
		}
	}

	// Token: 0x06001908 RID: 6408 RVA: 0x000AC6EC File Offset: 0x000AA8EC
	private void SetBestTargetFromRPC(GameObject newBestTarget)
	{
		if (newBestTarget != null)
		{
			this._bestTarget = this._currentThreatList.Find((EnemyController.Threat threat) => threat.antagonist == newBestTarget);
			if (this._bestTarget == null)
			{
				int num = 0;
				if (this._currentThreatList.Count > 0)
				{
					num = this._currentThreatList[this._currentThreatList.Count - 1].threatLevel;
				}
				this.ForceSetThreatLevel(newBestTarget, Mathf.RoundToInt((float)num * 1.4f));
				this._bestTarget = this._currentThreatList[this._currentThreatList.Count - 1];
			}
		}
		else
		{
			this._bestTarget = null;
		}
		this.SetAttackTarget(newBestTarget, false);
	}

	// Token: 0x06001909 RID: 6409 RVA: 0x000AC7C0 File Offset: 0x000AA9C0
	private void SendTargetChangedEvent(GameObject newTarget)
	{
		this._targetChangedEvent.newTarget = newTarget;
		EventManager.instance.Raise(this._targetChangedEvent);
	}

	// Token: 0x0600190A RID: 6410 RVA: 0x000AC7E0 File Offset: 0x000AA9E0
	private bool IsThreatValid(EnemyController.Threat threat)
	{
		return threat != null && threat.antagonist != null && threat.threatStatsComp.IsAlive && !threat.threatConditionComponent.IsStealthy;
	}

	// Token: 0x0600190B RID: 6411 RVA: 0x000AC828 File Offset: 0x000AAA28
	private EnemyController.Threat FindFirstValidThreat()
	{
		if (this._currentThreatList.Count > 0)
		{
			for (int i = this._currentThreatList.Count - 1; i >= 0; i--)
			{
				if (this.IsThreatValid(this._currentThreatList[i]))
				{
					return this._currentThreatList[i];
				}
			}
		}
		return null;
	}

	// Token: 0x0600190C RID: 6412 RVA: 0x000AC88C File Offset: 0x000AAA8C
	private bool IsThreat(GameObject character)
	{
		return this._currentThreatList.Find((EnemyController.Threat threat) => threat.antagonist == character) != null;
	}

	// Token: 0x0600190D RID: 6413 RVA: 0x000AC8C4 File Offset: 0x000AAAC4
	private EnemyController.Threat GetMemorizedThreat(GameObject character)
	{
		return this._threatMemoryList.Find((EnemyController.Threat threat) => threat.antagonist == character);
	}

	// Token: 0x0600190E RID: 6414 RVA: 0x000AC8F8 File Offset: 0x000AAAF8
	private void IncreaseThreat(GameObject character, int amount = 0)
	{
		if (!this.IsLocallyOwned)
		{
			return;
		}
		EnemyController.Threat threat2 = this._currentThreatList.Find((EnemyController.Threat threat) => threat != null && threat.antagonist == character);
		if (threat2 == null)
		{
			threat2 = this.ForceAddThreat(character);
		}
		int num = threat2.threatLevel + amount;
		this.ForceSetThreatLevel(threat2, num);
		if (this._viewRPC != null && character != null)
		{
			ReplicationView component = character.GetComponent<ReplicationView>();
			if (component != null)
			{
				this._viewRPC.RPC("SetThreatLevelRPC", RPCMode.Others, new object[]
				{
					component.viewId,
					num
				});
			}
		}
	}

	// Token: 0x0600190F RID: 6415 RVA: 0x000AC9C4 File Offset: 0x000AABC4
	private void AddThreat(GameObject threat, int startingAmount = 0)
	{
		if (!this.IsLocallyOwned || threat == null)
		{
			return;
		}
		this.ForceSetThreatLevel(this.ForceAddThreat(threat), startingAmount);
		this._viewRPC.RPC("SetThreatLevelRPC", RPCMode.Others, new object[]
		{
			threat.GetComponent<ReplicationView>().viewId,
			startingAmount
		});
	}

	// Token: 0x06001910 RID: 6416 RVA: 0x000ACA2C File Offset: 0x000AAC2C
	[FusionRPC]
	public void SetThreatLevelRPC(ViewId threatID, int threatLevel)
	{
		GameObject objectFromViewId = EB.Replication.Manager.GetObjectFromViewId(threatID);
		if (objectFromViewId != null)
		{
			this.ForceSetThreatLevel(objectFromViewId, threatLevel);
		}
	}

	// Token: 0x06001911 RID: 6417 RVA: 0x000ACA54 File Offset: 0x000AAC54
	private void ForceSetThreatLevel(GameObject character, int threatLevel)
	{
		EnemyController.Threat threat2 = this._currentThreatList.Find((EnemyController.Threat threat) => threat.antagonist == character);
		if (threat2 == null)
		{
			threat2 = this.ForceAddThreat(character);
		}
		this.ForceSetThreatLevel(threat2, threatLevel);
	}

	// Token: 0x06001912 RID: 6418 RVA: 0x000ACAA4 File Offset: 0x000AACA4
	private EnemyController.Threat ForceAddThreat(GameObject threat)
	{
		EnemyController.Threat charThreat = this.GetMemorizedThreat(threat);
		int value = 0;
		if (charThreat == null)
		{
			charThreat = new EnemyController.Threat(threat);
		}
		else
		{
			value = this._currentThreatList.FindIndex((EnemyController.Threat firstHigherThreat) => firstHigherThreat.threatLevel > charThreat.threatLevel);
			this._threatMemoryList.Remove(charThreat);
		}
		this._currentThreatList.Insert(Mathf.Clamp(value, 0, Mathf.Abs(value)), charThreat);
		return charThreat;
	}

	// Token: 0x06001913 RID: 6419 RVA: 0x000ACB30 File Offset: 0x000AAD30
	private void ForceSetThreatLevel(EnemyController.Threat threat, int threatLevel)
	{
		if (threat == null)
		{
			return;
		}
		threat.threatLevel = threatLevel;
		this._currentThreatList.Sort((EnemyController.Threat threat1, EnemyController.Threat threat2) => threat1.threatLevel - threat2.threatLevel);
	}

	// Token: 0x06001914 RID: 6420 RVA: 0x000ACB74 File Offset: 0x000AAD74
	[FusionRPC]
	public void ClearThreatListRPC()
	{
		for (int i = 0; i < this._currentThreatList.Count; i++)
		{
			this._threatMemoryList.Add(this._currentThreatList[i]);
		}
		this._currentThreatList.Clear();
	}

	// Token: 0x06001915 RID: 6421 RVA: 0x000ACBC0 File Offset: 0x000AADC0
	private void OnHealEffect(HealEffectEvent e)
	{
		Controller controller = e.healer.FusionGetComponent<Controller>();
		if (controller == null || base.IsAlly(controller.CharacterModel.team) || e.healer == e.target)
		{
			return;
		}
		float num = 0f;
		if (this._bestTarget != null && e.target == this._bestTarget.antagonist)
		{
			num = 1f;
		}
		else if (e.target.FusionGetComponent<Controller>().CharacterModel.team == eTeamId.Player)
		{
			num = 0.2f;
		}
		this.IncreaseThreat(e.healer, Mathf.RoundToInt(e.amount * num));
	}

	// Token: 0x06001916 RID: 6422 RVA: 0x000ACC84 File Offset: 0x000AAE84
	private void OnBuffEffect(BuffEffectEvent e)
	{
		if (e.buffer == null || e.buffed == null || base.IsAlly(e.buffer.FusionGetComponent<Controller>().CharacterModel.team) || this.IsThreat(e.buffer))
		{
			return;
		}
		if (this.IsThreat(e.buffed) && (e.buffType == EffectBuff.eEditorBuffType.Strengthen || e.buffType == EffectBuff.eEditorBuffType.Haste || e.buffType == EffectBuff.eEditorBuffType.Armor || e.buffType == EffectBuff.eEditorBuffType.Obscured))
		{
			this.AddThreat(e.buffer, 0);
		}
		else if (e.buffed == base.gameObject && (e.buffType == EffectBuff.eEditorBuffType.Chilled || e.buffType == EffectBuff.eEditorBuffType.Slow || e.buffType == EffectBuff.eEditorBuffType.Imperil || e.buffType == EffectBuff.eEditorBuffType.Weaken || e.buffType == EffectBuff.eEditorBuffType.Marked))
		{
			this.AddThreat(e.buffer, 0);
		}
	}

	// Token: 0x06001917 RID: 6423 RVA: 0x000ACD98 File Offset: 0x000AAF98
	private void OnDamage(OnDamageEvent e)
	{
		if (e.attacker == null || e.target != base.gameObject || e.attacker.FusionGetComponent<Controller>() == null || base.IsAlly(e.attacker.FusionGetComponent<Controller>().CharacterModel.team))
		{
			return;
		}
		if (base.Targeting.AttackTarget == null)
		{
			this.SetTargetSearchPaused(false);
			List<GameObject> list = this.FindAllFriendsInRadius(25f, false);
			for (int i = 0; i < list.Count; i++)
			{
				EnemyController enemyController = list[i].FusionGetComponent<EnemyController>();
				if (enemyController != null && enemyController.Targeting.AttackTarget == null)
				{
					enemyController.SetTargetSearchPaused(false);
				}
			}
		}
		this.IncreaseThreat(e.attacker, Mathf.RoundToInt(e.damageAmount * 1f));
	}

	// Token: 0x06001918 RID: 6424 RVA: 0x000ACE98 File Offset: 0x000AB098
	private void OnGlobalDeath(OnDeathEvent e)
	{
		if (e.target == null || e.target == base.gameObject)
		{
			return;
		}
		EnemyController.Threat threat = this._currentThreatList.Find((EnemyController.Threat match) => match.antagonist == e.target);
		if (threat == null)
		{
			return;
		}
		this._currentThreatList.Remove(threat);
		if (e.target == this._targetingComponent.AttackTarget)
		{
			this.SetAttackTarget(null, true);
			this.SendTargetChangedEvent(null);
			if (this._bestTarget != null && e.target == this._bestTarget.antagonist)
			{
				this.SetBestTarget(null);
			}
		}
	}

	// Token: 0x06001919 RID: 6425 RVA: 0x000ACF74 File Offset: 0x000AB174
	private GameObject GetNearestTargetWithinDetectionArea()
	{
		GameObject gameObject = null;
		float num = float.PositiveInfinity;
		GameObject gameObject2 = null;
		float num2 = float.PositiveInfinity;
		float num3 = this._characterModel.detectionArea * this._characterModel.detectionArea;
		List<Controller> teamMembers = TeamManager.Instance.GetTeamMembers((base.CharacterModel.team != eTeamId.Player) ? eTeamId.Player : eTeamId.Enemy);
		for (int i = 0; i < teamMembers.Count; i++)
		{
			Controller controller = teamMembers[i];
			if (this.IsTargetValid(controller.gameObject))
			{
				float sqrMagnitude = (base.transform.position - controller.transform.position).sqrMagnitude;
				if (sqrMagnitude <= num3)
				{
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						gameObject = controller.gameObject;
					}
					bool flag = true;
					if (flag && controller.FusionGetComponent<AttackSlotComponent>().BiggestOpeningSize >= base.SlotSize && sqrMagnitude < num2)
					{
						num2 = sqrMagnitude;
						gameObject2 = controller.gameObject;
					}
				}
			}
		}
		return gameObject2 ?? gameObject;
	}

	// Token: 0x0600191A RID: 6426 RVA: 0x000AD088 File Offset: 0x000AB288
	private List<GameObject> GetTargetsWithinDetectionArea()
	{
		List<GameObject> list = new List<GameObject>();
		float num = this._characterModel.detectionArea * this._characterModel.detectionArea;
		List<Controller> teamMembers = TeamManager.Instance.GetTeamMembers((base.CharacterModel.team != eTeamId.Player) ? eTeamId.Player : eTeamId.Enemy);
		for (int i = 0; i < teamMembers.Count; i++)
		{
			Controller controller = teamMembers[i];
			if (this.IsTargetValid(controller.gameObject) && (controller.gameObject.transform.position - base.transform.position).sqrMagnitude <= num)
			{
				list.Add(controller.gameObject);
			}
		}
		return list;
	}

	// Token: 0x0600191B RID: 6427 RVA: 0x000AD148 File Offset: 0x000AB348
	public bool IsTargetValid(GameObject target)
	{
		if (target == null)
		{
			return false;
		}
		BaseStatsComponent baseStatsComponent = target.FusionGetComponent<BaseStatsComponent>();
		return baseStatsComponent != null && baseStatsComponent.IsAlive;
	}

	// Token: 0x0600191C RID: 6428 RVA: 0x000AD180 File Offset: 0x000AB380
	private void OnCinematicEvent(CinematicEvent e)
	{
		if (!e.GetSwitches().IsNormalNPCBehaviourAllowed())
		{
			this.SetAIAwake(e.GetCinematicEventType() == CinematicEvent.CinematicEventType.ending);
		}
	}

	// Token: 0x0600191D RID: 6429 RVA: 0x000AD1AC File Offset: 0x000AB3AC
	private void SetAIAwake(bool isAwake)
	{
		if (isAwake)
		{
			if (this._isAITemporarilyDisabled)
			{
				return;
			}
			if (this._statsComponent.IsAlive)
			{
				if (this._behaviorTree != null && !this._behaviorTree.enabled)
				{
					this._behaviorTree.StartWhenEnabled = true;
					this._behaviorTree.enabled = true;
				}
				if (this._fsm != null && !this._fsm.enabled)
				{
					this._fsm.enabled = true;
					this._fsm.Fsm.Start();
				}
				if ((this._behaviorTree != null && this._behaviorTree.enabled) || (this._fsm != null && this._fsm.enabled))
				{
					base.StartCoroutine("FindBestTarget");
				}
				if (this.onAiStarted != null)
				{
					this.onAiStarted(this);
				}
			}
		}
		else
		{
			if (this._behaviorTree != null && this._behaviorTree.enabled)
			{
				this._behaviorTree.enabled = false;
			}
			if (this._fsm != null && this._fsm.enabled)
			{
				this._fsm.Fsm.Stop();
				this._fsm.enabled = false;
			}
			if ((this._behaviorTree != null && !this._behaviorTree.enabled) || (this._fsm != null && !this._fsm.enabled))
			{
				base.StopCoroutine("FindBestTarget");
			}
		}
	}

	// Token: 0x0600191E RID: 6430 RVA: 0x000AD374 File Offset: 0x000AB574
	private void GenerateRuntimeNPC(GameObject theRig)
	{
		if (theRig == null)
		{
			return;
		}
		NPCEquipmentSwap npcequipmentSwap = theRig.GetComponent<NPCEquipmentSwap>();
		if (npcequipmentSwap == null)
		{
			npcequipmentSwap = theRig.AddComponent<NPCEquipmentSwap>();
		}
		eGender gender = this._characterModel.gender;
		List<EquipmentModel> npcEquipmentPrefabRefs = this._characterModel.npcEquipmentPrefabRefs;
		List<GameObject> list = new List<GameObject>();
		this.SetUpAnimationOverrideSystem(theRig, this._characterModel, this._statsComponent);
		foreach (EquipmentModel equipmentModel in npcEquipmentPrefabRefs)
		{
			if (equipmentModel.IsWeapon)
			{
				GameObject rightHandPrefab = equipmentModel.RightHandPrefab;
				if (rightHandPrefab != null)
				{
					Transform rightHand = npcequipmentSwap.rightHand;
					if (rightHand != null)
					{
						List<GameObject> list2 = new List<GameObject>();
						foreach (object obj in rightHand)
						{
							Transform transform = (Transform)obj;
							list2.Add(transform.gameObject);
						}
						list2.ForEach(delegate(GameObject child)
						{
							UnityEngine.Object.Destroy(child);
						});
						GameObject gameObject = UnityEngine.Object.Instantiate(rightHandPrefab, rightHand.position, Quaternion.identity) as GameObject;
						gameObject.transform.parent = rightHand;
					}
					else
					{
						DebugSystem.LogWarning("Right Handed Weapon found but Right Hand Bone was not set in " + theRig.name);
					}
				}
				GameObject leftHandPrefab = equipmentModel.LeftHandPrefab;
				if (leftHandPrefab != null)
				{
					Transform leftHand = npcequipmentSwap.leftHand;
					if (leftHand != null)
					{
						List<GameObject> list3 = new List<GameObject>();
						foreach (object obj2 in leftHand)
						{
							Transform transform2 = (Transform)obj2;
							list3.Add(transform2.gameObject);
						}
						list3.ForEach(delegate(GameObject child)
						{
							UnityEngine.Object.Destroy(child);
						});
						GameObject gameObject2 = UnityEngine.Object.Instantiate(leftHandPrefab, leftHand.position, Quaternion.identity) as GameObject;
						gameObject2.transform.parent = leftHand;
					}
					else
					{
						DebugSystem.LogWarning("Left Handed Weapon found but Left Hand Bone was not set in " + theRig.name);
					}
				}
			}
			else
			{
				string text = equipmentModel.equipmentName.Split(new char[]
				{
					'_'
				})[1];
				string value = "Non-Existent Part";
				if (text.Equals("Torso"))
				{
					text = "Chest";
				}
				else if (text.Equals("Helm"))
				{
					value = "Hair";
				}
				else if (text.Equals("Hair"))
				{
					value = "Helm";
				}
				int childCount = theRig.transform.childCount;
				for (int i = childCount - 1; i > 0; i--)
				{
					Transform child4 = theRig.transform.GetChild(i);
					if (child4.GetComponent<SkinnedMeshRenderer>() != null && (child4.name.Contains(text) || child4.name.Contains(value)))
					{
						child4.gameObject.SetActive(false);
						UnityEngine.Object.Destroy(child4.gameObject);
						break;
					}
				}
				GameObject prefabForGender = equipmentModel.GetPrefabForGender(gender);
				if (prefabForGender != null)
				{
					GameObject gameObject3 = UnityEngine.Object.Instantiate(prefabForGender, theRig.transform.position, Quaternion.identity) as GameObject;
					childCount = gameObject3.transform.childCount;
					for (int j = childCount - 1; j > 0; j--)
					{
						Transform child2 = gameObject3.transform.GetChild(j);
						child2.parent = theRig.transform;
					}
					UnityEngine.Object.Destroy(gameObject3);
				}
			}
		}
		DyeModel skinDye = this._characterModel.skinDye;
		DyeModel armorDye = this._characterModel.armorDye;
		DyeModel hairDye = this._characterModel.hairDye;
		if (skinDye != null)
		{
			npcequipmentSwap.SkinDye = skinDye;
		}
		if (armorDye != null)
		{
			npcequipmentSwap.ArmorDye = armorDye;
		}
		if (hairDye != null)
		{
			npcequipmentSwap.HairDye = hairDye;
		}
		int childCount2 = theRig.transform.childCount;
		for (int k = 0; k < childCount2; k++)
		{
			Transform child3 = theRig.transform.GetChild(k);
			GameObject gameObject4 = child3.gameObject;
			if (child3.GetComponent<SkinnedMeshRenderer>() != null && gameObject4.activeSelf)
			{
				list.Add(child3.gameObject);
			}
		}
		npcequipmentSwap.equipmentPieces = list.ToArray();
		npcequipmentSwap.Initialize();
	}

	// Token: 0x0600191F RID: 6431 RVA: 0x000AD878 File Offset: 0x000ABA78
	private void OnDeath(GameObject gameObject, GameObject killer, bool isForcedKill)
	{
		if (gameObject == base.gameObject)
		{
			if (base.nameUI != null)
			{
				UnityEngine.Object.Destroy(base.nameUI);
			}
			this._currentThreatList.Clear();
			this._targetingComponent.SetAttackTarget(null, true);
			if (!isForcedKill)
			{
				this.SetAIAwake(false);
				base.StartCoroutine(this.DeathCoroutine(killer));
			}
			else
			{
				if (this.onDestroy != null)
				{
					this.onDestroy(this);
				}
				this.Destroy();
			}
		}
		else if (this._previouslyRequestedSlot != null && gameObject == this._previouslyRequestedSlot.gameObject)
		{
			this.ReleaseSlot();
		}
	}

	// Token: 0x06001920 RID: 6432 RVA: 0x000AD93C File Offset: 0x000ABB3C
	private IEnumerator DeathCoroutine(GameObject killer)
	{
		bool enemiesSpawnedFromDeath = false;
		EffectModel deathEffect = this._characterModel.onDeathEffects.GetCurrent().effect;
		if (deathEffect != null)
		{
			List<EffectModel> deathEffects = deathEffect.GetAllChildEffects();
			for (int i = 0; i < deathEffects.Count; i++)
			{
				if (deathEffects[i].GetType() == typeof(EffectEnemyTransformModel) || deathEffects[i].GetType() == typeof(EffectSpawn))
				{
					enemiesSpawnedFromDeath = true;
				}
			}
		}
		if (this.onDestroy != null && !enemiesSpawnedFromDeath)
		{
			this.onDestroy(this);
		}
		RVOController rvoController = base.gameObject.FusionGetComponent<RVOController>();
		if (null != rvoController)
		{
			rvoController.RemoveAgentFromSimulation();
		}
		if (this._characterModel.playDeathAnim)
		{
			AnimationController animController = this._characterComponent.GetStateHandler<CharacterStateHandler>().AnimController;
			if (animController.HasAnimator())
			{
				while (!animController.IsInCharacterState(new eCharacterAnimationState[]
				{
					eCharacterAnimationState.Death
				}))
				{
					yield return null;
				}
				while (!animController.HasAnimationFinished(0))
				{
					yield return null;
				}
			}
		}
		if (!this._characterModel.doNotDestroyOnDeath)
		{
			if (!this._characterModel.fadeImmediatelyOnDeath)
			{
				yield return new WaitForSeconds((float)global::PerformanceManager.Instance.GetEnemyFadeTime());
			}
			if (this._characterModel.playFadeOnDeath && this._renderers != null && this._deathMaterials != null)
			{
				for (int j = 0; j < this._renderers.Length; j++)
				{
					if (this._renderers[j] != null && this._deathMaterials[j] != null)
					{
						this._renderers[j].material = this._deathMaterials[j];
					}
					else
					{
						DebugSystem.LogWarning("Death Material on {0} is NULL.", new object[]
						{
							this._renderers[j].gameObject.name
						});
					}
				}
				if (this.shadow)
				{
					this._shadowMaterial = this.shadow.GetComponent<Renderer>().material;
				}
				this._fadeTime = 0f;
				while (this._fadeTime < this.fadeLength)
				{
					this._fadeTime += UnityEngine.Time.deltaTime;
					for (int k = 0; k < this._deathMaterials.Length; k++)
					{
						this._deathMaterials[k].SetFloat("_ClipFactor", this._fadeTime);
					}
					if (this._shadowMaterial != null)
					{
						this._shadowMaterial.SetFloat("_ClipFactor", this._fadeTime);
					}
					yield return null;
				}
			}
			this.Destroy();
			if (this.onDestroy != null && enemiesSpawnedFromDeath)
			{
				this.onDestroy(this);
			}
		}
		yield break;
	}

	// Token: 0x06001921 RID: 6433 RVA: 0x000AD958 File Offset: 0x000ABB58
	private void SetupMaterials()
	{
		if (base.SkinnedRigPrefab == null)
		{
			DebugSystem.LogError("SkinnedMeshRenderer on {0} is Null!", new object[]
			{
				base.gameObject.name
			});
			return;
		}
		Renderer[] componentsInChildren = base.SkinnedRigPrefab.GetComponentsInChildren<Renderer>();
		if (componentsInChildren != null && componentsInChildren.Length > 0)
		{
			List<Renderer> list = new List<Renderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].GetType() == typeof(SkinnedMeshRenderer) || componentsInChildren[i].GetType() == typeof(MeshRenderer))
				{
					list.Add(componentsInChildren[i]);
				}
			}
			this._renderers = list.ToArray();
		}
		else
		{
			this._renderers = null;
		}
		if (this._renderers == null || this._renderers.Length < 0)
		{
			DebugSystem.LogWarning("Renders is NULL {0} does not contain Skinned Mesh Renderer or Mesh Renderer.", new object[]
			{
				base.SkinnedRigPrefab.gameObject.name
			});
		}
		else
		{
			this._cachedMaterials = new Material[this._renderers.Length];
			this._deathMaterials = new Material[this._renderers.Length];
			for (int j = 0; j < this._renderers.Length; j++)
			{
				if (this._renderers[j] == null)
				{
					DebugSystem.LogWarning("!Null renderer on {0} is NULL!", new object[]
					{
						base.SkinnedRigPrefab.gameObject.name
					});
				}
				else
				{
					if (this._renderers[j].sharedMaterial == null)
					{
						DebugSystem.LogWarning("Shared Material on {0} is NULL.", new object[]
						{
							this._renderers[j].gameObject.name
						});
					}
					Material material = this._renderers[j].sharedMaterial;
					if (material == null)
					{
						Shader shader = Assets.Load<Shader>("Bundles/CharacterCore/Lambert/Character - Diffuse");
						material = new Material(shader);
						this._renderers[j].sharedMaterial = material;
					}
					this._cachedMaterials[j] = material;
					this._deathMaterials[j] = new Material(this._renderers[j].sharedMaterial);
				}
				if (!this._deathMaterials[j].shader.name.EndsWith("-Alpha"))
				{
					string name = this._deathMaterials[j].shader.name + "-Alpha";
					Shader shader2 = Shader.Find(name);
					if (shader2 != null)
					{
						this._deathMaterials[j].shader = shader2;
						Material material2 = this._deathMaterials[j];
						material2.name += "_Death";
					}
					else
					{
						DebugSystem.LogWarning(string.Format("No -Alpha version of shader {0} was found.", this._renderers[j].sharedMaterial.shader.name), new object[]
						{
							"EnemyController: " + base.GetInstanceID()
						});
					}
				}
				else
				{
					DebugSystem.LogWarning("Material's shader is set to -Alpha version.\nMaterial's shader may not be set correctly in source or not set back to original value from pool." + base.CharacterModel.ModifiedPrefabName, new object[]
					{
						"EnemyController: " + base.GetInstanceID()
					});
				}
			}
		}
	}

	// Token: 0x06001922 RID: 6434 RVA: 0x000ADC7C File Offset: 0x000ABE7C
	private void CleanupMaterials()
	{
		if (this._renderers != null && this._cachedMaterials != null)
		{
			for (int i = 0; i < this._renderers.Length; i++)
			{
				if (this._renderers[i] != null && this._cachedMaterials[i] != null)
				{
					this._renderers[i].sharedMaterial = this._cachedMaterials[i];
				}
				else
				{
					DebugSystem.LogWarning("Couldnot restore original material to {0}", new object[]
					{
						this._renderers[i].gameObject.name
					});
				}
			}
			this._cachedMaterials = null;
		}
		if (this._deathMaterials != null)
		{
			for (int j = 0; j < this._deathMaterials.Length; j++)
			{
				if (this._deathMaterials[j] != null)
				{
					UnityEngine.Object.Destroy(this._deathMaterials[j]);
				}
			}
			this._deathMaterials = null;
		}
		this._renderers = null;
		if (this._shadowMaterial != null && this._fadeTime > 0f)
		{
			this._shadowMaterial.SetFloat("_ClipFactor", 0f);
		}
	}

	// Token: 0x06001923 RID: 6435 RVA: 0x000ADDAC File Offset: 0x000ABFAC
	private void Destroy()
	{
		if (AudioHierarchyHelper.Instance != null)
		{
			for (int i = 0; i < this._characterModel.audioPrefabs.Count; i++)
			{
				AudioHierarchyHelper.Instance.UnloadLevelSounds(this._characterModel.audioPrefabs[i].Value as GameObject);
			}
		}
		this.ReleaseSlot();
		if (this._characterModel.resourceDirectory == eResourceDirectory.Enemies && GameStateManager.Instance.State != eGameState.Overworld)
		{
			this.CleanupMaterials();
		}
		base.SkinnedRigPrefab.transform.parent = null;
		if (this._characterModel.yOffset != 0f)
		{
			Transform hudanchor = base.GetHUDAnchor();
			hudanchor.localPosition /= this._characterModel.sizeScale;
			hudanchor.localPosition -= new Vector3(0f, this._characterModel.yOffset, 0f);
		}
		bool forceDestroy = base.gameObject.GetComponent<InteractableComponent>() != null;
		ObjectManager.instance.DestroyManagedObject(base.gameObject, 0f, forceDestroy);
		ObjectManager.instance.DestroyManagedObject(base.SkinnedRigPrefab, 0f, false);
		base.SkinnedRigPrefab = null;
	}

	// Token: 0x06001924 RID: 6436 RVA: 0x000ADEF8 File Offset: 0x000AC0F8
	public List<GameObject> FindAllFriendsInRadius(float radius, Vector3? aroundTarget, bool returnFirstMatch = false)
	{
		return base.FindFriendsInRadius(GameEngine.Instance.enemyLayer, radius, aroundTarget, returnFirstMatch);
	}

	// Token: 0x06001925 RID: 6437 RVA: 0x000ADF18 File Offset: 0x000AC118
	public GameObject FindFriendInRadius(float radius, bool aroundMovementTarget = false)
	{
		List<GameObject> list = base.FindFriendsInRadius(GameEngine.Instance.enemyLayer, radius, (!aroundMovementTarget || base.Targeting.MovementTarget == null) ? null : new Vector3?(base.Targeting.MovementTarget.Value), true);
		return (list.Count <= 0) ? null : list[0];
	}

	// Token: 0x06001926 RID: 6438 RVA: 0x000ADF98 File Offset: 0x000AC198
	public List<GameObject> FindAllFriendsInRadius(float radius, bool aroundMovementTarget = false)
	{
		return this.FindAllFriendsInRadius(radius, (!aroundMovementTarget || base.Targeting.MovementTarget == null) ? null : new Vector3?(base.Targeting.MovementTarget.Value), false);
	}

	// Token: 0x04001400 RID: 5120
	private const string defaultShader = "Bundles/CharacterCore/Lambert/Character - Diffuse";

	// Token: 0x04001401 RID: 5121
	private const float DamageThreatFactor = 1f;

	// Token: 0x04001402 RID: 5122
	private const float TargetHealingThreatFactor = 1f;

	// Token: 0x04001403 RID: 5123
	private const float NonTargetHealingThreatFactor = 0.2f;

	// Token: 0x04001404 RID: 5124
	private const float MinThreatFactorForTargetChange = 1.3f;

	// Token: 0x04001405 RID: 5125
	private const float MinThreatFactorForMeleeTargetChange = 1.1f;

	// Token: 0x04001406 RID: 5126
	private const float ThreatMeleeSquareRange = 25f;

	// Token: 0x04001407 RID: 5127
	private const int EQUIP_TYPE_NAME_INDEX = 1;

	// Token: 0x04001408 RID: 5128
	public float fadeLength = 1f;

	// Token: 0x04001409 RID: 5129
	private float _fadeTime;

	// Token: 0x0400140A RID: 5130
	private Renderer[] _renderers;

	// Token: 0x0400140B RID: 5131
	private Material[] _deathMaterials;

	// Token: 0x0400140C RID: 5132
	private Material[] _cachedMaterials;

	// Token: 0x0400140D RID: 5133
	private Material _shadowMaterial;

	// Token: 0x0400140E RID: 5134
	private SpawnerLocationComponent _parentSpawnerLoc;

	// Token: 0x0400140F RID: 5135
	private PlayMakerFSM _fsm;

	// Token: 0x04001410 RID: 5136
	private BehaviorTree _behaviorTree;

	// Token: 0x04001411 RID: 5137
	private ConditionComponent _conditionComponent;

	// Token: 0x04001412 RID: 5138
	private AttackSlotComponent _previouslyRequestedSlot;

	// Token: 0x04001413 RID: 5139
	private RewardsComponent _rewardsComponent;

	// Token: 0x04001414 RID: 5140
	private RangedSlot _activeRangedSlot;

	// Token: 0x04001415 RID: 5141
	private bool _isAITemporarilyDisabled;

	// Token: 0x04001416 RID: 5142
	private bool _controlledByCinematic;

	// Token: 0x04001417 RID: 5143
	private EnemyController.Threat _bestTarget;

	// Token: 0x04001418 RID: 5144
	private TargetChangedEvent _targetChangedEvent = new TargetChangedEvent(null, null);

	// Token: 0x04001419 RID: 5145
	private List<EnemyController.Threat> _currentThreatList = new List<EnemyController.Threat>();

	// Token: 0x0400141A RID: 5146
	private List<EnemyController.Threat> _threatMemoryList = new List<EnemyController.Threat>();

	// Token: 0x0400141B RID: 5147
	private bool _canSearchForTarget = true;

	// Token: 0x0400141C RID: 5148
	private bool _isReadyToSearch;

	// Token: 0x0400141D RID: 5149
	private NetworkOwnershipComponent _network;

	// Token: 0x020002F3 RID: 755
	private class Threat
	{
		// Token: 0x0600192D RID: 6445 RVA: 0x000AE0AC File Offset: 0x000AC2AC
		public Threat(GameObject antagonist)
		{
			this.antagonist = antagonist;
			this.threatStatsComp = antagonist.GetComponent<StatsComponent>();
			this.threatConditionComponent = antagonist.GetComponent<ConditionComponent>();
		}

		// Token: 0x04001422 RID: 5154
		public GameObject antagonist;

		// Token: 0x04001423 RID: 5155
		public int threatLevel;

		// Token: 0x04001424 RID: 5156
		public StatsComponent threatStatsComp;

		// Token: 0x04001425 RID: 5157
		public ConditionComponent threatConditionComponent;
	}

	// Token: 0x02000B67 RID: 2919
	// (Invoke) Token: 0x060058D8 RID: 22744
	public delegate void OnAiStarted(EnemyController controller);
}
