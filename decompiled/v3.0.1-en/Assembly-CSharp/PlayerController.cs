using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000334 RID: 820
public class PlayerController : Controller
{
	// Token: 0x170003CE RID: 974
	// (get) Token: 0x06001C01 RID: 7169 RVA: 0x000BC3AC File Offset: 0x000BA5AC
	// (set) Token: 0x06001C02 RID: 7170 RVA: 0x000BC3B4 File Offset: 0x000BA5B4
	public VpadInput VpadInput { get; private set; }

	// Token: 0x170003CF RID: 975
	// (get) Token: 0x06001C03 RID: 7171 RVA: 0x000BC3C0 File Offset: 0x000BA5C0
	public bool IsDead
	{
		get
		{
			return this._isDead;
		}
	}

	// Token: 0x170003D0 RID: 976
	// (get) Token: 0x06001C04 RID: 7172 RVA: 0x000BC3C8 File Offset: 0x000BA5C8
	// (set) Token: 0x06001C05 RID: 7173 RVA: 0x000BC3D0 File Offset: 0x000BA5D0
	public bool BlockDamage { get; set; }

	// Token: 0x170003D1 RID: 977
	// (get) Token: 0x06001C06 RID: 7174 RVA: 0x000BC3DC File Offset: 0x000BA5DC
	public bool PauseState
	{
		get
		{
			return this._pauseState;
		}
	}

	// Token: 0x170003D2 RID: 978
	// (get) Token: 0x06001C07 RID: 7175 RVA: 0x000BC3E4 File Offset: 0x000BA5E4
	public int InitialPlayerIndex
	{
		get
		{
			return this._initialPlayerIndex;
		}
	}

	// Token: 0x170003D3 RID: 979
	// (get) Token: 0x06001C08 RID: 7176 RVA: 0x000BC3EC File Offset: 0x000BA5EC
	public Player ReplicationPlayer
	{
		get
		{
			return this._replicationPlayer;
		}
	}

	// Token: 0x170003D4 RID: 980
	// (get) Token: 0x06001C09 RID: 7177 RVA: 0x000BC3F4 File Offset: 0x000BA5F4
	public ItemInventoryComponent ItemInventory
	{
		get
		{
			return this._itemInventoryComponent;
		}
	}

	// Token: 0x170003D5 RID: 981
	// (get) Token: 0x06001C0A RID: 7178 RVA: 0x000BC3FC File Offset: 0x000BA5FC
	public SpiritInventoryComponent SpiritInventory
	{
		get
		{
			return this._spiritInventoryComponent;
		}
	}

	// Token: 0x170003D6 RID: 982
	// (get) Token: 0x06001C0B RID: 7179 RVA: 0x000BC404 File Offset: 0x000BA604
	public bool IsLocal
	{
		get
		{
			return global::PlayerManager.IsLocalPlayer(base.gameObject);
		}
	}

	// Token: 0x170003D7 RID: 983
	// (get) Token: 0x06001C0C RID: 7180 RVA: 0x000BC414 File Offset: 0x000BA614
	public eClass ClassId
	{
		get
		{
			return this._characterClass;
		}
	}

	// Token: 0x170003D8 RID: 984
	// (get) Token: 0x06001C0D RID: 7181 RVA: 0x000BC41C File Offset: 0x000BA61C
	public eGender Gender
	{
		get
		{
			return this._characterGender;
		}
	}

	// Token: 0x170003D9 RID: 985
	// (get) Token: 0x06001C0E RID: 7182 RVA: 0x000BC424 File Offset: 0x000BA624
	public bool HasSelfSelectAbility
	{
		get
		{
			return GameStateManager.Instance.IsInHostileDungeon && (this._abilityComponent.AbilityForGesture(AbilityModel.eGesture.DragFromSelf) != null || this._abilityComponent.AbilityForGesture(AbilityModel.eGesture.DoubleTapSelf) != null);
		}
	}

	// Token: 0x170003DA RID: 986
	// (get) Token: 0x06001C0F RID: 7183 RVA: 0x000BC46C File Offset: 0x000BA66C
	public bool HasDragFromSelfAbility
	{
		get
		{
			return GameStateManager.Instance.IsInHostileDungeon && this._abilityComponent.AbilityForGesture(AbilityModel.eGesture.DragFromSelf) != null;
		}
	}

	// Token: 0x170003DB RID: 987
	// (get) Token: 0x06001C10 RID: 7184 RVA: 0x000BC4A0 File Offset: 0x000BA6A0
	public GameObject Pixie
	{
		get
		{
			return this._pixie;
		}
	}

	// Token: 0x06001C11 RID: 7185 RVA: 0x000BC4A8 File Offset: 0x000BA6A8
	public static void LocalPlayerWalkTo(GameObject destination)
	{
		if (null != destination)
		{
			PlayerController playerController = global::PlayerManager.LocalPlayerController();
			if (null != playerController && null != playerController.CharacterComponent)
			{
				CharacterTargetingComponent targeting = playerController.Targeting;
				if (null != targeting)
				{
					playerController.CharacterComponent.LocomotionComponent.TouchTap();
					InteractableComponent component = destination.GetComponent<InteractableComponent>();
					if (null != component)
					{
						targeting.SetAttackTarget(destination, true);
					}
					else
					{
						targeting.SetMovementTarget(new Vector3?(destination.transform.position), true, false);
					}
				}
			}
		}
	}

