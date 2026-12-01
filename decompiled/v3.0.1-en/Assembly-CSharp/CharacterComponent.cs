using System;
using System.Collections.Generic;
using System.Reflection;
using EB.Replication;
using UnityEngine;

// Token: 0x020002A4 RID: 676
public class CharacterComponent : BaseComponent, IEffectReceiverComponent
{
	// Token: 0x1400001B RID: 27
	// (add) Token: 0x06001607 RID: 5639 RVA: 0x0009FB88 File Offset: 0x0009DD88
	// (remove) Token: 0x06001608 RID: 5640 RVA: 0x0009FBA4 File Offset: 0x0009DDA4
	public event CharacterComponent.CastingHitEventHandler CastingHitEvent;

	// Token: 0x1400001C RID: 28
	// (add) Token: 0x06001609 RID: 5641 RVA: 0x0009FBC0 File Offset: 0x0009DDC0
	// (remove) Token: 0x0600160A RID: 5642 RVA: 0x0009FBDC File Offset: 0x0009DDDC
	public event CharacterComponent.PreparingAnimationEndedHandler PreparingAnimationEnded;

	// Token: 0x1400001D RID: 29
	// (add) Token: 0x0600160B RID: 5643 RVA: 0x0009FBF8 File Offset: 0x0009DDF8
	// (remove) Token: 0x0600160C RID: 5644 RVA: 0x0009FC14 File Offset: 0x0009DE14
	public event CharacterComponent.CastingInterruptHandler CastingInterruptEvent;

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x0600160D RID: 5645 RVA: 0x0009FC30 File Offset: 0x0009DE30
	public ILocomotionComponent LocomotionComponent
	{
		get
		{
			return this._locomotionComponent;
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x0600160E RID: 5646 RVA: 0x0009FC38 File Offset: 0x0009DE38
	// (set) Token: 0x0600160F RID: 5647 RVA: 0x0009FC40 File Offset: 0x0009DE40
	public SpawnerLocationComponent.eConversationTag ConversationTag
	{
		get
		{
			return this._conversationTag;
		}
		set
		{
			this._conversationTag = value;
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06001610 RID: 5648 RVA: 0x0009FC4C File Offset: 0x0009DE4C
	public CharacterModel Model
	{
		get
		{
			return this._characterModel;
		}
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06001611 RID: 5649 RVA: 0x0009FC54 File Offset: 0x0009DE54
	// (set) Token: 0x06001612 RID: 5650 RVA: 0x0009FC5C File Offset: 0x0009DE5C
	public bool UpdateSpeedEachFrame
	{
		get
		{
			return this._updateSpeedEachFrame;
		}
		set
		{
			this._updateSpeedEachFrame = value;
		}
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x06001613 RID: 5651 RVA: 0x0009FC68 File Offset: 0x0009DE68
	public bool IsIdle
	{
		get
		{
			return this._state == eCharacterState.Idle;
		}
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06001614 RID: 5652 RVA: 0x0009FC74 File Offset: 0x0009DE74
	public bool IsBoss
	{
		get
		{
			return this._characterModel.monsterType == eMonsterType.Boss;
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06001615 RID: 5653 RVA: 0x0009FC84 File Offset: 0x0009DE84
	public bool IsMoving
	{
		get
		{
			return this._state == eCharacterState.Move;
		}
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06001616 RID: 5654 RVA: 0x0009FC90 File Offset: 0x0009DE90
	public bool IsAttacking
	{
		get
		{
			return this._state == eCharacterState.AttackTarget || this._state == eCharacterState.ChaseTarget || this._state == eCharacterState.ChaseTargetSlot;
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06001617 RID: 5655 RVA: 0x0009FCB8 File Offset: 0x0009DEB8
	public EffectReceiver EffectReceiver
	{
		get
		{
			return this._effectReceiver;
		}
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06001618 RID: 5656 RVA: 0x0009FCC0 File Offset: 0x0009DEC0
	// (set) Token: 0x06001619 RID: 5657 RVA: 0x0009FCC8 File Offset: 0x0009DEC8
	public eCharacterState State
	{
		get
		{
			return this._state;
		}
		set
		{
			this.ChangeState(value, false);
		}
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x0600161A RID: 5658 RVA: 0x0009FCD4 File Offset: 0x0009DED4
	public AnimationController AnimController
	{
		get
		{
			return this._animationController;
		}
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x0600161B RID: 5659 RVA: 0x0009FCDC File Offset: 0x0009DEDC
	public CharacterStateHandler CurrentHandler
	{
		get
		{
			return this._currentHandler;
		}
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x0600161C RID: 5660 RVA: 0x0009FCE4 File Offset: 0x0009DEE4
	public CombatController CombatController
	{
		get
		{
			return this._combatController;
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x0600161D RID: 5661 RVA: 0x0009FCEC File Offset: 0x0009DEEC
	public CharacterTargetingComponent TargetingComponent
	{
		get
		{
			return this._targetingComponent;
		}
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x0600161E RID: 5662 RVA: 0x0009FCF4 File Offset: 0x0009DEF4
	// (set) Token: 0x0600161F RID: 5663 RVA: 0x0009FCFC File Offset: 0x0009DEFC
	public bool UseAdvancedLocomotionAnimation { get; set; }

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06001620 RID: 5664 RVA: 0x0009FD08 File Offset: 0x0009DF08
	// (set) Token: 0x06001621 RID: 5665 RVA: 0x0009FD10 File Offset: 0x0009DF10
	public float LastMoveCommandTimestamp { get; set; }

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x06001622 RID: 5666 RVA: 0x0009FD1C File Offset: 0x0009DF1C
	public float RvoRadius
	{
		get
		{
			return (!(null != this._characterModel) || !(null != this._controller)) ? 1f : (this._characterModel.rvoRadius * this._controller.SizeScale);
		}
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x06001623 RID: 5667 RVA: 0x0009FD6C File Offset: 0x0009DF6C
	// (set) Token: 0x06001624 RID: 5668 RVA: 0x0009FD74 File Offset: 0x0009DF74
	public List<eSpecialAnimationVariety> RandomAnimations { get; private set; }

	// Token: 0x06001625 RID: 5669 RVA: 0x0009FD80 File Offset: 0x0009DF80
	public static bool IsCharacter(GameObject obj)
	{
		CharacterComponent y = (!(null != obj)) ? null : obj.FusionGetComponent<CharacterComponent>();
		return null != y;
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x0009FDB0 File Offset: 0x0009DFB0
	public static bool IsNPC(GameObject obj)
	{
		CharacterComponent characterComponent = (!(null != obj)) ? null : obj.FusionGetComponent<CharacterComponent>();
		return null != characterComponent && null != characterComponent.Model && characterComponent.Model.isNPC;
	}

	// Token: 0x06001627 RID: 5671 RVA: 0x0009FE04 File Offset: 0x0009E004
	public static GameObject FindCharacter(CharacterModel characterRequired, SpawnerLocationComponent.eConversationTag characterConversationTag = SpawnerLocationComponent.eConversationTag.None)
	{
		if (null == characterRequired)
		{
			return null;
		}
		if (characterRequired.isPlayer)
		{
			PlayerController playerController = PlayerManager.LocalPlayerController();
			if (null != playerController)
			{
				return playerController.gameObject;
			}
		}
		GameObject gameObject = CharacterComponentManager.FindCharacterOfType(characterRequired.GetName(), characterConversationTag);
		if (null != gameObject)
		{
			return gameObject;
		}
		ConversationCharacter conversationCharacter = ConversationCharacter.FindConversationCharacter(characterRequired);
		if (null != conversationCharacter)
		{
			return conversationCharacter.gameObject;
		}
		return null;
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x0009FE7C File Offset: 0x0009E07C
	private void Awake()
	{
		if (CharacterComponent._stateHandlers == null)
		{
			CharacterComponent._stateHandlers = new Dictionary<eCharacterState, Type>();
			Assembly assembly = Assembly.GetAssembly(typeof(CharacterStateHandler));
			foreach (Type type in assembly.GetTypes())
			{
				if (!type.IsAbstract && type.IsSubclassOf(typeof(CharacterStateHandler)))
				{
					CharacterStateHandlerAttribute characterStateHandlerAttribute = (CharacterStateHandlerAttribute)type.GetCustomAttributes(typeof(CharacterStateHandlerAttribute), false)[0];
					CharacterComponent._stateHandlers.Add(characterStateHandlerAttribute.handledState, type);
				}
			}
		}
		this._animator = base.GetComponentInChildren<Animator>();
		this._controller = base.gameObject.FusionGetComponent<Controller>();
		if (this._controller is EnemyController)
		{
			((EnemyController)this._controller).onDestroy += this.OnEnemyKilled;
		}
		this._combatController = base.gameObject.FusionGetComponent<CombatController>();
		this._viewRPC = base.FindReplicationViewForComponent<CharacterComponent>();
		StatsComponent statsComponent = base.gameObject.FusionGetComponent<StatsComponent>();
		if (statsComponent != null)
		{
			statsComponent.onDeath += this.OnDeath;
		}
		this._effectReceiver = new EffectReceiver(base.gameObject);
		this._conditionComponent = base.gameObject.FusionGetComponent<ConditionComponent>();
		this._targetingComponent = base.gameObject.FusionGetComponent<CharacterTargetingComponent>();
		this._animationController = base.gameObject.FusionGetComponent<AnimationController>();
		this._locomotionComponent = (ILocomotionComponent)base.GetComponent(typeof(ILocomotionComponent));
		if (this._locomotionComponent != null)
		{
			this._locomotionComponent.Initialize();
		}
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x000A0020 File Offset: 0x0009E220
	public void OnSpawn(CharacterModel model, GameObject skinnedRigPrefabInstance, int spawnAnimationIndex, bool playSpawnEffect, CharacterTuningData tuningData, bool shouldReplicateSpawnEvent)
	{
		this._animator = skinnedRigPrefabInstance.FusionGetComponent<Animator>();
		if (this._animator == null)
		{
			DebugSystem.Log("Failed to find animator on rigged prefab: searching for animator in children", "CharacterComponent", LogType.Warning);
			this._animator = skinnedRigPrefabInstance.GetComponentInChildren<Animator>();
		}
		this._animationController.Initialize(this._animator);
		this._animationController.OnAnimationEvent += this.OnAnimationEvent;
		this._animationController.OnEffectEvent += this.OnAnimationEffectEvent;
		if (this._conditionComponent != null)
		{
			this._conditionComponent.Initialize(model, this._animator);
		}
		if (null != this._characterModel)
		{
			CharacterComponentManager.RemoveCharacter(this, this._characterModel);
		}
		this._characterModel = model;
		CharacterComponentManager.AddCharacter(this, this._characterModel);
		if (this._combatController != null)
		{
			this._combatController.SetAutoAttack(this._characterModel.autoAttack);
		}
		if (this._statsComponent == null)
		{
			this._statsComponent = base.GetComponent<StatsComponent>();
		}
		if (this._characterModel.team == eTeamId.Interactable)
		{
			if (base.GetComponent<InteractableComponent>() == null)
			{
				base.gameObject.AddComponent<InteractableComponent>();
			}
			if (this._statsComponent != null)
			{
				(this._statsComponent as NPCStatsComponent).OnSpawn();
			}
		}
		if (this._locomotionComponent != null)
		{
			this._locomotionComponent.MaxSpeed = ((!(this._statsComponent != null)) ? ((GameStateManager.Instance.State != eGameState.Overworld) ? model.speed : model.overworldSpeed) : this._statsComponent.MovementSpeed.Value);
			this._locomotionComponent.Enabled = true;
			this._locomotionComponent.OnSpawn(this._characterModel);
		}
		if (this._statsComponent != null)
		{
			this._statsComponent.Initialize(this._characterModel, tuningData);
		}
		if (this._characterModel.characterStateAudioTriggers.Count > 0)
		{
			this._characterSoundComponent = base.gameObject.GetComponent<CharacterSoundComponent>();
			if (this._characterSoundComponent == null)
			{
				this._characterSoundComponent = base.gameObject.AddComponent<CharacterSoundComponent>();
			}
			this._characterSoundComponent.Initialize(this._characterModel);
		}
		else
		{
			this._characterSoundComponent = null;
		}
		Collider component = base.GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = true;
			if (component is BoxCollider)
			{
				BoxCollider boxCollider = component as BoxCollider;
				boxCollider.size = new Vector3(1.75f, 1.75f, 1.75f) * this._characterModel.CharacterRadiusNormalized + new Vector3(0f, this._characterModel.heightOffset, 0f);
				boxCollider.center = new Vector3(0f, boxCollider.size.y / 2f, 0f);
			}
		}
		this._rvoController = base.GetComponent<RVOController>();
		if (this._rvoController != null)
		{
			this._rvoController.radius = this.RvoRadius;
			this._controller.onSizeChanged += this.OnSizeChanged;
		}
		RotationController component2 = base.GetComponent<RotationController>();
		if (component2 != null)
		{
			component2.OnSpawn();
		}
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			OnSpawnEvent onSpawnEvent = new OnSpawnEvent(base.gameObject);
			onSpawnEvent.ShouldReplicate = shouldReplicateSpawnEvent;
			EventManager.instance.Raise(onSpawnEvent);
		}
		EffectModel effect = this._characterModel.onSpawnEffects.GetCurrent().effect;
		if (playSpawnEffect && effect != null)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.gameObject, base.gameObject, null);
			effect.CreateAndCast(base.gameObject, base.gameObject, effectContext);
		}
		if (model.isHologram)
		{
			GameUtils.SetShaderRecursive(skinnedRigPrefabInstance.transform, "Bundles/CharacterCore/Lambert/Character - Diffuse Hologram");
		}
		else if (null == base.GetComponent<Selectable>() && this._characterModel.team == eTeamId.Interactable)
		{
			base.gameObject.AddComponent<Selectable>();
		}
		this.ChangeState(eCharacterState.Idle, false);
	}

	// Token: 0x0600162A RID: 5674 RVA: 0x000A0470 File Offset: 0x0009E670
	public void SetUseRandomIdleAnimations(List<eSpecialAnimationVariety> specialAnimations)
	{
		this.RandomAnimations = specialAnimations;
	}

	// Token: 0x0600162B RID: 5675 RVA: 0x000A047C File Offset: 0x0009E67C
	private void OnSizeChanged(float newSize)
	{
		this._rvoController.radius = this.RvoRadius;
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x000A0490 File Offset: 0x0009E690
	private void ChangeState(eCharacterState newState, bool ignoreDeath = false)
	{
		if (!ignoreDeath && this._state == eCharacterState.Death && !this._statsComponent.IsAlive)
		{
			return;
		}
		eCharacterState state = this._state;
		this._state = newState;
		if (this._currentHandler != null && !this._currentHandler.IsFinished)
		{
			CharacterStateHandler currentHandler = this._currentHandler;
			this._currentHandler.End(newState);
			if (currentHandler != this._currentHandler)
			{
				CodeObjectManager.GetCharacterStateManager(this._currentHandler.GetType()).Destroy(currentHandler);
				return;
			}
			CodeObjectManager.GetCharacterStateManager(this._currentHandler.GetType()).Destroy(this._currentHandler);
		}
		Type t = CharacterComponent._stateHandlers[this.State];
		this._currentHandler = (CharacterStateHandler)CodeObjectManager.GetCharacterStateManager(t).GetNext();
		this._currentHandler.Controller = this._controller;
		this._currentHandler.AnimController = this._animationController;
		this._currentHandler.Stats = this._statsComponent;
		this._currentHandler.Locomotion = this.LocomotionComponent;
		this._currentHandler.Combat = this._combatController;
		this._currentHandler.ViewRPC = this._viewRPC;
		this._currentHandler.EffectReceiver = this._effectReceiver;
		this._currentHandler.Conditions = this._conditionComponent;
		this._currentHandler.Targeting = this._targetingComponent;
		this._currentHandler.Character = this;
		this._currentHandler.Begin(state);
		this._animationController.SetPlaybackSpeed(1f);
		if (this._characterSoundComponent != null)
		{
			this._characterSoundComponent.ChangeState(newState);
		}
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x000A0640 File Offset: 0x0009E840
	public T GetStateHandler<T>() where T : CharacterStateHandler
	{
		if (this._currentHandler is T)
		{
			return (T)((object)this._currentHandler);
		}
		return (T)((object)null);
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x000A0670 File Offset: 0x0009E870
	public void OnAnimationEvent(eAnimationEvent animEvent)
	{
		if (this._currentHandler != null)
		{
			this._currentHandler.OnAnimationEvent(animEvent);
		}
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x000A068C File Offset: 0x0009E88C
	private void OnEnable()
	{
		CharacterComponentManager.AddCharacter(this, this._characterModel);
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Clear();
		}
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x000A06BC File Offset: 0x0009E8BC
	private void OnDisable()
	{
		if (this._statsComponent != null && this._statsComponent.GetEffectReceiver() != null)
		{
			this._statsComponent.GetEffectReceiver().Clear();
		}
		CharacterComponentManager.RemoveCharacter(this, this._characterModel);
		if (this._currentHandler != null)
		{
			this._currentHandler.End(eCharacterState.Idle);
			CodeObjectManager.GetCharacterStateManager(this._currentHandler.GetType()).Destroy(this._currentHandler);
			this._currentHandler = null;
		}
	}

	// Token: 0x06001631 RID: 5681 RVA: 0x000A0740 File Offset: 0x0009E940
	private void Update()
	{
		if (this._combatController != null)
		{
			this._combatController.UpdateController();
		}
		if (this._currentHandler != null && !this._currentHandler.IsFinished)
		{
			this._currentHandler.EarlyUpdate();
			this._currentHandler.Update();
		}
	}

	// Token: 0x06001632 RID: 5682 RVA: 0x000A079C File Offset: 0x0009E99C
	public void IssueMoveCommand(Vector3 position)
	{
		if (this._currentHandler != null && this._currentHandler.TryMove(position))
		{
			this._currentHandler.IssueMoveCommand(position);
		}
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x000A07D4 File Offset: 0x0009E9D4
	public void IssueAttackCommand(GameObject target)
	{
		if (this._currentHandler != null)
		{
			this._currentHandler.IssueAttackCommand(target);
		}
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x000A07F0 File Offset: 0x0009E9F0
	public void Stop()
	{
		if (this.State != eCharacterState.Idle)
		{
			this.State = eCharacterState.Idle;
			this.LocomotionComponent.Stop();
		}
	}

	// Token: 0x06001635 RID: 5685 RVA: 0x000A0810 File Offset: 0x0009EA10
	public void StartCasting(Ability ability, int animationClip, bool isComplex = false)
	{
		if (!this._animationController.IsDesiredState(eCharacterStateCommand.Casting))
		{
			this.State = eCharacterState.Casting;
			if (this.State == eCharacterState.Casting)
			{
				this.GetStateHandler<CastingStateHandler>().StartCasting(ability, animationClip, isComplex);
			}
		}
	}

	// Token: 0x06001636 RID: 5686 RVA: 0x000A0850 File Offset: 0x0009EA50
	public void EndCasting(Ability ability)
	{
		if (this._animationController.IsDesiredState(eCharacterStateCommand.Casting) && this.State == eCharacterState.Casting)
		{
			CastingStateHandler castingStateHandler = (CastingStateHandler)this._currentHandler;
			if (castingStateHandler.Ability == ability)
			{
				castingStateHandler.EndCasting();
			}
		}
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x000A0898 File Offset: 0x0009EA98
	public bool IsCasting(Ability ability)
	{
		if (this.State == eCharacterState.Casting)
		{
			CastingStateHandler castingStateHandler = (CastingStateHandler)this._currentHandler;
			return castingStateHandler.Ability == ability;
		}
		return false;
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x000A08C8 File Offset: 0x0009EAC8
	public bool CanInterruptCasting()
	{
		CastingStateHandler stateHandler = this.GetStateHandler<CastingStateHandler>();
		return stateHandler == null || stateHandler.CanInterruptAbilityAnimation;
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x000A08EC File Offset: 0x0009EAEC
	public void InterruptCasting()
	{
		if (this.State == eCharacterState.Casting)
		{
			this.GetStateHandler<CastingStateHandler>().InterruptCasting(eCharacterState.Move);
		}
		if (this.CastingInterruptEvent != null)
		{
			this.CastingInterruptEvent();
		}
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x000A0928 File Offset: 0x0009EB28
	public void FireCastingHitEvent()
	{
		if (this.CastingHitEvent != null)
		{
			this.CastingHitEvent();
		}
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x000A0940 File Offset: 0x0009EB40
	public AutoAttackModel StartChargeAttack(GameObject target, ChargeAttackInputHandler inputHandler)
	{
		ReplicationView component = target.GetComponent<ReplicationView>();
		this.StartChargeAttackRPC(component.viewId);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("StartChargeAttackRPC", RPCMode.Others, new object[]
			{
				component.viewId
			});
		}
		return this._combatController.GetCurrentAttack();
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x000A09A4 File Offset: 0x0009EBA4
	public void FireChargeAttack(float heldAmount)
	{
		this.FireChargeAttackRPC(heldAmount);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("FireChargeAttackRPC", RPCMode.Others, new object[]
			{
				heldAmount
			});
		}
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x000A09EC File Offset: 0x0009EBEC
	public void FaceToward(Vector3 pos, bool instant = false)
	{
		this._currentHandler.FaceToward(pos, instant);
	}

	// Token: 0x0600163E RID: 5694 RVA: 0x000A09FC File Offset: 0x0009EBFC
	public void CastAbilityWhenInRange(PlayerController playerController, int abilityIndex)
	{
		this.State = eCharacterState.ChaseCast;
		ChaseCastStateHandler stateHandler = this.GetStateHandler<ChaseCastStateHandler>();
		if (stateHandler != null)
		{
			stateHandler.SetWaitingAbility(playerController, abilityIndex);
		}
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x000A0A28 File Offset: 0x0009EC28
	public void Interact(AnimatedInteractableComponent interactable)
	{
		this.State = eCharacterState.Interact;
		InteractStateHandler stateHandler = this.GetStateHandler<InteractStateHandler>();
		if (stateHandler != null)
		{
			stateHandler.Interactable = interactable;
		}
	}

	// Token: 0x06001640 RID: 5696 RVA: 0x000A0A54 File Offset: 0x0009EC54
	public void Dodge(Vector3 position, eCharacterStateCommand dodgeAnim)
	{
		this.State = eCharacterState.Dodge;
		DodgeStateHandler stateHandler = this.GetStateHandler<DodgeStateHandler>();
		if (stateHandler != null)
		{
			stateHandler.Initialize(position, dodgeAnim);
		}
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x000A0A80 File Offset: 0x0009EC80
	public EffectReceiver GetEffectReceiver()
	{
		return this._effectReceiver;
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x000A0A88 File Offset: 0x0009EC88
	public void SendPreparingAnimationEnded()
	{
		if (this.PreparingAnimationEnded != null)
		{
			this.PreparingAnimationEnded();
		}
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x000A0AA0 File Offset: 0x0009ECA0
	private void OnDeath(GameObject gameObject, GameObject killer, bool isForcedKill)
	{
		this.State = eCharacterState.Death;
		gameObject.FusionGetComponent<Collider>().enabled = false;
		this._locomotionComponent.Enabled = false;
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Clear();
		}
		EffectModel effect = this._characterModel.onDeathEffects.GetCurrent().effect;
		if (effect != null && !isForcedKill)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(gameObject, gameObject, null);
			effectContext.AddObject("Killer", killer);
			if (killer != null)
			{
				effectContext.OriginPosition = killer.transform.position;
			}
			effect.CreateAndCast(gameObject, gameObject, effectContext);
		}
		if (this._conditionComponent != null)
		{
			this._conditionComponent.Clear();
		}
		if (this._statsComponent != null)
		{
			this._statsComponent.ClearAllStatsModifiers();
		}
		if (!isForcedKill)
		{
			DungeonStatsCollector.Instance.AddKill(killer);
		}
		QuestManager.Instance().OnDeath(gameObject);
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x000A0BA4 File Offset: 0x0009EDA4
	public void OnAnimationHitEvent(int i)
	{
		Debug.LogWarning("Received animation hit event");
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x000A0BB0 File Offset: 0x0009EDB0
	public void OnAnimationEffectEvent(int index)
	{
		this._statsComponent.ProcManager.FireEvent(ProcEvent.eType.AnimationEvent, base.gameObject, base.gameObject, (float)index);
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x000A0BE0 File Offset: 0x0009EDE0
	public void OnShowWeaponEvent()
	{
		if (this._hiddenWeapons != null && this._hiddenWeapons.Count > 0)
		{
			for (int i = 0; i < this._hiddenWeapons.Count; i++)
			{
				if (this._hiddenWeapons[i] != null)
				{
					this._hiddenWeapons[i].enabled = true;
				}
			}
			this._hiddenWeapons.Clear();
		}
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x000A0C5C File Offset: 0x0009EE5C
	public void OnHideWeaponEvent()
	{
		if (this._hiddenWeapons == null || this._hiddenWeapons.Count == 0)
		{
			List<Renderer> weaponRenderersForCharacter = GameUtils.GetWeaponRenderersForCharacter(this._controller);
			if (weaponRenderersForCharacter.Count > 0)
			{
				if (this._hiddenWeapons == null)
				{
					this._hiddenWeapons = new List<Renderer>();
				}
				EquipmentSwapSystem componentInChildren = base.GetComponentInChildren<EquipmentSwapSystem>();
				for (int i = 0; i < weaponRenderersForCharacter.Count; i++)
				{
					Renderer renderer = weaponRenderersForCharacter[i];
					if (null != renderer && renderer.enabled && (componentInChildren == null || !componentInChildren.IsEquipmentSuperficial(renderer.gameObject)))
					{
						renderer.enabled = false;
						if (!this._hiddenWeapons.Contains(renderer))
						{
							this._hiddenWeapons.Add(renderer);
						}
					}
				}
			}
		}
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x000A0D30 File Offset: 0x0009EF30
	private void OnEnemyKilled(EnemyController destroyed)
	{
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Clear();
		}
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x000A0D48 File Offset: 0x0009EF48
	public void OnRevive()
	{
		this.OnReviveRPC();
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("OnReviveRPC", RPCMode.Others, new object[0]);
		}
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x000A0D84 File Offset: 0x0009EF84
	public void OnReviveEnded()
	{
		if (this._reviveVFX != null)
		{
			ObjectManager.instance.DestroyManagedObject(this._reviveVFX, 0f, false);
			this._reviveVFX = null;
		}
		this.OnReviveEndedRPC();
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("OnReviveEndedRPC", RPCMode.Others, new object[0]);
		}
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x000A0DF0 File Offset: 0x0009EFF0
	[FusionRPC]
	private void OnReviveEndedRPC()
	{
		this._statsComponent.ReviveFromRPC();
		base.GetComponent<Collider>().enabled = true;
		this._locomotionComponent.Enabled = true;
		this._statsComponent.ApplyPassives();
		AbilityComponent abilityComponent = this._controller.AbilityComponent;
		if (abilityComponent != null)
		{
			abilityComponent.ApplyPassives();
			abilityComponent.RefreshAbilitiesCooldown();
		}
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x000A0E50 File Offset: 0x0009F050
	[FusionRPC]
	private void OnReviveRPC()
	{
		this.ChangeState(eCharacterState.Idle, true);
		this._targetingComponent.SetAttackTarget(null, true);
		this._reviveVFX = (GameObject)ObjectManager.instance.GetNext("Bundles/VFX/FX_reviveHalo", base.gameObject.transform.position, Quaternion.identity, string.Empty);
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x000A0EA8 File Offset: 0x0009F0A8
	[FusionRPC]
	private void StartChargeAttackRPC(ViewId viewId)
	{
		GameObject objectFromViewId = Manager.GetObjectFromViewId(viewId);
		this.State = eCharacterState.ChargeAttack;
		this.GetStateHandler<ChargeAttackStateHandler>().BeginChargeAttack(objectFromViewId);
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x000A0ED0 File Offset: 0x0009F0D0
	[FusionRPC]
	private void FireChargeAttackRPC(float timeHeld)
	{
		if (this.State == eCharacterState.ChargeAttack)
		{
			ChargeAttackStateHandler stateHandler = this.GetStateHandler<ChargeAttackStateHandler>();
			stateHandler.Fire(timeHeld);
		}
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x000A0EF8 File Offset: 0x0009F0F8
	public void ClearViewRPC()
	{
		this._viewRPC = null;
	}

	// Token: 0x04001244 RID: 4676
	private eCharacterState _state;

	// Token: 0x04001245 RID: 4677
	private Animator _animator;

	// Token: 0x04001246 RID: 4678
	private Controller _controller;

	// Token: 0x04001247 RID: 4679
	private AnimationController _animationController;

	// Token: 0x04001248 RID: 4680
	private StatsComponent _statsComponent;

	// Token: 0x04001249 RID: 4681
	private ILocomotionComponent _locomotionComponent;

	// Token: 0x0400124A RID: 4682
	private CombatController _combatController;

	// Token: 0x0400124B RID: 4683
	private ReplicationView _viewRPC;

	// Token: 0x0400124C RID: 4684
	private CharacterModel _characterModel;

	// Token: 0x0400124D RID: 4685
	private EffectReceiver _effectReceiver;

	// Token: 0x0400124E RID: 4686
	private ConditionComponent _conditionComponent;

	// Token: 0x0400124F RID: 4687
	private CharacterTargetingComponent _targetingComponent;

	// Token: 0x04001250 RID: 4688
	private CharacterSoundComponent _characterSoundComponent;

	// Token: 0x04001251 RID: 4689
	private RVOController _rvoController;

	// Token: 0x04001252 RID: 4690
	private GameObject _moveReticle;

	// Token: 0x04001253 RID: 4691
	private GameObject _attackReticle;

	// Token: 0x04001254 RID: 4692
	private GameObject _reviveVFX;

	// Token: 0x04001255 RID: 4693
	private bool _updateSpeedEachFrame = true;

	// Token: 0x04001256 RID: 4694
	private CharacterStateHandler _currentHandler;

	// Token: 0x04001257 RID: 4695
	private static Dictionary<eCharacterState, Type> _stateHandlers;

	// Token: 0x04001258 RID: 4696
	private List<Renderer> _hiddenWeapons;

	// Token: 0x04001259 RID: 4697
	private SpawnerLocationComponent.eConversationTag _conversationTag;

	// Token: 0x02000B52 RID: 2898
	// (Invoke) Token: 0x06005884 RID: 22660
	public delegate void CastingHitEventHandler();

	// Token: 0x02000B53 RID: 2899
	// (Invoke) Token: 0x06005888 RID: 22664
	public delegate void PreparingAnimationEndedHandler();

	// Token: 0x02000B54 RID: 2900
	// (Invoke) Token: 0x0600588C RID: 22668
	public delegate void CastingInterruptHandler();
}
