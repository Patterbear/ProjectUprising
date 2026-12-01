using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x020001D0 RID: 464
public class Ability
{
	// Token: 0x06001002 RID: 4098 RVA: 0x000837F0 File Offset: 0x000819F0
	public Ability(AbilityModel abilityModel, GameObject owner, int index)
	{
		this._model = abilityModel;
		this._owner = owner;
		this._index = index;
		this._cooldown = this._model.cooldown;
		if (this._model.startingCooldown > 0f)
		{
			this.ForceCooldown();
			this._cooldownAtCast = this._model.startingCooldown;
		}
		abilityModel.PreloadEffects();
		Controller component = this._owner.GetComponent<Controller>();
		this._statsComponent = component.Stats;
		this._locomotionComponent = this._owner.GetComponent<LocomotionComponentAPP>();
		this._combatController = component.CombatController;
		this._animController = this._owner.GetComponent<AnimationController>();
		if (AudioHierarchyHelper.Instance != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			AudioHierarchyHelper.Instance.LoadLevelSounds(abilityModel.audioPrefab.Value as GameObject, abilityModel.audioLocation.Value);
		}
	}

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06001004 RID: 4100 RVA: 0x00083918 File Offset: 0x00081B18
	// (remove) Token: 0x06001005 RID: 4101 RVA: 0x00083934 File Offset: 0x00081B34
	protected event Ability.EffectEventHandler OnEffectEvent;

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06001006 RID: 4102 RVA: 0x00083950 File Offset: 0x00081B50
	public GameObject Owner
	{
		get
		{
			return this._owner;
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x06001007 RID: 4103 RVA: 0x00083958 File Offset: 0x00081B58
	public StatsComponent OwnerStats
	{
		get
		{
			return this._statsComponent;
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06001008 RID: 4104 RVA: 0x00083960 File Offset: 0x00081B60
	public AnimationController OwnerAnimController
	{
		get
		{
			return this._animController;
		}
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x06001009 RID: 4105 RVA: 0x00083968 File Offset: 0x00081B68
	public LocomotionComponentAPP OwnerLocomotion
	{
		get
		{
			return this._locomotionComponent;
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x0600100A RID: 4106 RVA: 0x00083970 File Offset: 0x00081B70
	public AbilityModel Model
	{
		get
		{
			return this._model;
		}
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x0600100B RID: 4107 RVA: 0x00083978 File Offset: 0x00081B78
	// (set) Token: 0x0600100C RID: 4108 RVA: 0x00083980 File Offset: 0x00081B80
	public AbilityButtonLogic ButtonComponent
	{
		get
		{
			return this._buttonComponent;
		}
		set
		{
			this._buttonComponent = value;
			if (this._buttonComponent != null)
			{
				this._buttonComponent.Index = this._index;
				if (this._model != null)
				{
					this._buttonComponent.SetSprite(this._model.BackgroundIconPath);
					this._buttonComponent.SetUnequipped(true);
					this._buttonComponent.MeetsRequirements = this.MeetsRequirements;
				}
			}
		}
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x0600100D RID: 4109 RVA: 0x000839FC File Offset: 0x00081BFC
	public Ability.eState State
	{
		get
		{
			return this._state;
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x0600100E RID: 4110 RVA: 0x00083A04 File Offset: 0x00081C04
	public bool IsActive
	{
		get
		{
			return this._state == Ability.eState.Casting || this._state == Ability.eState.InProgress || this._state == Ability.eState.ReadyToCast || this._state == Ability.eState.WindDown;
		}
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x0600100F RID: 4111 RVA: 0x00083A44 File Offset: 0x00081C44
	public bool IsBusy
	{
		get
		{
			return this.IsActive || this._state == Ability.eState.OnCooldown;
		}
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x06001010 RID: 4112 RVA: 0x00083A60 File Offset: 0x00081C60
	public bool CanFire
	{
		get
		{
			return this._state == Ability.eState.Inactive || this._state == Ability.eState.PreparingToCast || this._state == Ability.eState.Casting || this._state == Ability.eState.InProgress;
		}
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x06001011 RID: 4113 RVA: 0x00083A94 File Offset: 0x00081C94
	public int Index
	{
		get
		{
			return this._index;
		}
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06001012 RID: 4114 RVA: 0x00083A9C File Offset: 0x00081C9C
	// (set) Token: 0x06001013 RID: 4115 RVA: 0x00083AA4 File Offset: 0x00081CA4
	public float Cooldown { get; private set; }

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06001014 RID: 4116 RVA: 0x00083AB0 File Offset: 0x00081CB0
	public GameObject RequestedTarget
	{
		get
		{
			return this._requestedTarget;
		}
	}

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x06001015 RID: 4117 RVA: 0x00083AB8 File Offset: 0x00081CB8
	public Vector3? RequestedPosition
	{
		get
		{
			return this._requestedPosition;
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x06001016 RID: 4118 RVA: 0x00083AC0 File Offset: 0x00081CC0
	public Vector3 AimDirection
	{
		get
		{
			return this._aimDirection;
		}
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x00083AC8 File Offset: 0x00081CC8
	public void UnloadSounds()
	{
		if (AudioHierarchyHelper.Instance != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			AudioHierarchyHelper.Instance.UnloadLevelSounds(this._model.audioPrefab.Value as GameObject);
		}
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x00083B14 File Offset: 0x00081D14
	public void Reset()
	{
		this.ClearTargets();
		this._state = Ability.eState.Inactive;
	}

	// Token: 0x06001019 RID: 4121 RVA: 0x00083B24 File Offset: 0x00081D24
	public void HighlightCooldown()
	{
		if (this._buttonComponent)
		{
			this._buttonComponent.HighlightCooldown();
		}
	}

	// Token: 0x0600101A RID: 4122 RVA: 0x00083B44 File Offset: 0x00081D44
	public bool IsInRange(GameObject target)
	{
		return this._combatController.IsInCombatRange(target, this._model.range);
	}

	// Token: 0x0600101B RID: 4123 RVA: 0x00083B60 File Offset: 0x00081D60
	public bool IsInRange(Vector3 position)
	{
		float distSqXZ = GameUtils.GetDistSqXZ(this._owner.transform.position, position);
		return distSqXZ < this._model.range * this._model.range;
	}

	// Token: 0x0600101C RID: 4124 RVA: 0x00083BA0 File Offset: 0x00081DA0
	public void CastPassiveEffects(GameObject target)
	{
		if (this.Model.passiveEffects != null && GameStateManager.Instance.IsInDungeon)
		{
			this.EndPassiveEffects();
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(target, target, this);
			this.Model.passiveEffects.CreateAndCast(target, target, effectContext);
		}
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x00083BFC File Offset: 0x00081DFC
	public void EndPassiveEffects()
	{
		if (this.Model.passiveEffects != null)
		{
			this.SendEffectEvent(eEffectEvent.EndPassives);
		}
	}

	// Token: 0x0600101E RID: 4126 RVA: 0x00083C20 File Offset: 0x00081E20
	public Ability.eCastResult Cast(GameObject target, Vector3? position)
	{
		Ability.eCastResult eCastResult = this.CanBeCasted(target, position);
		if (eCastResult == Ability.eCastResult.ReadyToCast)
		{
			if (this._state == Ability.eState.PreparingToCast)
			{
				this.EndPreparingToCast();
			}
			this.SendEffectEvent(eEffectEvent.AbilityCastingStart);
			if (PlayerManager.IsLocalPlayer(this.Owner))
			{
				EventManager.instance.Raise(new QuestPlayerAbilityCastEvent(this.Model));
				DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
				if (dungeonTelemetryManager != null)
				{
					dungeonTelemetryManager.CountAbilityUsed(this.Model);
				}
			}
			this._requestedTarget = target;
			this._requestedPosition = position;
			this._actualDuration = 0f;
			this._hasHitCast = false;
			this.Cooldown = this._cooldown;
			CharacterComponent component = this._owner.GetComponent<CharacterComponent>();
			component.CastingInterruptEvent += this.OnCastingInterruptEvent;
			component.CastingHitEvent += this.OnAnimationHitEvent;
			this._state = Ability.eState.ReadyToCast;
		}
		return eCastResult;
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x00083CF8 File Offset: 0x00081EF8
	public Ability.eCastResult ApplyHitEffects(GameObject target, Vector3? position)
	{
		if (this._state == Ability.eState.Casting || this._state == Ability.eState.InProgress || this._state == Ability.eState.WindDown)
		{
			Ability.eCastResult eCastResult = this.IsValidTarget(target, position);
			if (eCastResult == Ability.eCastResult.ReadyToCast)
			{
				this._actualDuration = Time.time - this._castTimestamp;
				this._requestedTarget = target;
				this._requestedPosition = position;
				this.SendEffectEvent(eEffectEvent.AbilityHitEvent);
				this.CastEffectModel(this._model.hitEffectModel);
			}
			return eCastResult;
		}
		return Ability.eCastResult.NotReady;
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x00083D78 File Offset: 0x00081F78
	public void Update()
	{
		switch (this._state)
		{
		case Ability.eState.Inactive:
			this.UpdateInactive();
			break;
		case Ability.eState.ReadyToCast:
			this.UpdateReadyToCast();
			break;
		case Ability.eState.Casting:
			this.UpdateCasting();
			break;
		case Ability.eState.InProgress:
			this.UpdateInProgress();
			break;
		case Ability.eState.OnCooldown:
			this.UpdateOnCooldown();
			break;
		case Ability.eState.PreparingToCast:
			this.UpdatePreparingToCast();
			break;
		case Ability.eState.WindDown:
			this.UpdateWindDown();
			break;
		}
		this.ApplyTintToButton();
		this._actualDuration = Time.time - this._castTimestamp;
		if (this._context != null)
		{
			this._context["ActualDuration"] = new float?(this._actualDuration);
		}
		if (this.IsActive && this.Model.slotNumber == eSlotNumber.Charge && this._targetingComponent != null && this._targets.Count > 0 && !this._targets.Contains(this._targetingComponent.AttackTarget))
		{
			HashSet<GameObject>.Enumerator enumerator = this._targets.GetEnumerator();
			enumerator.MoveNext();
			if (enumerator.Current != null)
			{
				this._targetingComponent.SetAttackTarget(enumerator.Current, false);
			}
		}
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x00083ED0 File Offset: 0x000820D0
	public Ability.eCastResult IsAvailable()
	{
		this._targetingComponent = (this._targetingComponent ?? this.Owner.GetComponent<CharacterTargetingComponent>());
		GameObject attackTarget = this._targetingComponent.AttackTarget;
		return this.IsAvailable(attackTarget, null);
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x06001022 RID: 4130 RVA: 0x00083F18 File Offset: 0x00082118
	public bool MeetsRequirements
	{
		get
		{
			return this._owner.GetComponent<AbilityComponent>().MeetsAbilityWeaponRequirements(this.Model);
		}
	}

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x06001023 RID: 4131 RVA: 0x00083F30 File Offset: 0x00082130
	public bool CharacterCanCast
	{
		get
		{
			ConditionComponent component = this._owner.GetComponent<ConditionComponent>();
			return component == null || component.CanUseAbilities;
		}
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x00083F60 File Offset: 0x00082160
	public Ability.eCastResult IsAvailable(GameObject target, Vector3? position)
	{
		if (this._state == Ability.eState.OnCooldown)
		{
			return Ability.eCastResult.OnCooldown;
		}
		if (this._state == Ability.eState.InProgress || this._state == Ability.eState.Casting || this._state == Ability.eState.WindDown)
		{
			return Ability.eCastResult.NotReady;
		}
		if (this._owner.GetComponent<CharacterComponent>().IsCasting(this))
		{
			return Ability.eCastResult.NotReady;
		}
		for (int i = 0; i < this.Model.availabilityRequirements.Count; i++)
		{
			Ability.eCastResult result = Ability.eCastResult.NotReady;
			if (!this.Model.availabilityRequirements[i].IsValid(this, target, position, ref result))
			{
				return result;
			}
		}
		return Ability.eCastResult.ReadyToCast;
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x00084004 File Offset: 0x00082204
	public Ability.eCastResult IsValidTarget(GameObject target, Vector3? position)
	{
		if (InputHandlerAttribute.Get(this._model.inputMode).DoesHandleTargetValidation)
		{
			return Ability.eCastResult.ReadyToCast;
		}
		foreach (AbilityRequirement abilityRequirement in this.Model.targetRequirements)
		{
			Ability.eCastResult result = Ability.eCastResult.TargetInvalid;
			if (!abilityRequirement.IsValid(this, target, position, ref result))
			{
				return result;
			}
		}
		return Ability.eCastResult.ReadyToCast;
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x000840A0 File Offset: 0x000822A0
	public bool ShouldSustain()
	{
		foreach (AbilityRequirement abilityRequirement in this.Model.sustainRequirements)
		{
			Ability.eCastResult eCastResult = Ability.eCastResult.ReadyToCast;
			if (!abilityRequirement.IsValid(this, this._requestedTarget, this._requestedPosition, ref eCastResult))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x0008412C File Offset: 0x0008232C
	public void StartPreparingToCast()
	{
		if (this._state == Ability.eState.Inactive)
		{
			this._state = Ability.eState.PreparingToCast;
			this.SendEffectEvent(eEffectEvent.AbilityPreparingStart);
			if (this._model.preparingEffectModel != null)
			{
				EffectContext effectContext = EffectContext.Create();
				effectContext.Initialize(this._owner, this._owner, this);
				effectContext["Range"] = new float?(this._model.range);
				effectContext["SecondaryRange"] = new float?(this._model.secondaryRange);
				this._preparingTargetPosition = Ability.REALLY_FAR_AWAY;
				this._model.preparingEffectModel.CreateAndCast(this._owner, this._owner, effectContext);
			}
			if (this._buttonComponent != null)
			{
				this._buttonComponent.Selected = true;
			}
		}
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x00084200 File Offset: 0x00082400
	public void CancelPreparingToCast()
	{
		if (this._state == Ability.eState.PreparingToCast)
		{
			this._preparingTargetPosition = Vector3.zero;
			this.SendEffectEvent(eEffectEvent.AbilityPreparingCancel);
			this.EndPreparingToCast();
			this._state = Ability.eState.Inactive;
		}
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x00084230 File Offset: 0x00082430
	public void UpdatePreparingTarget(Vector3 targetPosition)
	{
		if (this._state == Ability.eState.PreparingToCast)
		{
			this._preparingTargetPosition = targetPosition;
		}
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x00084248 File Offset: 0x00082448
	public void UpdateAimDirection(Vector3 dir)
	{
		this._aimDirection = dir;
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x00084254 File Offset: 0x00082454
	public Vector3 GetPreparingTarget()
	{
		return this._preparingTargetPosition;
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x0008425C File Offset: 0x0008245C
	public void EndFinish()
	{
		this.End(false);
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x00084268 File Offset: 0x00082468
	public void EndInterrupt()
	{
		this.End(true);
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x00084274 File Offset: 0x00082474
	public IPlayerInputHandler GetInputHandler()
	{
		if (this._model.inputMode == AbilityModel.eInputMode.None)
		{
			return null;
		}
		InputHandlerAttribute inputHandlerAttribute = InputHandlerAttribute.Get(this._model.inputMode);
		ConstructorInfo constructor = inputHandlerAttribute.HandlerType.GetConstructor(new Type[]
		{
			typeof(Ability)
		});
		IPlayerInputHandler playerInputHandler = constructor.Invoke(new object[]
		{
			this
		}) as IPlayerInputHandler;
		this.OnEffectEvent = (Ability.EffectEventHandler)Delegate.Combine(this.OnEffectEvent, new Ability.EffectEventHandler(playerInputHandler.OnAbilityEvent));
		return playerInputHandler;
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x00084300 File Offset: 0x00082500
	public void FinishCastingHitEffects(float actualDuration = 0f)
	{
		if (this._state == Ability.eState.InProgress || this._state == Ability.eState.Casting)
		{
			this._actualDuration = actualDuration;
			this.CastHitEffects();
		}
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x00084328 File Offset: 0x00082528
	public void OnHitTarget(GameObject target)
	{
		if (this.Model.slotNumber != eSlotNumber.Charge)
		{
			return;
		}
		if (!PlayerManager.IsLocalPlayer(this.Owner) || target == null)
		{
			return;
		}
		if (!this._targets.Contains(target))
		{
			StatsComponent component = target.GetComponent<StatsComponent>();
			if (component != null && component.Team == eTeamId.Enemy)
			{
				this._targets.Add(target);
			}
		}
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x000843A4 File Offset: 0x000825A4
	public void RefreshCooldown()
	{
		this._castTimestamp = 0f;
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x000843B4 File Offset: 0x000825B4
	public void ForceCooldown()
	{
		this._castTimestamp = Time.time;
		this._cooldownAtCast = this.CalculateCooldown();
		this._state = Ability.eState.OnCooldown;
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x000843D4 File Offset: 0x000825D4
	private void UpdateInactive()
	{
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x000843D8 File Offset: 0x000825D8
	private void UpdatePreparingToCast()
	{
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x000843DC File Offset: 0x000825DC
	private void EndPreparingToCast()
	{
		if (this._state == Ability.eState.PreparingToCast && this._buttonComponent != null)
		{
			this._buttonComponent.Selected = false;
		}
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x00084408 File Offset: 0x00082608
	private int GetAbilityVarietyForSlotNumber(eSlotNumber slot)
	{
		if (slot == eSlotNumber.AOE)
		{
			return 0;
		}
		if (slot == eSlotNumber.Charge)
		{
			return 1;
		}
		if (slot == eSlotNumber.Mobility)
		{
			return 2;
		}
		if (slot == eSlotNumber.Ultimate)
		{
			return 3;
		}
		return 0;
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x00084430 File Offset: 0x00082630
	private void UpdateReadyToCast()
	{
		this._castTimestamp = Time.time;
		this._cooldownAtCast = this.CalculateCooldown();
		if (this._model.IsUserControlledDuration)
		{
			this._state = Ability.eState.InProgress;
		}
		else if (this._model.IsInstant)
		{
			this._state = Ability.eState.Casting;
		}
		else
		{
			this._state = Ability.eState.InProgress;
		}
		if (this._buttonComponent != null)
		{
			this._buttonComponent.SetCooldown(0f);
		}
		if (this._model.CastingAnimationIndex != -1)
		{
			CharacterComponent component = this._owner.GetComponent<CharacterComponent>();
			component.StartCasting(this, this.GetAbilityVarietyForSlotNumber(this._model.slotNumber), this._model.AnimationIsComplex);
		}
		this.CastEffectModel(this._model.castingEffectModel);
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x00084508 File Offset: 0x00082708
	private void UpdateCasting()
	{
		if (this._model.AnimationIsComplex && this.OwnerAnimController != null && this.OwnerAnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.CastLoop
		}))
		{
			this.EndFinish();
		}
	}

	// Token: 0x06001039 RID: 4153 RVA: 0x00084558 File Offset: 0x00082758
	private void UpdateInProgress()
	{
		float time = Time.time;
		float num = time - this._castTimestamp;
		if (this._model.Duration != 0f && num >= this._model.Duration)
		{
			this.EndFinish();
		}
		if (!this.ShouldSustain())
		{
			this.EndFinish();
		}
		this.SetTimerLabel();
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x000845B8 File Offset: 0x000827B8
	private void UpdateWindDown()
	{
		if (this.OwnerAnimController != null && !this.OwnerAnimController.IsInCastingState())
		{
			this._state = Ability.eState.OnCooldown;
			this.CleanupCast();
		}
		this.SetTimerLabel();
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x000845FC File Offset: 0x000827FC
	private void UpdateOnCooldown()
	{
		float num = Time.time - this._castTimestamp;
		this.Cooldown = this._cooldownAtCast - num;
		this.SetTimerLabel();
		if (num > this._cooldownAtCast)
		{
			this._state = Ability.eState.Inactive;
		}
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x00084640 File Offset: 0x00082840
	private void SetTimerLabel()
	{
		float num = Time.time - this._castTimestamp;
		this.Cooldown = this._cooldownAtCast - num;
		if (num <= this._cooldownAtCast && this._cooldownAtCast > 0f)
		{
			if (this._buttonComponent != null)
			{
				float cooldownAtCast = this._cooldownAtCast;
				float num2 = num;
				float cooldown = num2 / cooldownAtCast;
				this._buttonComponent.SetCooldown(cooldown);
				this._buttonComponent.LabelVisible = true;
				if ((double)Time.time > (double)this._lastLabelUpdate + 0.1)
				{
					this._lastLabelUpdate = Time.time;
					if (null != this._buttonComponent.label)
					{
						this._buttonComponent.label.SetLiteralText(string.Format("{0:0.0}", cooldownAtCast - num2));
					}
				}
			}
		}
		else if (this._buttonComponent != null)
		{
			this._buttonComponent.SetCooldown(1f);
			this._buttonComponent.LabelVisible = false;
			this._buttonComponent.LabelText = string.Empty;
		}
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x0008475C File Offset: 0x0008295C
	public string GetCooldownString()
	{
		float num = Time.time - this._castTimestamp;
		if (num <= this._cooldownAtCast && this._cooldownAtCast > 0f)
		{
			float cooldownAtCast = this._cooldownAtCast;
			float num2 = num;
			return string.Format("{0:0.0}", cooldownAtCast - num2);
		}
		return string.Empty;
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x000847B4 File Offset: 0x000829B4
	private void ApplyTintToButton()
	{
		if (this._buttonComponent != null && this._state != Ability.eState.PreparingToCast)
		{
			if (this._state == Ability.eState.Inactive && this.CharacterCanCast)
			{
				this._buttonComponent.SetCooldown(1f);
				this._buttonComponent.LabelVisible = false;
				this._buttonComponent.LabelText = string.Empty;
			}
			Ability.eCastResult eCastResult = this.IsAvailable();
			if (!this.CharacterCanCast)
			{
				this._buttonComponent.Highlight = AbilityButtonLogic.eHighlightType.Unusable;
			}
			else if (eCastResult == Ability.eCastResult.ReadyToCast || eCastResult == Ability.eCastResult.OnCooldown)
			{
				this._buttonComponent.Highlight = AbilityButtonLogic.eHighlightType.None;
			}
			else
			{
				this._buttonComponent.Highlight = AbilityButtonLogic.eHighlightType.Disabled;
			}
		}
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x00084870 File Offset: 0x00082A70
	private Ability.eCastResult CanBeCasted(GameObject target, Vector3? position)
	{
		Ability.eCastResult eCastResult = this.IsAvailable();
		return (eCastResult != Ability.eCastResult.ReadyToCast) ? eCastResult : this.IsValidTarget(target, position);
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x0008489C File Offset: 0x00082A9C
	private void CastEffectModel(EffectModel effectModel)
	{
		if (effectModel != null)
		{
			if (null != this._requestedTarget)
			{
				this._context = EffectContext.Create();
				this._context.Initialize(this._owner, this._requestedTarget, this);
			}
			else
			{
				Vector3? requestedPosition = this._requestedPosition;
				if (requestedPosition != null)
				{
					this._context = EffectContext.Create();
					this._context.Initialize(this._owner, this._requestedPosition.GetValueOrDefault(), this);
				}
				else
				{
					this._context = EffectContext.Create();
					this._context.Initialize(this._owner, this._owner, this);
				}
			}
			this._context.OnContextDestroyed += delegate()
			{
				this._context = null;
			};
			this._context["Range"] = new float?(this.Model.range);
			this._context["SecondaryRange"] = new float?(this.Model.secondaryRange);
			this._context["ActualDuration"] = new float?(this._actualDuration);
			if (null != this._requestedTarget)
			{
				effectModel.CreateAndCast(this._owner, this._requestedTarget, this._context);
			}
			else
			{
				Vector3? requestedPosition2 = this._requestedPosition;
				if (requestedPosition2 != null)
				{
					effectModel.CreateAndCast(this._owner, this._requestedPosition.GetValueOrDefault(), this._context);
				}
				else
				{
					effectModel.CreateAndCast(this._owner, this._owner, this._context);
				}
			}
		}
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x00084A44 File Offset: 0x00082C44
	private void ClearTargets()
	{
		this._requestedTarget = null;
		this._requestedPosition = null;
		this._targets.Clear();
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x00084A74 File Offset: 0x00082C74
	private void End(bool wasInterrupted)
	{
		if (this._state == Ability.eState.PreparingToCast)
		{
			this.EndPreparingToCast();
		}
		if (this._state == Ability.eState.InProgress || this._state == Ability.eState.Casting)
		{
			this._actualDuration = Time.time - this._castTimestamp;
			if (!wasInterrupted || this._model.castEndEffectsOnInterrupt)
			{
				this.CastEndEffects();
			}
			CharacterComponent component = this._owner.GetComponent<CharacterComponent>();
			component.EndCasting(this);
			if (wasInterrupted)
			{
				this.SetInterruptState();
				this.CleanupCast();
			}
			else
			{
				this._state = Ability.eState.WindDown;
			}
		}
		EventManager.instance.Raise(new OnAbilityEvent(this));
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x00084B1C File Offset: 0x00082D1C
	private float CalculateCooldown()
	{
		return this._cooldown / (1f + this._statsComponent.RecoveryRating.GetRatingValue(this._statsComponent.Level)) * (1f - Mathf.Clamp01(this._statsComponent.CooldownReduction.Value));
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x00084B70 File Offset: 0x00082D70
	private void CastHitEffects()
	{
		CharacterComponent component = this._owner.GetComponent<CharacterComponent>();
		component.CastingHitEvent -= this.OnAnimationHitEvent;
		this.SendEffectEvent(eEffectEvent.AbilityHitEvent);
		this.CastEffectModel(this._model.hitEffectModel);
		if (this._model.slotNumber == eSlotNumber.Ultimate)
		{
			this._statsComponent.ApplyUltimateRefund();
		}
		this._hasHitCast = true;
		if (this._model.IsInstant)
		{
			this.EndFinish();
		}
		else if (this._state == Ability.eState.Casting || this._state == Ability.eState.PreparingToCast || this._state == Ability.eState.ReadyToCast)
		{
			this._state = Ability.eState.InProgress;
		}
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x00084C1C File Offset: 0x00082E1C
	private void CastEndEffects()
	{
		this.SendEffectEvent(eEffectEvent.AbilityEnd);
		this.CastEffectModel(this._model.endEffectModel);
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x00084C3C File Offset: 0x00082E3C
	private void CleanupCast()
	{
		this.ClearTargets();
		CharacterComponent component = this._owner.GetComponent<CharacterComponent>();
		component.CastingHitEvent -= this.OnAnimationHitEvent;
		component.CastingInterruptEvent -= this.OnCastingInterruptEvent;
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x00084C80 File Offset: 0x00082E80
	private void SetInterruptState()
	{
		if (this._hasHitCast || (this._model.AnimationIsComplex && this.OwnerAnimController != null && this.OwnerAnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.CastLoop
		})))
		{
			this._state = Ability.eState.OnCooldown;
		}
		else
		{
			this._state = Ability.eState.Inactive;
		}
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x00084CE8 File Offset: 0x00082EE8
	private void OnAnimationHitEvent()
	{
		if (InputHandlerAttribute.Get(this._model.inputMode).DoesIgnoreHitEvent)
		{
			return;
		}
		if (this._state == Ability.eState.InProgress || this._state == Ability.eState.Casting || this._state == Ability.eState.WindDown)
		{
			this.CastHitEffects();
		}
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x00084D3C File Offset: 0x00082F3C
	private void OnCastingInterruptEvent()
	{
		if (this._state == Ability.eState.InProgress || this._state == Ability.eState.Casting)
		{
			this.SendEffectEvent(eEffectEvent.AbilityInterrupt);
			this.EndInterrupt();
		}
		else if (this._state == Ability.eState.WindDown)
		{
			this.SendEffectEvent(eEffectEvent.AbilityInterrupt);
			this.SetInterruptState();
			this.CleanupCast();
		}
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x00084D9C File Offset: 0x00082F9C
	private void SendEffectEvent(eEffectEvent evt)
	{
		if (this.OnEffectEvent != null)
		{
			this.OnEffectEvent(evt);
		}
		while (this._effectEventHandlerBuffer.Count != 0)
		{
			List<Ability.EffectEventHandler> list = new List<Ability.EffectEventHandler>(this._effectEventHandlerBuffer);
			this._effectEventHandlerBuffer.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				this.OnEffectEvent = (Ability.EffectEventHandler)Delegate.Combine(this.OnEffectEvent, list[i]);
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j](evt);
			}
		}
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x00084E44 File Offset: 0x00083044
	public void AddEffectEventHandler(Ability.EffectEventHandler effectEvent)
	{
		this._effectEventHandlerBuffer.Add(effectEvent);
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x00084E54 File Offset: 0x00083054
	public void RemoveEffectEventHandler(Ability.EffectEventHandler effectEvent)
	{
		if (this._effectEventHandlerBuffer.Contains(effectEvent))
		{
			this._effectEventHandlerBuffer.Remove(effectEvent);
		}
		else
		{
			this.OnEffectEvent = (Ability.EffectEventHandler)Delegate.Remove(this.OnEffectEvent, effectEvent);
		}
	}

	// Token: 0x04000CB5 RID: 3253
	private List<Ability.EffectEventHandler> _effectEventHandlerBuffer = new List<Ability.EffectEventHandler>();

	// Token: 0x04000CB6 RID: 3254
	private float _cooldown;

	// Token: 0x04000CB7 RID: 3255
	private float _cooldownAtCast;

	// Token: 0x04000CB8 RID: 3256
	private float _actualDuration;

	// Token: 0x04000CB9 RID: 3257
	private float _castTimestamp;

	// Token: 0x04000CBA RID: 3258
	private int _index;

	// Token: 0x04000CBB RID: 3259
	private GameObject _owner;

	// Token: 0x04000CBC RID: 3260
	private StatsComponent _statsComponent;

	// Token: 0x04000CBD RID: 3261
	private AnimationController _animController;

	// Token: 0x04000CBE RID: 3262
	private LocomotionComponentAPP _locomotionComponent;

	// Token: 0x04000CBF RID: 3263
	private CombatController _combatController;

	// Token: 0x04000CC0 RID: 3264
	private AbilityModel _model;

	// Token: 0x04000CC1 RID: 3265
	private Ability.eState _state;

	// Token: 0x04000CC2 RID: 3266
	private GameObject _requestedTarget;

	// Token: 0x04000CC3 RID: 3267
	private Vector3? _requestedPosition;

	// Token: 0x04000CC4 RID: 3268
	private AbilityButtonLogic _buttonComponent;

	// Token: 0x04000CC5 RID: 3269
	private EffectContext _context;

	// Token: 0x04000CC6 RID: 3270
	private Vector3 _preparingTargetPosition;

	// Token: 0x04000CC7 RID: 3271
	private Vector3 _aimDirection;

	// Token: 0x04000CC8 RID: 3272
	private bool _hasHitCast;

	// Token: 0x04000CC9 RID: 3273
	private HashSet<GameObject> _targets = new HashSet<GameObject>();

	// Token: 0x04000CCA RID: 3274
	private CharacterTargetingComponent _targetingComponent;

	// Token: 0x04000CCB RID: 3275
	private static readonly Vector3 REALLY_FAR_AWAY = new Vector3(0f, 100000000f, 0f);

	// Token: 0x04000CCC RID: 3276
	private float _lastLabelUpdate;

	// Token: 0x020001D1 RID: 465
	public enum eState
	{
		// Token: 0x04000CD0 RID: 3280
		Inactive,
		// Token: 0x04000CD1 RID: 3281
		ReadyToCast,
		// Token: 0x04000CD2 RID: 3282
		Casting,
		// Token: 0x04000CD3 RID: 3283
		InProgress,
		// Token: 0x04000CD4 RID: 3284
		OnCooldown,
		// Token: 0x04000CD5 RID: 3285
		PreparingToCast,
		// Token: 0x04000CD6 RID: 3286
		WindDown
	}

	// Token: 0x020001D2 RID: 466
	public enum eCastResult
	{
		// Token: 0x04000CD8 RID: 3288
		InvalidAbility,
		// Token: 0x04000CD9 RID: 3289
		NotLearntAbility,
		// Token: 0x04000CDA RID: 3290
		ReadyToCast,
		// Token: 0x04000CDB RID: 3291
		OnCooldown,
		// Token: 0x04000CDC RID: 3292
		ResourcesWrongMana,
		// Token: 0x04000CDD RID: 3293
		ResourcesWrongHealth,
		// Token: 0x04000CDE RID: 3294
		TargetInvalid,
		// Token: 0x04000CDF RID: 3295
		TargetOutOfRange,
		// Token: 0x04000CE0 RID: 3296
		NoPathToTarget,
		// Token: 0x04000CE1 RID: 3297
		NotReady
	}

	// Token: 0x02000B4E RID: 2894
	// (Invoke) Token: 0x06005874 RID: 22644
	public delegate void EffectEventHandler(eEffectEvent evt);
}