	// Token: 0x06001C12 RID: 7186 RVA: 0x000BC540 File Offset: 0x000BA740
	public static ZoneDescriptor GetLocalPlayerCurrentZone()
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (null != playerController)
		{
			RVOController component = playerController.GetComponent<RVOController>();
			if (null != component && component.positionMonitor != null)
			{
				return component.positionMonitor.CurrentZone;
			}
		}
		return null;
	}

	// Token: 0x06001C13 RID: 7187 RVA: 0x000BC58C File Offset: 0x000BA78C
	public static void LocalPlayerEnableNavigation()
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (null != playerController)
		{
			playerController._navigationDisabledCounter--;
			playerController._navigationDisabledCounter = Mathf.Max(playerController._navigationDisabledCounter, 0);
			if (playerController._navigationDisabledCounter == 0)
			{
				SelectionLogic component = playerController.GetComponent<SelectionLogic>();
				if (null != component)
				{
					component.EnablePlayerSelectionControls();
				}
				RVOController component2 = playerController.GetComponent<RVOController>();
				if (null != component2)
				{
					component2.enabled = true;
				}
			}
		}
	}

	// Token: 0x06001C14 RID: 7188 RVA: 0x000BC60C File Offset: 0x000BA80C
	public static void LocalPlayerDisableNavigation()
	{
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (null != playerController)
		{
			if (playerController._navigationDisabledCounter == 0)
			{
				CharacterTargetingComponent targeting = playerController.Targeting;
				if (null != targeting)
				{
					targeting.SetMovementTarget(null, true, false);
				}
				SelectionLogic component = playerController.GetComponent<SelectionLogic>();
				if (null != component)
				{
					component.DisablePlayerSelectionControls();
				}
				RVOController component2 = playerController.GetComponent<RVOController>();
				if (null != component2)
				{
					component2.enabled = false;
				}
			}
			playerController._navigationDisabledCounter++;
		}
	}

	// Token: 0x06001C15 RID: 7189 RVA: 0x000BC69C File Offset: 0x000BA89C
	public void TurnOffAllReticles()
	{
		if (null != this._moveReticleFX && null != this._moveReticle)
		{
			this._moveReticleFX.OnPoolDeactivate();
			this._moveReticle.gameObject.SetActive(false);
		}
		if (null != this._moveFailedReticleFX && null != this._moveFailedReticle && this._moveFailedReticle.activeSelf)
		{
			this._moveFailedReticleFX.OnPoolDeactivate();
			this._moveFailedReticle.SetActive(false);
		}
		this.HideSelfSelection();
	}

	// Token: 0x06001C16 RID: 7190 RVA: 0x000BC738 File Offset: 0x000BA938
	public void SetAutoPickupEnabled(bool enabled)
	{
		PlayerController.autoLootEnabled = enabled;
	}

	// Token: 0x06001C17 RID: 7191 RVA: 0x000BC740 File Offset: 0x000BA940
	public void AddOnAbilityCastFailureLowManaCallback(PlayerController.AbilityCastFailureLowManaDelegate callback)
	{
		this.RemoveOnAbilityCastFailureLowManaCallback(callback);
		this._onAbilityCastFailureLowMana = (PlayerController.AbilityCastFailureLowManaDelegate)Delegate.Combine(this._onAbilityCastFailureLowMana, callback);
	}

	// Token: 0x06001C18 RID: 7192 RVA: 0x000BC760 File Offset: 0x000BA960
	public void RemoveOnAbilityCastFailureLowManaCallback(PlayerController.AbilityCastFailureLowManaDelegate callback)
	{
		this._onAbilityCastFailureLowMana = (PlayerController.AbilityCastFailureLowManaDelegate)Delegate.Remove(this._onAbilityCastFailureLowMana, callback);
	}

	// Token: 0x06001C19 RID: 7193 RVA: 0x000BC77C File Offset: 0x000BA97C
	public void UpdateControlScheme()
	{
		this.AddTouchListeners();
	}

	// Token: 0x06001C1A RID: 7194 RVA: 0x000BC784 File Offset: 0x000BA984
	private void AddTouchListeners()
	{
		this.RemoveTouchListeners();
		if (UserData.ControlScheme != VpadInput.eControlScheme.FloatingVPad)
		{
			EventManager.instance.AddListener<TouchStartEvent>(new EventManager.EventDelegate<TouchStartEvent>(this.OnTouchStartEvent), -1);
			EventManager.instance.AddListener<TouchUpdateEvent>(new EventManager.EventDelegate<TouchUpdateEvent>(this.OnTouchUpdateEvent), -1);
			EventManager.instance.AddListener<TouchEndEvent>(new EventManager.EventDelegate<TouchEndEvent>(this.OnTouchEndEvent), 0);
			EventManager.instance.AddListener<TapEvent>(new EventManager.EventDelegate<TapEvent>(this.OnTapEvent), 0);
			EventManager.instance.AddListener<DoubleTapEvent>(new EventManager.EventDelegate<DoubleTapEvent>(this.OnDoubleTapEvent), 0);
		}
		else
		{
			EventManager.instance.AddListener<TouchStartEvent>(new EventManager.EventDelegate<TouchStartEvent>(this.OnTouchStartEvent), 0);
			EventManager.instance.AddListener<TouchUpdateEvent>(new EventManager.EventDelegate<TouchUpdateEvent>(this.OnTouchUpdateEvent), 0);
			EventManager.instance.AddListener<TouchEndEvent>(new EventManager.EventDelegate<TouchEndEvent>(this.OnTouchEndEvent), 0);
			EventManager.instance.AddListener<TapEvent>(new EventManager.EventDelegate<TapEvent>(this.OnTapEvent), 0);
			EventManager.instance.AddListener<DoubleTapEvent>(new EventManager.EventDelegate<DoubleTapEvent>(this.OnDoubleTapEvent), 0);
		}
	}

	// Token: 0x06001C1B RID: 7195 RVA: 0x000BC890 File Offset: 0x000BAA90
	private void RemoveTouchListeners()
	{
		EventManager.instance.RemoveListener<TouchStartEvent>(new EventManager.EventDelegate<TouchStartEvent>(this.OnTouchStartEvent));
		EventManager.instance.RemoveListener<TouchUpdateEvent>(new EventManager.EventDelegate<TouchUpdateEvent>(this.OnTouchUpdateEvent));
		EventManager.instance.RemoveListener<TouchEndEvent>(new EventManager.EventDelegate<TouchEndEvent>(this.OnTouchEndEvent));
		EventManager.instance.RemoveListener<TapEvent>(new EventManager.EventDelegate<TapEvent>(this.OnTapEvent));
		EventManager.instance.RemoveListener<DoubleTapEvent>(new EventManager.EventDelegate<DoubleTapEvent>(this.OnDoubleTapEvent));
	}

	// Token: 0x06001C1C RID: 7196 RVA: 0x000BC90C File Offset: 0x000BAB0C
	private void OnEnable()
	{
		this.AddTouchListeners();
		EventManager.instance.AddListener<DragFromPlayerGestureStartEvent>(new EventManager.EventDelegate<DragFromPlayerGestureStartEvent>(this.OnDragFromPlayerGestureStartEvent), 0);
		EventManager.instance.AddListener<DragFromPlayerGestureUpdateEvent>(new EventManager.EventDelegate<DragFromPlayerGestureUpdateEvent>(this.OnDragFromPlayerGestureUpdateEvent), 0);
		EventManager.instance.AddListener<DragFromPlayerGestureEndEvent>(new EventManager.EventDelegate<DragFromPlayerGestureEndEvent>(this.OnDragFromPlayerGestureEndEvent), 0);
		EventManager.instance.AddListener<TwoFingerTouchStartEvent>(new EventManager.EventDelegate<TwoFingerTouchStartEvent>(this.OnTwoFingerTouchStartEvent), 0);
		EventManager.instance.AddListener<TwoFingerTouchUpdateEvent>(new EventManager.EventDelegate<TwoFingerTouchUpdateEvent>(this.OnTwoFingerTouchUpdateEvent), 0);
		EventManager.instance.AddListener<TwoFingerTouchEndEvent>(new EventManager.EventDelegate<TwoFingerTouchEndEvent>(this.OnTwoFingerTouchEndEvent), 0);
		EventManager.instance.AddListener<AbilityButtonEvent>(new EventManager.EventDelegate<AbilityButtonEvent>(this.OnAbilityButtonEvent), 0);
		GameEngine.Instance.GameListener.PlayerLeftEvent += this.OnPlayerLeft;
		EventManager.instance.AddListener<AutoAttackButtonEvent>(new EventManager.EventDelegate<AutoAttackButtonEvent>(this.OnAutoAttackButton), 0);
		EventManager.instance.AddListener<JoystickAxisEvent>(new EventManager.EventDelegate<JoystickAxisEvent>(this.OnJoystickAxis), 0);
		global::QuestManager.Instance().AddQuestObjectiveChangeCallback(new global::QuestManager.ObjectiveChangeDelegate(this.CheckWaypointDiscoveryFromQuests));
		if (!this._hasRegisteredController)
		{
			global::PlayerManager.RegisterPlayerController(this);
			this._hasRegisteredController = true;
		}
		this.CreatePixie();
		this.CreateGestureFeedback();
		ComponentUpdateManager.StartUpdate(this, new System.Action(this.SlowUpdate), 10);
	}

	// Token: 0x06001C1D RID: 7197 RVA: 0x000BCA58 File Offset: 0x000BAC58
	protected override void OnDisable()
	{
		base.OnDisable();
		this.RemoveTouchListeners();
		EventManager.instance.RemoveListener<DragFromPlayerGestureStartEvent>(new EventManager.EventDelegate<DragFromPlayerGestureStartEvent>(this.OnDragFromPlayerGestureStartEvent));
		EventManager.instance.RemoveListener<DragFromPlayerGestureUpdateEvent>(new EventManager.EventDelegate<DragFromPlayerGestureUpdateEvent>(this.OnDragFromPlayerGestureUpdateEvent));
		EventManager.instance.RemoveListener<DragFromPlayerGestureEndEvent>(new EventManager.EventDelegate<DragFromPlayerGestureEndEvent>(this.OnDragFromPlayerGestureEndEvent));
		EventManager.instance.RemoveListener<TwoFingerTouchStartEvent>(new EventManager.EventDelegate<TwoFingerTouchStartEvent>(this.OnTwoFingerTouchStartEvent));
		EventManager.instance.RemoveListener<TwoFingerTouchUpdateEvent>(new EventManager.EventDelegate<TwoFingerTouchUpdateEvent>(this.OnTwoFingerTouchUpdateEvent));
		EventManager.instance.RemoveListener<TwoFingerTouchEndEvent>(new EventManager.EventDelegate<TwoFingerTouchEndEvent>(this.OnTwoFingerTouchEndEvent));
		EventManager.instance.RemoveListener<AbilityButtonEvent>(new EventManager.EventDelegate<AbilityButtonEvent>(this.OnAbilityButtonEvent));
		GameEngine.Instance.GameListener.PlayerLeftEvent -= this.OnPlayerLeft;
		EventManager.instance.RemoveListener<AutoAttackButtonEvent>(new EventManager.EventDelegate<AutoAttackButtonEvent>(this.OnAutoAttackButton));
		EventManager.instance.RemoveListener<JoystickAxisEvent>(new EventManager.EventDelegate<JoystickAxisEvent>(this.OnJoystickAxis));
		global::QuestManager.Instance().RemoveQuestObjectiveChangeCallback(new global::QuestManager.ObjectiveChangeDelegate(this.CheckWaypointDiscoveryFromQuests));
		if (this._hasRegisteredController)
		{
			global::PlayerManager.UnregisterPlayerController(this);
			this._hasRegisteredController = false;
		}
		PlayMakerGlobals.Instance.Variables.FindFsmGameObject("Player" + (this._initialPlayerIndex + 1)).Value = null;
		this.DestroyPixie();
		this.DestroyGestureFeedback();
	}

	// Token: 0x06001C1E RID: 7198 RVA: 0x000BCBB8 File Offset: 0x000BADB8
	private new void Awake()
	{
		base.Awake();
		if (EB.Replication.Manager.IsLocalGame)
		{
			this.OnViewIdAllocated(this._viewRPC);
		}
		this._targetingComponent.OnMovementTargetChangeRequest += this.UpdateMovementReticle;
		this._targetingComponent.OnAttackTargetChanged += this.UpdateAttackReticle;
		this._targetingComponent.OnAttackTargetDeath += this.OnAttackTargetDeath;
		this._statsComponent.onDeath += this.OnDeath;
		this._statsComponent.onAttackedBy += this.OnAttackedBy;
		this._isDead = false;
		this._characterComponent.UseAdvancedLocomotionAnimation = true;
		this._chatBubbleIcon = UnityEngine.Object.Instantiate<GameObject>(FusionLoader.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_Icon_Chat", eFileExtension.PREFAB));
		this._chatBubbleIcon.SetActive(false);
		this._chatBubbleIcon.GetComponent<UnitHUD>().target = base.transform.Find("HUDAnchor");
	}

	// Token: 0x06001C1F RID: 7199 RVA: 0x000BCCAC File Offset: 0x000BAEAC
	private void OnDestroy()
	{
		if (this._targetingComponent != null)
		{
			this._targetingComponent.OnMovementTargetChangeRequest -= this.UpdateMovementReticle;
			this._targetingComponent.OnAttackTargetChanged -= this.UpdateAttackReticle;
			this._targetingComponent.OnAttackTargetDeath -= this.OnAttackTargetDeath;
		}
		if (this._statsComponent != null)
		{
			this._statsComponent.onDeath -= this.OnDeath;
			this._statsComponent.onAttackedBy -= this.OnAttackedBy;
		}
		PlayerController.autoLootEnabled = true;
		if (AudioHierarchyHelper.Instance != null)
		{
			for (int i = 0; i < this._characterModel.audioPrefabs.Count; i++)
			{
				AudioHierarchyHelper.Instance.UnloadLevelSounds(this._characterModel.audioPrefabs[i].Value as GameObject);
			}
		}
		if (this._moveReticle != null)
		{
			UnityEngine.Object.Destroy(this._moveReticle.gameObject);
			Assets.Unload("Bundles/VFX/ReticleFX/Reticle_TargetLocation");
		}
		if (this._attackReticle != null)
		{
			UnityEngine.Object.Destroy(this._attackReticle.gameObject);
			Assets.Unload("Bundles/VFX/ReticleFX/Reticle_TargetEnemy");
		}
		Assets.Unload("Bundles/VFX/ReticleFX/Reticle_TargetLocation_Drop");
		if (this._selfSelectReticle != null)
		{
			UnityEngine.Object.Destroy(this._selfSelectReticle.gameObject);
			Assets.Unload("Bundles/VFX/ReticleFX/Reticle_TargetPlayer");
		}
		if (this._moveFailedReticle != null)
		{
			UnityEngine.Object.Destroy(this._moveFailedReticle.gameObject);
			Assets.Unload("Bundles/VFX/ReticleFX/Reticle_MoveFailed");
		}
		if (this._chatBubbleIcon != null)
		{
			UnityEngine.Object.Destroy(this._chatBubbleIcon);
		}
	}

	// Token: 0x06001C20 RID: 7200 RVA: 0x000BCE84 File Offset: 0x000BB084
	private void OnViewIdAllocated(ReplicationView view)
	{
		if (this._viewRPC != view)
		{
			return;
		}
		base.gameObject.name = ((!(this._viewRPC != null)) ? "Player" : ("Player" + this._viewRPC.viewId.p));
		this._replicationPlayer = ((!(this._viewRPC != null)) ? null : this._viewRPC.instantiatorPlayer);
		this._initialPlayerIndex = ((!EB.Replication.Manager.IsLocalGame) ? this._replicationPlayer.Index : 0);
		if (!this._hasRegisteredController)
		{
			global::PlayerManager.RegisterPlayerController(this);
			this._hasRegisteredController = true;
		}
		if (this._replicationPlayer == null)
		{
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			this._characterClass = currentCharacter.GeneralRecord.Class;
			this._characterGender = currentCharacter.GeneralRecord.gender;
			base.Seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
		}
		else
		{
			this._characterClass = (eClass)Convert.ToInt32(this._replicationPlayer.Attributes["class"]);
			this._characterGender = (eGender)Convert.ToInt32(this._replicationPlayer.Attributes["gender"]);
			this._statsComponent.Level = Convert.ToInt32(this._replicationPlayer.Attributes["level"]);
			base.Seed = Convert.ToInt32(this._replicationPlayer.Attributes["seed"]);
		}
		base.StartCoroutine(base.RefreshSeedCoroutine());
		this._characterModel = CharacterCatalog.Instance.GetPlayerModel(this._characterClass.ToString(), this._characterGender);
		bool flag = GameStateManager.Instance.State == eGameState.Overworld;
		this._characterModel.PreloadWithGender(this._characterGender, flag);
		TeamManager.Instance.RegisterTeamMember(this);
		string text = this._characterModel.PrefabNameFromGender(this._characterGender);
		if (flag)
		{
			text += "_OW";
		}
		base.SkinnedRigPrefab = (ObjectManager.instance.GetNext(text, base.transform.position, Quaternion.identity, string.Empty) as GameObject);
		base.SkinnedRigPrefab.name = text;
		base.SkinnedRigPrefab.tag = "CharacterMesh";
		base.SkinnedRigPrefab.transform.parent = base.transform;
		base.SkinnedRigPrefab.transform.localRotation = Quaternion.identity;
		this._combatController.Initialize(base.SkinnedRigPrefab.transform, this._characterModel, 1 << LayerMask.NameToLayer("Enemy"));
		this._characterComponent = base.GetComponent<CharacterComponent>();
		this._characterComponent.OnSpawn(this._characterModel, base.SkinnedRigPrefab, -1, false, null, true);
		this._characterModel.TryTurnOffShadowPlane(base.gameObject);
		base.InitializeSize();
		bool flag2 = this._viewRPC == null || this._viewRPC.isMine;
		CharacterRecord characterRecord = null;
		if (flag2)
		{
			characterRecord = CharacterManager.Instance.CurrentCharacter;
		}
		this._itemInventoryComponent = base.GetComponent<ItemInventoryComponent>();
		this._itemInventoryComponent.Initialize(this._characterModel, flag2, characterRecord, (this._replicationPlayer != null) ? this._replicationPlayer.Attributes : new Hashtable());
		this._spiritInventoryComponent = base.GetComponent<SpiritInventoryComponent>();
		this._spiritInventoryComponent.Initialize(this._characterModel, flag2, characterRecord, (this._replicationPlayer != null) ? this._replicationPlayer.Attributes : new Hashtable());
		this._abilityComponent.Initialize(this._characterModel);
		if (this._initialPlayerIndex == EB.Replication.Manager.LocalPlayerIndex)
		{
			this._moveReticle = ((GameObject)UnityEngine.Object.Instantiate(FusionLoader.Load("Bundles/VFX/ReticleFX/Reticle_TargetLocation", eFileExtension.PREFAB))).GetComponent<MoveReticleComponent>();
			this._moveReticleFX = this._moveReticle.GetComponent<FXPoolable>();
			this._moveReticle.gameObject.SetActive(false);
			this._attackReticle = ((GameObject)UnityEngine.Object.Instantiate(FusionLoader.Load("Bundles/VFX/ReticleFX/Reticle_TargetEnemy", eFileExtension.PREFAB))).GetComponent<MoveReticleComponent>();
			this._attackReticleFX = this._attackReticle.GetComponent<FXPoolable>();
			this._attackReticle.gameObject.SetActive(false);
			this._moveDropPrefab = (GameObject)FusionLoader.Load("Bundles/VFX/ReticleFX/Reticle_TargetLocation_Drop", eFileExtension.PREFAB);
			ObjectManager.instance.Preload(this._moveDropPrefab);
			this._attackDropPrefab = (GameObject)FusionLoader.Load("Bundles/VFX/ReticleFX/Reticle_TargetEnemy_Drop", eFileExtension.PREFAB);
			ObjectManager.instance.Preload(this._attackDropPrefab);
			if (GameStateManager.Instance.State != eGameState.Overworld)
			{
				this._selfSelectReticle = (GameObject)UnityEngine.Object.Instantiate(FusionLoader.Load("Bundles/VFX/ReticleFX/Reticle_TargetPlayer", eFileExtension.PREFAB));
				this._selfSelectReticleFX = this._selfSelectReticle.GetComponent<FXPoolable>();
				this._selfSelectReticle.SetActive(true);
				this._selfSelectReticleFX.OnPoolActivate();
				this._selfSelectReticle.transform.position = base.transform.position;
				this._selfSelectReticle.transform.parent = base.transform;
				this._selfSelectReticleComponent = this._selfSelectReticle.GetComponent<SelfSelectReticleComponent>();
				this._moveFailedReticle = (UnityEngine.Object.Instantiate(FusionLoader.Load("Bundles/VFX/ReticleFX/Reticle_MoveFailed", eFileExtension.PREFAB)) as GameObject);
				this._moveFailedReticleFX = this._moveFailedReticle.GetComponent<FXPoolable>();
				this._moveFailedReticle.SetActive(false);
			}
		}
		this._muzzle = GameUtils.SearchHierarchyForBone(base.SkinnedRigPrefab.transform, "muzzle", false, false);
		if (null == this._muzzle)
		{
			this._muzzle = base.transform;
		}
		PlayMakerGlobals.Instance.Variables.FindFsmGameObject("Player" + (this._initialPlayerIndex + 1)).Value = base.gameObject;
		LevelOwnerComponent.AssignLevelOwner(base.gameObject);
		this.CreatePixie();
		this.CreateGestureFeedback();
		this.CheckWaypointDiscoveryFromQuests();
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && VpadInput.CanUseVPad)
		{
			this.VpadInput = base.gameObject.AddComponent<VpadInput>();
		}
		Holstering component = base.GetComponent<Holstering>();
		if (component != null)
		{
			component.OnSpawn();
		}
	}

	// Token: 0x06001C21 RID: 7201 RVA: 0x000BD4C8 File Offset: 0x000BB6C8
	private void Start()
	{
		this._abilityComponent.LoadAndCreateAbilities();
		this._abilityComponent.RefreshUI();
	}

	// Token: 0x06001C22 RID: 7202 RVA: 0x000BD4E0 File Offset: 0x000BB6E0
	public void OnRevive()
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this._characterComponent.OnRevive();
			this.OnReviveRPC();
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("OnReviveRPC", RPCMode.Others, new object[0]);
			}
			base.StartCoroutine(this.ReviveCoroutine());
		}
		if (global::PlayerManager.IsLocalPlayer(base.gameObject))
		{
			DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
			if (dungeonTelemetryManager != null)
			{
				dungeonTelemetryManager.CountRevive();
			}
		}
		FusionAudio.PostEvent(CharacterConstants.GetReviveSound(this._characterClass, this._characterGender), true);
	}

	// Token: 0x06001C23 RID: 7203 RVA: 0x000BD580 File Offset: 0x000BB780
	[FusionRPC]
	private void OnReviveRPC()
	{
		this._isDead = false;
	}

	// Token: 0x06001C24 RID: 7204 RVA: 0x000BD58C File Offset: 0x000BB78C
	public void PausedStateChanged(bool paused)
	{
		if (this._viewRPC != null)
		{
			this.PauseStateChangedRPC(paused);
			this._viewRPC.RPC("PauseStateChangedRPC", RPCMode.Others, new object[]
			{
				paused
			});
			EB.Replication.Manager.Flush();
		}
	}

	// Token: 0x06001C25 RID: 7205 RVA: 0x000BD5D8 File Offset: 0x000BB7D8
	[FusionRPC]
	private void PauseStateChangedRPC(bool paused)
	{
		if (paused != this._pauseState)
		{
			this._pauseState = paused;
			if (this._pauseState)
			{
				LevelOwnerComponent.PauseState(base.gameObject);
			}
		}
	}

	// Token: 0x06001C26 RID: 7206 RVA: 0x000BD604 File Offset: 0x000BB804
	public void ShowChatIcon()
	{
		this._chatBubbleIcon.SetActive(true);
	}

	// Token: 0x06001C27 RID: 7207 RVA: 0x000BD614 File Offset: 0x000BB814
	public void HideChatIcon()
	{
		this._chatBubbleIcon.SetActive(false);
	}

	// Token: 0x06001C28 RID: 7208 RVA: 0x000BD624 File Offset: 0x000BB824
	private void CheckWaypointDiscoveryFromQuests()
	{
	}

	// Token: 0x06001C29 RID: 7209 RVA: 0x000BD628 File Offset: 0x000BB828
	public GameObject FindTargetInDirection(Vector3 newDirection, float range, ref GameObject preferredTarget, float maxAngle = 30f)
	{
		Vector3 vector = this._muzzle.position - 2f * Vector3.Normalize(newDirection);
		vector.y -= 30f;
		Vector3 point = vector;
		point.y += 60f;
		GameObject gameObject = null;
		Vector3 from = newDirection;
		from.y = 0f;
		int layermask = 1 << LayerMask.NameToLayer("Enemy");
		RaycastHit[] array = Physics.CapsuleCastAll(vector, point, 3f, newDirection, range, layermask);
		if (array.Length > 0)
		{
			foreach (RaycastHit raycastHit in array)
			{
				if (raycastHit.collider.gameObject.GetComponent<BaseStatsComponent>().Team == eTeamId.Enemy)
				{
					Vector3 to = raycastHit.collider.transform.position - base.transform.position;
					to.y = 0f;
					if (Vector3.Angle(from, to) <= maxAngle)
					{
						if (raycastHit.collider.gameObject == preferredTarget)
						{
							return preferredTarget;
						}
						if (gameObject == null)
						{
							gameObject = raycastHit.collider.gameObject;
						}
					}
				}
			}
			if (gameObject != null)
			{
				preferredTarget = gameObject;
				return preferredTarget;
			}
		}
		return null;
	}

	// Token: 0x06001C2A RID: 7210 RVA: 0x000BD794 File Offset: 0x000BB994
	public GameObject FindTargetInRadius(float radius, bool includeInteractables = false, bool aroundMovementTarget = false, bool prioritizeEnemies = false)
	{
		int num = 1 << GameEngine.Instance.enemyLayer;
		if (includeInteractables)
		{
			num |= 1 << GameEngine.Instance.interactableLayer;
		}
		Vector3 startPosition = (!aroundMovementTarget || base.Targeting.MovementTarget == null) ? base.transform.position : base.Targeting.MovementTarget.Value;
		Vector3 forward = (!aroundMovementTarget || base.Targeting.MovementTarget == null || !(base.Targeting.MovementTarget.Value != base.transform.position)) ? base.transform.forward : (base.Targeting.MovementTarget.Value - base.transform.position).normalized;
		Collider[] array = Physics.OverlapSphere(startPosition, radius, num);
		if (array.Length == 0)
		{
			return null;
		}
		Array.Sort<Collider>(array, delegate(Collider a, Collider b)
		{
			if (!prioritizeEnemies || a.gameObject.layer == b.gameObject.layer)
			{
				Vector3 to = a.transform.position - startPosition;
				Vector3 to2 = b.transform.position - startPosition;
				float num2 = Vector3.Angle(forward, to) / 180f;
				float num3 = Vector3.Angle(forward, to2) / 180f;
				float num4 = to.magnitude / radius;
				float num5 = to2.magnitude / radius;
				float num6 = num2 + num4;
				float value = num3 + num5;
				return num6.CompareTo(value);
			}
			if (a.gameObject.layer == GameEngine.Instance.enemyLayer)
			{
				return -1;
			}
			return 1;
		});
		foreach (Collider collider in array)
		{
			BaseStatsComponent component = collider.GetComponent<BaseStatsComponent>();
			if (!(collider.GetComponent<PixieLogicComponent>() != null))
			{
				if (component.Team == eTeamId.Enemy || (includeInteractables && (component.Team == eTeamId.Interactable || component.Team == eTeamId.Destructible)))
				{
					return collider.gameObject;
				}
			}
		}
		return null;
	}

	// Token: 0x06001C2B RID: 7211 RVA: 0x000BD95C File Offset: 0x000BBB5C
	public List<FlippyComponent> FindAllFlippiesInRadius(float radius)
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, radius, 1 << GameEngine.Instance.interactableLayer);
		List<FlippyComponent> list = new List<FlippyComponent>();
		foreach (Collider collider in array)
		{
			FlippyComponent component = collider.GetComponent<FlippyComponent>();
			if (component != null)
			{
				list.Add(component);
			}
		}
		return list;
	}

	// Token: 0x06001C2C RID: 7212 RVA: 0x000BD9D0 File Offset: 0x000BBBD0
	public void OnAutoAttackButton(AutoAttackButtonEvent evt)
	{
		if (!global::PlayerManager.IsLocalPlayer(base.gameObject))
		{
			return;
		}
		if (this._characterComponent.State == eCharacterState.Interact)
		{
			return;
		}
		if (evt.Type == AbilityButtonEvent.eType.Press)
		{
			GameObject gameObject = this.FindTargetInRadius(10f, true, true, true);
			if (gameObject != null)
			{
				this._targetingComponent.SetAttackTarget(gameObject, false);
				this.PlayMoveDropArrowsAtPosition(gameObject.transform.position);
			}
			this.CollectAllLootNear((this._targetingComponent.MovementTarget == null) ? base.transform.position : this._targetingComponent.MovementTarget.Value);
		}
		if (evt.Type == AbilityButtonEvent.eType.Update)
		{
			this._isVpadOverriden = true;
			if (this._targetingComponent.AttackTarget == null)
			{
				GameObject gameObject2 = this.FindTargetInRadius(10f, false, true, true);
				if (gameObject2 != null)
				{
					this._targetingComponent.SetAttackTarget(gameObject2, true);
				}
			}
			else if (this._characterComponent.IsIdle || this._characterComponent.IsMoving)
			{
				this._characterComponent.IssueAttackCommand(this._targetingComponent.AttackTarget);
			}
			if (this._targetingComponent.AttackTarget != null)
			{
				this.UpdateMovementReticle(new Vector3?(this._targetingComponent.AttackTarget.transform.position));
			}
		}
		if (evt.Type == AbilityButtonEvent.eType.Release)
		{
			this._isVpadOverriden = false;
		}
	}

	// Token: 0x06001C2D RID: 7213 RVA: 0x000BDB5C File Offset: 0x000BBD5C
	public void OnJoystickAxis(JoystickAxisEvent joystick)
	{
		if (this._isVpadOverriden)
		{
			return;
		}
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			if (!base.gameObject.GetComponent<ConditionComponent>().CanMove)
			{
				return;
			}
			if (this._inputHandler != null)
			{
				return;
			}
			if (joystick.XAxis == 0f && joystick.YAxis == 0f)
			{
				return;
			}
			CastingStateHandler stateHandler = base.CharacterComponent.GetStateHandler<CastingStateHandler>();
			if (stateHandler != null && stateHandler.Ability != null && !stateHandler.Ability.Model.canMoveWhileCasting && !this.ShouldContinueAfterInterruptingAbility())
			{
				return;
			}
			Vector3 vector = base.transform.position;
			Vector3 a = Camera.main.transform.forward * joystick.YAxis;
			a.y = 0f;
			Vector3 b = Camera.main.transform.right * joystick.XAxis;
			b.y = 0f;
			Vector3 a2 = (a + b).normalized * 15f;
			Vector2 vector2 = new Vector2(joystick.XAxis, joystick.YAxis);
			Vector3 b2 = a2 * vector2.magnitude;
			vector += b2;
			vector.y += this._muzzle.position.y - base.transform.position.y;
			this._targetingComponent.SetMovementTarget(new Vector3?(vector), true, false);
		}
	}

	// Token: 0x06001C2E RID: 7214 RVA: 0x000BDD08 File Offset: 0x000BBF08
	public void OnCycledTargetDeath(GameObject enemy, GameObject killer, bool isForcedKill)
	{
		this._cycledEnemies.Remove(enemy);
		enemy.GetComponent<BaseStatsComponent>().onDeath -= this.OnCycledTargetDeath;
	}

	// Token: 0x06001C2F RID: 7215 RVA: 0x000BDD3C File Offset: 0x000BBF3C
	public void TargetAndEnqueueEnemy(GameObject enemy)
	{
		this._cycledEnemies.Insert(0, enemy);
		enemy.GetComponent<BaseStatsComponent>().onDeath += this.OnCycledTargetDeath;
		this._targetingComponent.SetAttackTarget(enemy, true);
	}

	// Token: 0x06001C30 RID: 7216 RVA: 0x000BDD7C File Offset: 0x000BBF7C
	public void TryToCycleTarget()
	{
		if (this._cycledEnemies.Count == 0)
		{
			return;
		}
		if (this._cycleIndex >= this._cycledEnemies.Count)
		{
			this._cycleIndex = 0;
			this._cycledEnemies.Sort(delegate(GameObject a, GameObject b)
			{
				if (a == null || b == null)
				{
					return 0;
				}
				Vector3 vector = a.transform.position - base.transform.position;
				Vector3 vector2 = b.transform.position - base.transform.position;
				return vector.sqrMagnitude.CompareTo(vector2.sqrMagnitude);
			});
		}
		GameObject gameObject = this._cycledEnemies[this._cycleIndex];
		if (gameObject == null || gameObject.GetComponent<BaseStatsComponent>() == null || !gameObject.GetComponent<BaseStatsComponent>().IsAlive || (gameObject.transform.position - base.transform.position).sqrMagnitude > 225f)
		{
			this._cycledEnemies.RemoveAt(this._cycleIndex);
			this.TryToCycleTarget();
		}
		else
		{
			this._targetingComponent.SetAttackTarget(gameObject, true);
			this._cycleIndex++;
			DebugSystem.Log(string.Concat(new object[]
			{
				"Cycling to: ",
				this._cycleIndex,
				" of ",
				this._cycledEnemies.Count,
				" Enemies"
			}), LogType.Log);
		}
	}

	// Token: 0x06001C31 RID: 7217 RVA: 0x000BDEBC File Offset: 0x000BC0BC
	public void SetInteractEnabled(bool enabled)
	{
		this._canInteract = enabled;
	}

	// Token: 0x06001C32 RID: 7218 RVA: 0x000BDEC8 File Offset: 0x000BC0C8
	public bool GetInteractEnabled()
	{
		return this._canInteract;
	}

	// Token: 0x06001C33 RID: 7219 RVA: 0x000BDED0 File Offset: 0x000BC0D0
	private void SlowUpdate()
	{
		if (!global::PlayerManager.IsLocalPlayer(base.gameObject))
		{
			return;
		}
		if (this._targetingComponent.AttackTarget != null && (GameEngine.Instance.OutlineColor == GameEngine.eOutlineColor.EnemyInRange || GameEngine.Instance.OutlineColor == GameEngine.eOutlineColor.EnemyOutOfRange))
		{
			GameEngine.Instance.SetOutlineColor(GameEngine.eOutlineColor.EnemyInRange);
		}
	}

	// Token: 0x06001C34 RID: 7220 RVA: 0x000BDF30 File Offset: 0x000BC130
	private void Update()
	{
		if (this._inputHandler != null)
		{
			if (this._inputHandler.ShouldBeRemoved)
			{
				this._inputHandler.End();
				this._inputHandler = null;
			}
			else
			{
				this._inputHandler.Update();
			}
		}
		if (null != this._moveReticle && this._targetingComponent.MovementTarget == null)
		{
			this._moveReticleFX.OnPoolDeactivate();
			this._moveReticle.gameObject.SetActive(false);
		}
		if (null != this._moveFailedReticle && this._moveFailedReticle.activeSelf && UnityEngine.Time.time > this._lastMoveFailedUpdate + 0.5f)
		{
			this._moveFailedReticleFX.OnPoolDeactivate();
			this._moveFailedReticle.SetActive(false);
		}
		if (this._isLocalPlayer)
		{
			ConditionalConversationMonitor.Instance.TryDisplayAvailableConversations();
			ConditionalConversationMonitor.Instance.TryPlayConversations();
			ConditionalConversationMonitor.Instance.TryStopConversations();
			global::QuestManager.Instance().Update();
		}
	}

	// Token: 0x06001C35 RID: 7221 RVA: 0x000BE044 File Offset: 0x000BC244
	private void PlayMoveDropArrowsAtPosition(Vector3 worldPosition)
	{
		GameObject gameObject = (GameObject)ObjectManager.instance.GetNext(this._moveDropPrefab, worldPosition, default(Quaternion), string.Empty);
		if (gameObject != null)
		{
			ObjectManager.instance.DestroyManagedObject(gameObject, 2f, false);
		}
	}

	// Token: 0x06001C36 RID: 7222 RVA: 0x000BE094 File Offset: 0x000BC294
	private void PlayAttackDropArrows(Transform parent)
	{
		GameObject gameObject = (GameObject)ObjectManager.instance.GetNext(this._attackDropPrefab, default(Vector3), default(Quaternion), string.Empty);
		if (gameObject != null)
		{
			gameObject.transform.parent = parent;
			gameObject.transform.localPosition = Vector3.zero;
			ObjectManager.instance.DestroyManagedObject(gameObject, 2f, false);
		}
	}

	// Token: 0x06001C37 RID: 7223 RVA: 0x000BE108 File Offset: 0x000BC308
	private void CreatePixie()
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && GameConstants.UsePixie)
		{
			PixieLogicComponent.DestroyPixie(ref this._pixie);
			this._pixie = PixieLogicComponent.CreatePixie(base.gameObject, "Local Player Pixie");
		}
	}

	// Token: 0x06001C38 RID: 7224 RVA: 0x000BE150 File Offset: 0x000BC350
	private void DestroyPixie()
	{
		PixieLogicComponent.DestroyPixie(ref this._pixie);
	}

	// Token: 0x06001C39 RID: 7225 RVA: 0x000BE160 File Offset: 0x000BC360
	private void CreateGestureFeedback()
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && GameStateManager.Instance && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			GestureFeedbackHUDLogic.DestroyGestureFeedback(ref this._gestureFeedback);
			this._gestureFeedback = GestureFeedbackHUDLogic.CreateGestureFeedback();
		}
	}

	// Token: 0x06001C3A RID: 7226 RVA: 0x000BE1B4 File Offset: 0x000BC3B4
	private void DestroyGestureFeedback()
	{
		GestureFeedbackHUDLogic.DestroyGestureFeedback(ref this._gestureFeedback);
	}

	// Token: 0x06001C3B RID: 7227 RVA: 0x000BE1C4 File Offset: 0x000BC3C4
	private bool InputHandlerConsumedEvent(GameEvent evt)
	{
		return this._inputHandler != null && this._inputHandler.HandleInputEvent(evt);
	}

	// Token: 0x06001C3C RID: 7228 RVA: 0x000BE1E4 File Offset: 0x000BC3E4
	private void OnDeathFinished(UnityEngine.Object who)
	{
		NGUITools.Destroy(who);
	}

	// Token: 0x06001C3D RID: 7229 RVA: 0x000BE1EC File Offset: 0x000BC3EC
	private void OnTouchStartEvent(TouchStartEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			SelectionLogic.MaxTouches = 1;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
			this._characterComponent.LocomotionComponent.TouchStarted();
			if (evt.target != null)
			{
				this._selectingTarget = true;
				if (this._canInteract && this._combatController.CanChargeAttack && this._statsComponent.Team.IsEnemy(evt.target.GetComponent<BaseStatsComponent>().Team))
				{
					this._targetingComponent.SetAttackTarget(evt.target.gameObject, true);
					this._inputHandler = new ChargeAttackInputHandler();
					this._inputHandler.Start(this);
					if (evt.target == base.transform && this.HasSelfSelectAbility)
					{
						this.ShowSelfSelection();
					}
				}
				else
				{
					bool flag = this.StartAbilityForGesture(AbilityModel.eGesture.LongTouchTarget, evt);
					if (evt.target == base.transform && this.HasSelfSelectAbility && flag)
					{
						this.ShowSelfSelection();
					}
				}
				if (evt.target == base.transform)
				{
					this.CollectAllLootNear(base.transform.position);
				}
			}
			else
			{
				this._selectingTarget = false;
			}
		}
	}

	// Token: 0x06001C3E RID: 7230 RVA: 0x000BE358 File Offset: 0x000BC558
	private bool IsPix(GameObject ob)
	{
		return ob.GetComponent<PixieLogicComponent>() != null;
	}

	// Token: 0x06001C3F RID: 7231 RVA: 0x000BE370 File Offset: 0x000BC570
	private void EndGameplayInteractions()
	{
		if (base.AbilityComponent != null)
		{
			base.AbilityComponent.EndAllAbilities();
		}
	}

	// Token: 0x06001C40 RID: 7232 RVA: 0x000BE390 File Offset: 0x000BC590
	private void OnTouchUpdateOrTap(Transform target, Vector3 groundPosition, bool hasValidNavPoint, bool isTap = false)
	{
		this.CollectAllLootNear(groundPosition);
		CastingStateHandler stateHandler = base.CharacterComponent.GetStateHandler<CastingStateHandler>();
		bool flag = stateHandler == null || stateHandler.Ability == null || stateHandler.Ability.Model.canMoveWhileCasting;
		if (((target != null && !flag && target != base.transform) || (target == null && !flag)) && !this.ShouldContinueAfterInterruptingAbility())
		{
			return;
		}
		if (this._selectingTarget && target != null)
		{
			BaseStatsComponent component = target.GetComponent<BaseStatsComponent>();
			if (component != null)
			{
				if (component.IsAlive && this._statsComponent.Team.IsEnemy(component.Team))
				{
					this._targetingComponent.SetAttackTarget(target.gameObject, true);
					GameEngine.Instance.SetOutlineColor(GameEngine.eOutlineColor.EnemyInRange);
					if (this._combatController.IsMelee)
					{
						this._targetingComponent.SetMovementTarget(new Vector3?(target.position), false, false);
					}
				}
				else if (component.Team == eTeamId.Interactable)
				{
					if (!this._canInteract)
					{
						return;
					}
					InteractableComponent component2 = target.GetComponent<InteractableComponent>();
					InteractableStatsComponent component3 = target.GetComponent<InteractableStatsComponent>();
					if (component.IsAlive)
					{
						if (component2.interactOnTap)
						{
							this.EndGameplayInteractions();
							component3.Interact(base.gameObject);
						}
						else if (!this.IsPix(target.gameObject))
						{
							this._targetingComponent.SetAttackTarget(target.gameObject, true);
						}
					}
				}
				else if (component.Team == eTeamId.Player && target.GetComponent<EnemyController>() != null)
				{
					this._targetingComponent.SetMovementTarget(new Vector3?(groundPosition), true, false);
				}
			}
		}
		else if (hasValidNavPoint && (target == null || this._combatController.IsMelee))
		{
			this._targetingComponent.SetMovementTarget(new Vector3?(groundPosition), true, false);
			if (isTap)
			{
				this.PlayMoveDropArrowsAtPosition(groundPosition);
			}
			if (this._targetingComponent.AttackTarget != null && (this._targetingComponent.AttackTarget.GetComponent<InteractableComponent>() || this._targetingComponent.AttackTarget.GetComponent<DestructibleComponent>()))
			{
				this._targetingComponent.SetAttackTarget(null, true);
			}
		}
	}

	// Token: 0x06001C41 RID: 7233 RVA: 0x000BE5FC File Offset: 0x000BC7FC
	private void OnTouchUpdateEvent(TouchUpdateEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			SelectionLogic.MaxTouches = 1;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
			this._selectingTarget = false;
			this.OnTouchUpdateOrTap(evt.target, evt.groundPosition, evt.hasValidNavPoint, false);
		}
	}

	// Token: 0x06001C42 RID: 7234 RVA: 0x000BE65C File Offset: 0x000BC85C
	private void OnTouchEndEvent(TouchEndEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			this.HideSelfSelection();
			SelectionLogic.MaxTouches = 2;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
			if (evt.target == base.transform)
			{
				this._targetingComponent.SetMovementTarget(null, true, false);
			}
			this._characterComponent.LocomotionComponent.TouchEnded();
			if (this._isAbilityWaiting)
			{
				this.TryAbility(this._waitingAbilityIndex);
			}
		}
	}

	// Token: 0x06001C43 RID: 7235 RVA: 0x000BE6F8 File Offset: 0x000BC8F8
	private void OnTapEvent(TapEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			SelectionLogic.MaxTouches = 2;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
			if (evt.hasValidNavPoint)
			{
				this._characterComponent.LocomotionComponent.TouchTap();
			}
			this._selectingTarget = true;
			this.OnTouchUpdateOrTap(evt.target, evt.groundPosition, evt.hasValidNavPoint, true);
			if (this._isAbilityWaiting)
			{
				this.TryAbility(this._waitingAbilityIndex);
			}
			if (evt.target == base.transform)
			{
				if (this.HasSelfSelectAbility)
				{
					this.ShowSelfSelection();
				}
				this.CollectAllLootNear(base.transform.position);
				this._targetingComponent.SetMovementTarget(null, true, false);
			}
			this.HideSelfSelection();
		}
	}

	// Token: 0x06001C44 RID: 7236 RVA: 0x000BE7E0 File Offset: 0x000BC9E0
	private void OnDoubleTapEvent(DoubleTapEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			SelectionLogic.MaxTouches = 2;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
			if (GameUtils.GetDistSqXZ(evt.groundPosition, base.transform.position) < GlobalBalanceData.Instance.selfSelectRadius * GlobalBalanceData.Instance.selfSelectRadius)
			{
				this.StartAbilityForGesture(AbilityModel.eGesture.DoubleTapSelf, evt);
			}
			else
			{
				this.StartAbilityForGesture(AbilityModel.eGesture.DoubleTapTarget, evt);
			}
			this.HideSelfSelection();
		}
	}

	// Token: 0x06001C45 RID: 7237 RVA: 0x000BE870 File Offset: 0x000BCA70
	private void OnDragFromPlayerGestureStartEvent(DragFromPlayerGestureStartEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive && this.HasDragFromSelfAbility)
		{
			SelectionLogic.MaxTouches = 1;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
			bool flag = this.StartAbilityForGesture(AbilityModel.eGesture.DragFromSelf, evt);
			if (flag)
			{
				this.ShowSelfSelection();
			}
		}
	}

	// Token: 0x06001C46 RID: 7238 RVA: 0x000BE8D0 File Offset: 0x000BCAD0
	private void OnDragFromPlayerGestureUpdateEvent(DragFromPlayerGestureUpdateEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive && this.HasDragFromSelfAbility)
		{
			this._selfSelectReticle.transform.position = evt.groundPosition;
			this._selfSelectReticle.transform.parent = null;
			this._selfSelectReticle.transform.rotation = Quaternion.identity;
			SelectionLogic.MaxTouches = 1;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
		}
	}

	// Token: 0x06001C47 RID: 7239 RVA: 0x000BE958 File Offset: 0x000BCB58
	private void OnDragFromPlayerGestureEndEvent(DragFromPlayerGestureEndEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			this.HideSelfSelection();
			SelectionLogic.MaxTouches = 2;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
		}
	}

	// Token: 0x06001C48 RID: 7240 RVA: 0x000BE9A0 File Offset: 0x000BCBA0
	private void OnTwoFingerTouchStartEvent(TwoFingerTouchStartEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			SelectionLogic.MaxTouches = 2;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
			this.StartAbilityForGesture(AbilityModel.eGesture.TwoFingerTarget, evt);
		}
	}

	// Token: 0x06001C49 RID: 7241 RVA: 0x000BE9EC File Offset: 0x000BCBEC
	private void OnTwoFingerTouchUpdateEvent(TwoFingerTouchUpdateEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			SelectionLogic.MaxTouches = 2;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
		}
	}

	// Token: 0x06001C4A RID: 7242 RVA: 0x000BEA2C File Offset: 0x000BCC2C
	private void OnTwoFingerTouchEndEvent(TwoFingerTouchEndEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			SelectionLogic.MaxTouches = 2;
			if (this.InputHandlerConsumedEvent(evt))
			{
				return;
			}
		}
	}

	// Token: 0x06001C4B RID: 7243 RVA: 0x000BEA6C File Offset: 0x000BCC6C
	private void ShowSelfSelection()
	{
		if (this._selfSelectReticle != null)
		{
			this._selfSelectReticle.transform.position = base.transform.position;
			this._selfSelectReticle.transform.parent = base.transform;
			this._selfSelectReticleComponent.Show();
		}
	}

	// Token: 0x06001C4C RID: 7244 RVA: 0x000BEAC8 File Offset: 0x000BCCC8
	private void HideSelfSelection()
	{
		if (this._selfSelectReticle != null)
		{
			this._selfSelectReticleComponent.Hide();
		}
	}

	// Token: 0x06001C4D RID: 7245 RVA: 0x000BEAE8 File Offset: 0x000BCCE8
	private void CollectAllLootNear(Vector3 position)
	{
		Collider[] array = Physics.OverlapSphere(position, GlobalBalanceData.Instance.selfSelectRadius, 1 << GameEngine.Instance.interactableLayer);
		foreach (Collider collider in array)
		{
			FlippyComponent component = collider.GetComponent<FlippyComponent>();
			ResourceOrbComponent component2 = collider.GetComponent<ResourceOrbComponent>();
			if (component != null)
			{
				component.Interact(base.gameObject);
			}
			if (component2 != null)
			{
				component2.Pickup(this);
			}
		}
	}

	// Token: 0x06001C4E RID: 7246 RVA: 0x000BEB70 File Offset: 0x000BCD70
	private IEnumerator FindTarget()
	{
		for (;;)
		{
			if (EB.Replication.Manager.IsHost && this._characterComponent.IsIdle && this._statsComponent.IsAlive)
			{
				List<Controller> enemies = TeamManager.Instance.GetTeamMembers(eTeamId.Enemy);
				for (int i = 0; i < enemies.Count; i++)
				{
					StatsComponent vitals = enemies[i].gameObject.GetComponent<StatsComponent>();
					if (vitals.IsAlive && this._combatController.IsInCombatRange(enemies[i].gameObject))
					{
						this._targetingComponent.SetAttackTarget(enemies[i].gameObject, true);
						break;
					}
				}
			}
			yield return WaitFor.Get(1f);
		}
		yield break;
	}

	// Token: 0x06001C4F RID: 7247 RVA: 0x000BEB8C File Offset: 0x000BCD8C
	private void OnDeath(GameObject gameObject, GameObject killer, bool isForcedKill)
	{
		if (this._isDead)
		{
			return;
		}
		if (global::PlayerManager.IsLocalPlayer(gameObject))
		{
			if (this.BlockDamage)
			{
				return;
			}
			this._isDead = true;
			DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
			if (dungeonTelemetryManager != null)
			{
				dungeonTelemetryManager.CountDeath();
			}
			FusionAudio.ResetMusic();
			FusionAudio.PostStingerLose();
			base.StartCoroutine(this.DeathCoroutine());
		}
		if (this._isAbilityWaiting)
		{
			this.CancelWaitingAbility();
		}
		if (this._inputHandler != null)
		{
			this._inputHandler.End();
			this._inputHandler = null;
		}
	}

	// Token: 0x06001C50 RID: 7248 RVA: 0x000BEC1C File Offset: 0x000BCE1C
	private void OnAttackedBy(GameObject attacker)
	{
		if (this._targetingComponent.AttackTarget != null)
		{
			return;
		}
		StatsComponent component = attacker.GetComponent<StatsComponent>();
		if (component != null && component.Team.IsEnemy(this._statsComponent.Team) && component.IsCountedAsTarget)
		{
			this._targetingComponent.SetAttackTarget(attacker, false);
		}
	}

	// Token: 0x06001C51 RID: 7249 RVA: 0x000BEC88 File Offset: 0x000BCE88
	private IEnumerator DeathCoroutine()
	{
		UIHierarchyHelper.Instance.EnableUIInteraction(false);
		yield return null;
		MiscInventoryComponent miscInventoryComponent = base.GetComponent<MiscInventoryComponent>();
		int goldGained = miscInventoryComponent.TemporaryGold;
		int xpGained = miscInventoryComponent.TemporaryXP;
		UIWindowingSystem.Instance.CloseAllWindows(true);
		UIHierarchyHelper.Instance.ShowRegularHUD(false, 1f);
		PlayerCameraComponent cam = Camera.main.GetComponent<PlayerCameraComponent>();
		AnimationController anim = base.GetComponent<AnimationController>();
		float zoomStartTime = UnityEngine.Time.time;
		float zoomStartAmount = cam.GetZoomDistance();
		while (anim.IsInTransition() || (anim.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Death
		}) && (double)anim.GetNormalizedTime(0) < 1.0) || cam.GetZoomDistance() > 0f)
		{
			float zoomTime = UnityEngine.Time.time - zoomStartTime;
			float elapsedTimeFraction = Mathf.Min(1f, zoomTime / PlayerController.DEATH_CAM_ZOOM_DURATION);
			float currentZoom = zoomStartAmount - zoomStartAmount * elapsedTimeFraction;
			cam.SetZoomDistance(currentZoom);
			yield return null;
		}
		yield return WaitFor.Get(0.5f);
		UIHierarchyHelper.Instance.EnableUIInteraction(true);
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			if (this.BlockDamage)
			{
				yield break;
			}
			new UIModalDungeonFailureModel
			{
				goldGained = goldGained,
				xpGained = xpGained,
				closeWindowOnAnswer = false,
				action = delegate(eModalButtons result)
				{
					if (result == eModalButtons.Accept || result == eModalButtons.Cancel)
					{
						this.OnRevive();
						UIModalDungeonFailureModel model;
						model.CloseModalWindow();
						UIHierarchyHelper.Instance.ShowRegularHUD(true, 1f);
					}
					else if (result == eModalButtons.Decline)
					{
						UIModalDungeonFailureModel model;
						UIUtils.ShowLoadingScreen(delegate
						{
							model.CloseModalWindow();
							QuestLine questLine;
							DungeonModel forcedDungeon = StoryLogQuery.GetForcedDungeon(out questLine);
							if (forcedDungeon != null)
							{
								GameStateManager.Instance.GetGameState<GameStateDungeon>().FailDungeon(delegate(eResponseCode response)
								{
									GameStateManager.ToDungeon(forcedDungeon, true);
								});
							}
							else
							{
								GameStateManager.ToOverworld(false, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
							}
						}, null, null);
					}
				}
			}.CreateAndShow();
		}
		yield break;
	}

	// Token: 0x06001C52 RID: 7250 RVA: 0x000BECA4 File Offset: 0x000BCEA4
	private IEnumerator ReviveCoroutine()
	{
		PlayerCameraComponent cam = Camera.main.GetComponent<PlayerCameraComponent>();
		float zoomStartTime = UnityEngine.Time.time;
		while (Mathf.Abs(zoomStartTime - UnityEngine.Time.time) <= PlayerController.DEATH_CAM_ZOOM_DURATION)
		{
			float zoomTime = UnityEngine.Time.time - zoomStartTime;
			float elapsedTimeFraction = Mathf.Min(1f, zoomTime / PlayerController.DEATH_CAM_ZOOM_DURATION);
			float currentZoom = GlobalCameraData.Instance.CalculateDefaultZoom() * elapsedTimeFraction;
			cam.SetZoomDistance(currentZoom);
			yield return null;
		}
		yield return WaitFor.Get(PlayerController.REVIVE_TOTAL_DURATION - PlayerController.DEATH_CAM_ZOOM_DURATION);
		this._characterComponent.OnReviveEnded();
		yield break;
	}

	// Token: 0x06001C53 RID: 7251 RVA: 0x000BECC0 File Offset: 0x000BCEC0
	private void OnAbilityButtonEvent(AbilityButtonEvent evt)
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._statsComponent.IsAlive)
		{
			Ability ability = this._abilityComponent.GetAbility(evt.Index);
			if (ability == null || !GameStateManager.Instance.IsInHostileDungeon)
			{
				return;
			}
			if (evt.Type == AbilityButtonEvent.eType.Release)
			{
				if (this._isAbilityWaiting && this._waitingAbilityIndex == evt.Index)
				{
					this.CancelWaitingAbility();
				}
				else
				{
					if (this._inputHandler != null && this._inputHandler.HandleInputEvent(evt))
					{
						return;
					}
					if (!InputHandlerAttribute.Get(ability.Model.inputMode).DoesStartOnButtonPress && this._abilityComponent.IsAvailable(evt.Index) && base.gameObject.GetComponent<ConditionComponent>().CanUseAbilities)
					{
						this.StartAbility(evt.Index, null);
					}
				}
			}
			else if (evt.Type == AbilityButtonEvent.eType.Press)
			{
				if (this._isAbilityWaiting && this._waitingAbilityIndex == evt.Index)
				{
					return;
				}
				if (this._inputHandler != null && this._inputHandler.HandleInputEvent(evt))
				{
					return;
				}
				if (InputHandlerAttribute.Get(ability.Model.inputMode).DoesStartOnButtonPress && this._abilityComponent.IsAvailable(evt.Index) && base.gameObject.GetComponent<ConditionComponent>().CanUseAbilities)
				{
					this.StartAbility(evt.Index, evt);
					if (this._inputHandler != null)
					{
						this._inputHandler.HandleInputEvent(evt);
					}
				}
			}
		}
	}

	// Token: 0x06001C54 RID: 7252 RVA: 0x000BEE6C File Offset: 0x000BD06C
	private bool StartAbilityForGesture(AbilityModel.eGesture gesture, GameEvent evt)
	{
		if (!GameStateManager.Instance.IsInHostileDungeon)
		{
			return false;
		}
		if (base.gameObject.GetComponent<ConditionComponent>().CanUseAbilities)
		{
			int num = this._abilityComponent.AbilityIndexForGesture(gesture);
			Ability ability = this._abilityComponent.GetAbility(num);
			if (ability != null)
			{
				if (ability.State == Ability.eState.Inactive)
				{
					if (!this.ShouldContinueAfterInterruptingAbility())
					{
						return false;
					}
					if (num != -1)
					{
						Ability.eCastResult eCastResult = ability.IsAvailable();
						GestureFeedbackHUDLogic.Instance().Show(eCastResult, evt, ability);
						this.StartAbility(num, evt);
						if (eCastResult == Ability.eCastResult.ResourcesWrongMana && this._onAbilityCastFailureLowMana != null)
						{
							this._onAbilityCastFailureLowMana();
						}
						return eCastResult != Ability.eCastResult.OnCooldown && Ability.eCastResult.ResourcesWrongMana != eCastResult;
					}
					return false;
				}
				else if (ability.State == Ability.eState.OnCooldown)
				{
					GestureFeedbackHUDLogic.Instance().Show(Ability.eCastResult.OnCooldown, evt, ability);
					return false;
				}
			}
		}
		return false;
	}

	// Token: 0x06001C55 RID: 7253 RVA: 0x000BEF48 File Offset: 0x000BD148
	private void StartAbility(int index, GameEvent evt = null)
	{
		if (this._isAbilityWaiting)
		{
			this.CancelWaitingAbility();
		}
		if (!this.ShouldContinueAfterInterruptingAbility())
		{
			return;
		}
		this.StartWaitingAbility(index);
		if (this._inputHandler != null && evt != null)
		{
			this._inputHandler.HandleInputEvent(evt);
		}
	}

	// Token: 0x06001C56 RID: 7254 RVA: 0x000BEF98 File Offset: 0x000BD198
	public void TryAbility(int index)
	{
		if (base.gameObject.GetComponent<ConditionComponent>().CanUseAbilities)
		{
			if (!this.ShouldContinueAfterInterruptingAbility())
			{
				DebugSystem.Log("Couldn't continue after interrupting ability.", LogType.Log);
				return;
			}
			Ability ability = this._abilityComponent.GetAbility(index);
			if (ability == null)
			{
				return;
			}
			Ability.eCastResult eCastResult = ability.IsValidTarget(this._targetingComponent.AttackTarget, this._targetingComponent.SelectedLocation);
			if (eCastResult == Ability.eCastResult.ReadyToCast)
			{
				base.CastAbility(index, this._targetingComponent.AttackTarget, this._targetingComponent.SelectedLocation);
			}
			else if (eCastResult == Ability.eCastResult.TargetOutOfRange)
			{
				DebugSystem.Log("Target out of range, attempting to chase", LogType.Log);
				this.CastWhenWithinRange(index, this._targetingComponent.AttackTarget, this._targetingComponent.SelectedLocation);
			}
			else
			{
				if (eCastResult == Ability.eCastResult.NoPathToTarget)
				{
					DebugSystem.Log("no path to target", LogType.Log);
					return;
				}
				this.StartWaitingAbility(index);
			}
		}
	}

	// Token: 0x06001C57 RID: 7255 RVA: 0x000BF07C File Offset: 0x000BD27C
	private void CastWhenWithinRange(int index, GameObject castTarget, Vector3? castLocation)
	{
		if (this._characterComponent.State != eCharacterState.ChaseCast)
		{
			if (castTarget != null)
			{
				this._targetingComponent.SetAttackTarget(castTarget, true);
			}
			else if (castLocation != null)
			{
				this._targetingComponent.SetMovementTarget(castLocation, true, false);
			}
			this._characterComponent.CastAbilityWhenInRange(this, index);
		}
		this.CancelWaitingAbility();
	}

	// Token: 0x06001C58 RID: 7256 RVA: 0x000BF0E8 File Offset: 0x000BD2E8
	private void StartWaitingAbility(int index)
	{
		DebugSystem.Log("Starting Waiting Ability", LogType.Log);
		Ability ability = this._abilityComponent.GetAbility(index);
		if (!this._abilityComponent.IsAvailable(index))
		{
			if (ability.Model.slotNumber == eSlotNumber.Mobility)
			{
				this.ShowMoveFailedReticle();
				this._targetingComponent.SetMovementTarget(null, true, false);
			}
			return;
		}
		if (this._isAbilityWaiting)
		{
			this.CancelWaitingAbility();
		}
		this._isAbilityWaiting = true;
		this._waitingAbilityIndex = index;
		base.StartPreparingToCast(index);
		this._inputHandler = ability.GetInputHandler();
		if (this._inputHandler != null)
		{
			this._inputHandler.Start(this);
		}
	}

	// Token: 0x06001C59 RID: 7257 RVA: 0x000BF198 File Offset: 0x000BD398
	public void CancelWaitingAbility()
	{
		DebugSystem.Log("Cancelling waiting!", LogType.Log);
		if (this._isAbilityWaiting)
		{
			this.CancelPreparingToCast(this._waitingAbilityIndex);
			if (this._inputHandler != null)
			{
				this._inputHandler.End();
				this._inputHandler = null;
			}
			this._isAbilityWaiting = false;
			this._waitingAbilityIndex = 0;
		}
	}

	// Token: 0x06001C5A RID: 7258 RVA: 0x000BF1F4 File Offset: 0x000BD3F4
	public bool ShouldContinueAfterInterruptingAbility()
	{
		if (this._characterComponent.State != eCharacterState.Casting)
		{
			return true;
		}
		if (this._characterComponent.CanInterruptCasting())
		{
			base.InterruptAbility();
			return true;
		}
		return false;
	}

	// Token: 0x06001C5B RID: 7259 RVA: 0x000BF230 File Offset: 0x000BD430
	public void DropTarget()
	{
		this._targetingComponent.SetAttackTarget(null, true);
	}

	// Token: 0x06001C5C RID: 7260 RVA: 0x000BF240 File Offset: 0x000BD440
	public void FindNewTarget()
	{
		GameObject gameObject;
		if (this._combatController.IsMelee)
		{
			gameObject = this.FindTargetInRadius((float)GlobalBalanceData.Instance.meleeRetargetRange, false, false, false);
		}
		else
		{
			gameObject = this.FindTargetInRadius((float)GlobalBalanceData.Instance.rangedRetargetRange, false, false, false);
		}
		if (gameObject != null && gameObject != this._targetingComponent.AttackTarget)
		{
			this._targetingComponent.SetAttackTarget(gameObject, false);
		}
	}

	// Token: 0x06001C5D RID: 7261 RVA: 0x000BF2C0 File Offset: 0x000BD4C0
	public void UpdateMoveReticleScale(float scale)
	{
		if (this._moveReticle != null)
		{
			this._moveReticle.CreatureScale = scale;
		}
		if (this._attackReticle != null)
		{
			this._attackReticle.CreatureScale = scale;
		}
	}

	// Token: 0x06001C5E RID: 7262 RVA: 0x000BF308 File Offset: 0x000BD508
	private void OnPlayerLeft(Game game, Player player)
	{
		if (LevelOwnerComponent.IsLevelOwner(player))
		{
			LevelOwnerComponent.AssignLevelOwner(base.gameObject);
		}
	}

	// Token: 0x06001C5F RID: 7263 RVA: 0x000BF320 File Offset: 0x000BD520
	private void UpdateAttackReticle(GameObject attackTarget)
	{
		if (!global::PlayerManager.IsLocalPlayer(base.gameObject))
		{
			return;
		}
		if (attackTarget == null)
		{
			GameEngine.Instance.SetOutlineTarget(null, GameEngine.eOutlineColor.EnemyInRange);
			GameEngine.Instance.SetReticleTarget(null);
			this.DisableAttackReticle();
		}
		else
		{
			OverworldEnterLevel component = attackTarget.GetComponent<OverworldEnterLevel>();
			if (component)
			{
				GameEngine.Instance.SetReticleTarget(component.GetClosestInteractionPointTransform(base.transform.position).gameObject);
			}
			else if (attackTarget.GetComponent<BaseStatsComponent>().Team.IsEnemy(this._statsComponent.Team))
			{
				GameEngine.Instance.SetOutlineTarget(attackTarget, GameEngine.eOutlineColor.EnemyInRange);
				if (!this._attackReticle.gameObject.activeSelf)
				{
					this._attackReticle.gameObject.SetActive(true);
					this._attackReticleFX.OnPoolActivate();
				}
				this._attackReticle.transform.parent = attackTarget.transform;
				this._attackReticle.transform.localPosition = Vector3.zero;
				this.PlayAttackDropArrows(attackTarget.transform);
			}
			else
			{
				IInteractable interactable = (IInteractable)attackTarget.GetComponent(typeof(IInteractable));
				if (interactable != null)
				{
					if (interactable.ShouldOutline)
					{
						GameEngine.Instance.SetOutlineTarget(attackTarget, GameEngine.eOutlineColor.Friendly);
					}
					else
					{
						GameEngine.Instance.SetOutlineTarget(null, GameEngine.eOutlineColor.None);
					}
				}
				this.DisableAttackReticle();
			}
		}
	}

	// Token: 0x06001C60 RID: 7264 RVA: 0x000BF488 File Offset: 0x000BD688
	private void DisableAttackReticle()
	{
		if (this._attackReticle.gameObject.activeSelf)
		{
			this._attackReticle.gameObject.SetActive(false);
			this._attackReticleFX.OnPoolDeactivate();
			this._attackReticle.gameObject.transform.parent = null;
		}
	}

	// Token: 0x06001C61 RID: 7265 RVA: 0x000BF4DC File Offset: 0x000BD6DC
	private void UpdateMovementReticle(Vector3? movementTarget)
	{
		if (this._moveReticle == null)
		{
			return;
		}
		if (movementTarget == null)
		{
			this._moveReticle.gameObject.SetActive(false);
			this._moveReticleFX.OnPoolDeactivate();
		}
		else
		{
			if (!this._moveReticle.gameObject.activeSelf)
			{
				this._moveReticle.gameObject.SetActive(true);
				this._moveReticleFX.OnPoolActivate();
			}
			this._moveReticle.transform.position = movementTarget.GetValueOrDefault();
		}
	}

	// Token: 0x06001C62 RID: 7266 RVA: 0x000BF574 File Offset: 0x000BD774
	private void ShowMoveFailedReticle()
	{
		if (this._moveFailedReticle == null || this._moveReticle == null)
		{
			return;
		}
		Vector3 position = this._moveReticle.transform.position;
		this.UpdateMovementReticle(null);
		this._lastMoveFailedUpdate = UnityEngine.Time.time;
		if (!this._moveFailedReticle.activeSelf)
		{
			this._moveFailedReticle.SetActive(true);
			this._moveFailedReticleFX.OnPoolActivate();
		}
		this._moveFailedReticle.transform.position = position;
	}

	// Token: 0x06001C63 RID: 7267 RVA: 0x000BF608 File Offset: 0x000BD808
	private void OnAttackTargetDeath(GameObject killer, bool isForcedKill)
	{
		this.DropTarget();
		this.FindNewTarget();
	}

	// Token: 0x06001C64 RID: 7268 RVA: 0x000BF618 File Offset: 0x000BD818
	private void CancelPreparingToCast(int index)
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.CancelPreparingToCastRPC(index);
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("CancelPreparingToCastRPC", RPCMode.Others, new object[]
				{
					index
				});
			}
		}
	}

	// Token: 0x06001C65 RID: 7269 RVA: 0x000BF670 File Offset: 0x000BD870
	[FusionRPC]
	private void CancelPreparingToCastRPC(int index)
	{
		Ability ability = this._abilityComponent.GetAbility(index);
		if (ability != null)
		{
			ability.CancelPreparingToCast();
		}
		DebugSystem.Log("Cancelling preparing.", LogType.Log);
		this._isAbilityWaiting = false;
		this._waitingAbilityIndex = -1;
	}

	// Token: 0x06001C66 RID: 7270 RVA: 0x000BF6B0 File Offset: 0x000BD8B0
	public GameObject FindFriendInRadius(float radius, bool aroundMovementTarget = false)
	{
		List<GameObject> list = base.FindFriendsInRadius(GameEngine.Instance.playerLayer, radius, (!aroundMovementTarget || base.Targeting.MovementTarget == null) ? null : new Vector3?(base.Targeting.MovementTarget.Value), true);
		return (list.Count <= 0) ? null : list[0];
	}

	// Token: 0x06001C67 RID: 7271 RVA: 0x000BF730 File Offset: 0x000BD930
	public void Preload()
	{
		this._abilityComponent.LoadAndCreateAbilities();
		this._abilityComponent.Preload();
		AbilityComponent component = base.GetComponent<AbilityComponent>();
		AnimationSwapSystem componentInChildren = base.GetComponentInChildren<AnimationSwapSystem>();
		componentInChildren.Preload();
		if (component != null && componentInChildren != null && GameStateManager.Instance.IsInHostileDungeon)
		{
			componentInChildren.PreloadAbilityAnimations(component.GetAbilityInSlot(eSlotNumber.AOE));
			componentInChildren.PreloadAbilityAnimations(component.GetAbilityInSlot(eSlotNumber.Charge));
			componentInChildren.PreloadAbilityAnimations(component.GetAbilityInSlot(eSlotNumber.Mobility));
			componentInChildren.PreloadAbilityAnimations(component.GetAbilityInSlot(eSlotNumber.Ultimate));
		}
	}

	// Token: 0x04001614 RID: 5652
	private const float CYCLE_RANGE = 15f;

	// Token: 0x04001615 RID: 5653
	private const float MOVE_RETICLE_LINGER_TIME = 0.5f;

	// Token: 0x04001616 RID: 5654
	public float discoveryRadius = 15f;

	// Token: 0x04001617 RID: 5655
	public float discoveryInterval = 2f;

	// Token: 0x04001618 RID: 5656
	public int abilityForDragFromPlayerGesture;

	// Token: 0x04001619 RID: 5657
	public static bool autoLootEnabled = true;

	// Token: 0x0400161A RID: 5658
	private bool _isVpadOverriden;

	// Token: 0x0400161B RID: 5659
	private ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x0400161C RID: 5660
	private SpiritInventoryComponent _spiritInventoryComponent;

	// Token: 0x0400161D RID: 5661
	private Player _replicationPlayer;

	// Token: 0x0400161E RID: 5662
	private bool _isDead;

	// Token: 0x0400161F RID: 5663
	private Transform _muzzle;

	// Token: 0x04001620 RID: 5664
	private MoveReticleComponent _moveReticle;

	// Token: 0x04001621 RID: 5665
	private FXPoolable _moveReticleFX;

	// Token: 0x04001622 RID: 5666
	private MoveReticleComponent _attackReticle;

	// Token: 0x04001623 RID: 5667
	private FXPoolable _attackReticleFX;

	// Token: 0x04001624 RID: 5668
	private GameObject _moveFailedReticle;

	// Token: 0x04001625 RID: 5669
	private FXPoolable _moveFailedReticleFX;

	// Token: 0x04001626 RID: 5670
	private GameObject _selfSelectReticle;

	// Token: 0x04001627 RID: 5671
	private FXPoolable _selfSelectReticleFX;

	// Token: 0x04001628 RID: 5672
	private SelfSelectReticleComponent _selfSelectReticleComponent;

	// Token: 0x04001629 RID: 5673
	private GameObject _moveDropPrefab;

	// Token: 0x0400162A RID: 5674
	private GameObject _attackDropPrefab;

	// Token: 0x0400162B RID: 5675
	private float _lastMoveFailedUpdate;

	// Token: 0x0400162C RID: 5676
	private IPlayerInputHandler _inputHandler;

	// Token: 0x0400162D RID: 5677
	private bool _selectingTarget;

	// Token: 0x0400162E RID: 5678
	private List<GameObject> _cycledEnemies = new List<GameObject>();

	// Token: 0x0400162F RID: 5679
	private int _cycleIndex;

	// Token: 0x04001630 RID: 5680
	private GameObject _pixie;

	// Token: 0x04001631 RID: 5681
	private GameObject _gestureFeedback;

	// Token: 0x04001632 RID: 5682
	private GameObject _chatBubbleIcon;

	// Token: 0x04001633 RID: 5683
	private bool _isLocalPlayer;

	// Token: 0x04001634 RID: 5684
	private bool _hasRegisteredController;

	// Token: 0x04001635 RID: 5685
	private bool _canInteract = true;

	// Token: 0x04001636 RID: 5686
	private int _navigationDisabledCounter;

	// Token: 0x04001637 RID: 5687
	private PlayerController.AbilityCastFailureLowManaDelegate _onAbilityCastFailureLowMana;

	// Token: 0x04001638 RID: 5688
	private bool _pauseState;

	// Token: 0x04001639 RID: 5689
	private int _initialPlayerIndex;

	// Token: 0x0400163A RID: 5690
	private eClass _characterClass;

	// Token: 0x0400163B RID: 5691
	private eGender _characterGender;

	// Token: 0x0400163C RID: 5692
	private static readonly float DEATH_CAM_ZOOM_DURATION = 1.2f;

	// Token: 0x0400163D RID: 5693
	private static readonly float REVIVE_TOTAL_DURATION = 2.8f;

	// Token: 0x02000B76 RID: 2934
	// (Invoke) Token: 0x06005914 RID: 22804
	public delegate void AbilityCastFailureLowManaDelegate();
}
