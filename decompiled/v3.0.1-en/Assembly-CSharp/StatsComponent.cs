using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using EB.Replication;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000362 RID: 866
public class StatsComponent : BaseStatsComponent, IEffectReceiverComponent, IBasicPlayerStats
{
	// Token: 0x14000052 RID: 82
	// (add) Token: 0x06001E0C RID: 7692 RVA: 0x000C6F08 File Offset: 0x000C5108
	// (remove) Token: 0x06001E0D RID: 7693 RVA: 0x000C6F24 File Offset: 0x000C5124
	public event StatsComponent.OnHitPointsChange onHitPointsChange;

	// Token: 0x14000053 RID: 83
	// (add) Token: 0x06001E0E RID: 7694 RVA: 0x000C6F40 File Offset: 0x000C5140
	// (remove) Token: 0x06001E0F RID: 7695 RVA: 0x000C6F5C File Offset: 0x000C515C
	public event StatsComponent.OnManaChange onManaChange;

	// Token: 0x14000054 RID: 84
	// (add) Token: 0x06001E10 RID: 7696 RVA: 0x000C6F78 File Offset: 0x000C5178
	// (remove) Token: 0x06001E11 RID: 7697 RVA: 0x000C6F94 File Offset: 0x000C5194
	public event StatsComponent.OnEnergyChange onEnergyChange;

	// Token: 0x14000055 RID: 85
	// (add) Token: 0x06001E12 RID: 7698 RVA: 0x000C6FB0 File Offset: 0x000C51B0
	// (remove) Token: 0x06001E13 RID: 7699 RVA: 0x000C6FCC File Offset: 0x000C51CC
	public event StatsComponent.OnAttackedBy onAttackedBy;

	// Token: 0x14000056 RID: 86
	// (add) Token: 0x06001E14 RID: 7700 RVA: 0x000C6FE8 File Offset: 0x000C51E8
	// (remove) Token: 0x06001E15 RID: 7701 RVA: 0x000C7004 File Offset: 0x000C5204
	public event StatsComponent.OnTakeDamage onTakeDamage;

	// Token: 0x14000057 RID: 87
	// (add) Token: 0x06001E16 RID: 7702 RVA: 0x000C7020 File Offset: 0x000C5220
	// (remove) Token: 0x06001E17 RID: 7703 RVA: 0x000C703C File Offset: 0x000C523C
	public event StatsComponent.OnHeal onHeal;

	// Token: 0x14000058 RID: 88
	// (add) Token: 0x06001E18 RID: 7704 RVA: 0x000C7058 File Offset: 0x000C5258
	// (remove) Token: 0x06001E19 RID: 7705 RVA: 0x000C7074 File Offset: 0x000C5274
	public event Action onPickupHealthOrb;

	// Token: 0x14000059 RID: 89
	// (add) Token: 0x06001E1A RID: 7706 RVA: 0x000C7090 File Offset: 0x000C5290
	// (remove) Token: 0x06001E1B RID: 7707 RVA: 0x000C70AC File Offset: 0x000C52AC
	public event Action onPickupManaOrb;

	// Token: 0x17000411 RID: 1041
	// (get) Token: 0x06001E1C RID: 7708 RVA: 0x000C70C8 File Offset: 0x000C52C8
	// (set) Token: 0x06001E1D RID: 7709 RVA: 0x000C70D0 File Offset: 0x000C52D0
	public StatsSnapshot SnapShot
	{
		get
		{
			return this._snapShot;
		}
		set
		{
			this._snapShot = value;
		}
	}

	// Token: 0x17000412 RID: 1042
	// (get) Token: 0x06001E1E RID: 7710 RVA: 0x000C70DC File Offset: 0x000C52DC
	// (set) Token: 0x06001E1F RID: 7711 RVA: 0x000C70E4 File Offset: 0x000C52E4
	public float DamageDealt
	{
		get
		{
			return this._damageDealt;
		}
		set
		{
			this._damageDealt = value;
		}
	}

	// Token: 0x17000413 RID: 1043
	// (get) Token: 0x06001E20 RID: 7712 RVA: 0x000C70F0 File Offset: 0x000C52F0
	public float DamageReceived
	{
		get
		{
			return this._damageReceived;
		}
	}

	// Token: 0x17000414 RID: 1044
	// (get) Token: 0x06001E21 RID: 7713 RVA: 0x000C70F8 File Offset: 0x000C52F8
	// (set) Token: 0x06001E22 RID: 7714 RVA: 0x000C7100 File Offset: 0x000C5300
	public bool ShowLocalHealthBar { get; protected set; }

	// Token: 0x17000415 RID: 1045
	// (get) Token: 0x06001E23 RID: 7715 RVA: 0x000C710C File Offset: 0x000C530C
	public GameObject LatestDamageSource
	{
		get
		{
			return this._latestDamageSource;
		}
	}

	// Token: 0x17000416 RID: 1046
	// (get) Token: 0x06001E24 RID: 7716 RVA: 0x000C7114 File Offset: 0x000C5314
	// (set) Token: 0x06001E25 RID: 7717 RVA: 0x000C711C File Offset: 0x000C531C
	public bool IsShielded { get; set; }

	// Token: 0x17000417 RID: 1047
	// (get) Token: 0x06001E26 RID: 7718 RVA: 0x000C7128 File Offset: 0x000C5328
	public CharacterModel CharacterModel
	{
		get
		{
			return this._characterModel;
		}
	}

	// Token: 0x17000418 RID: 1048
	// (get) Token: 0x06001E27 RID: 7719 RVA: 0x000C7130 File Offset: 0x000C5330
	public override HealthResource HealthResource
	{
		get
		{
			return this._healthResource;
		}
	}

	// Token: 0x17000419 RID: 1049
	// (get) Token: 0x06001E28 RID: 7720 RVA: 0x000C7138 File Offset: 0x000C5338
	public TempHealthResource TempHealthResource
	{
		get
		{
			return this._tempHealthResource;
		}
	}

	// Token: 0x1700041A RID: 1050
	// (get) Token: 0x06001E29 RID: 7721 RVA: 0x000C7140 File Offset: 0x000C5340
	public EnergyResource EnergyResource
	{
		get
		{
			return this._energyResource;
		}
	}

	// Token: 0x1700041B RID: 1051
	// (get) Token: 0x06001E2A RID: 7722 RVA: 0x000C7148 File Offset: 0x000C5348
	public ManaResource ManaResource
	{
		get
		{
			return this._manaResource;
		}
	}

	// Token: 0x1700041C RID: 1052
	// (get) Token: 0x06001E2B RID: 7723 RVA: 0x000C7150 File Offset: 0x000C5350
	public override bool IsAlive
	{
		get
		{
			return this.HealthResource != null && this.HealthResource.Value > 0f;
		}
	}

	// Token: 0x1700041D RID: 1053
	// (get) Token: 0x06001E2C RID: 7724 RVA: 0x000C717C File Offset: 0x000C537C
	public ConditionComponent ConditionComponent
	{
		get
		{
			return this._conditions;
		}
	}

	// Token: 0x1700041E RID: 1054
	// (get) Token: 0x06001E2D RID: 7725 RVA: 0x000C7184 File Offset: 0x000C5384
	public EffectReceiver EffectReceiver
	{
		get
		{
			return this._effectReceiver;
		}
	}

	// Token: 0x1700041F RID: 1055
	// (get) Token: 0x06001E2E RID: 7726 RVA: 0x000C718C File Offset: 0x000C538C
	public ProcManager ProcManager
	{
		get
		{
			return this._procManager;
		}
	}

	// Token: 0x17000420 RID: 1056
	// (get) Token: 0x06001E2F RID: 7727 RVA: 0x000C7194 File Offset: 0x000C5394
	// (set) Token: 0x06001E30 RID: 7728 RVA: 0x000C719C File Offset: 0x000C539C
	public override eTeamId Team
	{
		get
		{
			return this._team;
		}
		set
		{
			this._team = value;
		}
	}

	// Token: 0x17000421 RID: 1057
	// (get) Token: 0x06001E31 RID: 7729 RVA: 0x000C71A8 File Offset: 0x000C53A8
	// (set) Token: 0x06001E32 RID: 7730 RVA: 0x000C71B0 File Offset: 0x000C53B0
	public eDamageType ElementalType
	{
		get
		{
			return this._elementalType;
		}
		set
		{
			this._elementalType = value;
		}
	}

	// Token: 0x17000422 RID: 1058
	// (get) Token: 0x06001E33 RID: 7731 RVA: 0x000C71BC File Offset: 0x000C53BC
	// (set) Token: 0x06001E34 RID: 7732 RVA: 0x000C71C4 File Offset: 0x000C53C4
	public int Level
	{
		get
		{
			return this._level;
		}
		set
		{
			this._level = value;
		}
	}

	// Token: 0x17000423 RID: 1059
	// (get) Token: 0x06001E35 RID: 7733 RVA: 0x000C71D0 File Offset: 0x000C53D0
	public override bool IsCountedAsTarget
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000424 RID: 1060
	// (get) Token: 0x06001E36 RID: 7734 RVA: 0x000C71D4 File Offset: 0x000C53D4
	public override bool CanReceivePrefabEffects
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000425 RID: 1061
	// (get) Token: 0x06001E37 RID: 7735 RVA: 0x000C71D8 File Offset: 0x000C53D8
	public override ReplicationView ReplicationView
	{
		get
		{
			return this._viewRPC;
		}
	}

	// Token: 0x06001E38 RID: 7736 RVA: 0x000C71E0 File Offset: 0x000C53E0
	public void Initialize(CharacterModel model, CharacterTuningData tuningData)
	{
		this._characterModel = model;
		this.PullStatsFromModel(tuningData);
		this._procManager = new ProcManager();
		this._conditions = base.GetComponent<ConditionComponent>();
		this._tempHealthResource = new TempHealthResource(this.MaxTempHitPoints);
		this._tempHealthResource.onValueChanged += this.TempHealthResourceChanged;
		this._healthResource = new HealthResource(this.MaxHitPoints);
		this._healthResource.onValueChanged += this.HealthResourceChanged;
		this._energyResource = new EnergyResource(this.MaxEnergy);
		this._energyResource.onValueChanged += this.EnergyResourceChanged;
		this._manaResource = new ManaResource(this.MaxMana, this.StartingMana.BaseValue);
		this._manaResource.onValueChanged += this.ManaResourceChanged;
		this._latestDamageSource = null;
		this._hasDied = false;
		this._percentEventIndex = 0;
		this._percentEventList = this._characterModel.percentEvents;
		this._percentEventList.Sort((PercentEventModel s1, PercentEventModel s2) => s2.percentage.CompareTo(s1.percentage));
		this.onHitPointsChange = (StatsComponent.OnHitPointsChange)Delegate.Combine(this.onHitPointsChange, new StatsComponent.OnHitPointsChange(this.OnHitPointsChanged));
		this._team = model.team;
		this.ResetResources();
		this.ApplyPassives();
		ItemInventoryComponent component = base.GetComponent<ItemInventoryComponent>();
		if (component != null)
		{
			component.ItemActivatedEvent += this.OnEquipmentChanged;
			component.ItemDeactivatedEvent += this.OnEquipmentChanged;
		}
	}

	// Token: 0x06001E39 RID: 7737 RVA: 0x000C737C File Offset: 0x000C557C
	public void OnDestroy()
	{
		if (this._snapShot != null)
		{
			this._snapShot.PopulateStats(this);
		}
		ItemInventoryComponent component = base.GetComponent<ItemInventoryComponent>();
		if (component != null)
		{
			component.ItemActivatedEvent -= this.OnEquipmentChanged;
			component.ItemDeactivatedEvent -= this.OnEquipmentChanged;
		}
	}

	// Token: 0x06001E3A RID: 7738 RVA: 0x000C73D8 File Offset: 0x000C55D8
	public void ApplyPassives()
	{
		foreach (EffectModel effectModel in this._characterModel.abilities.GetCurrent().passives)
		{
			if (!(effectModel == null))
			{
				EffectContext effectContext = EffectContext.Create();
				effectContext.Initialize(base.gameObject, base.gameObject, null);
				effectModel.Preload();
				effectModel.CreateAndCast(base.gameObject, base.gameObject, effectContext);
			}
		}
		if (this.CharacterModel.isPlayer)
		{
			EffectModel playerPassive = GlobalBuffData.Instance.playerPassive;
			if (playerPassive != null)
			{
				EffectContext effectContext2 = EffectContext.Create();
				effectContext2.Initialize(base.gameObject, base.gameObject, null);
				playerPassive.CreateAndCast(base.gameObject, base.gameObject, effectContext2);
			}
			EffectResourceChangeModel effectResourceChangeModel = ScriptableObject.CreateInstance<EffectResourceChangeModel>();
			effectResourceChangeModel.targetType = new EffectTargetType(EffectTargetType.eTeamGroup.Ally);
			effectResourceChangeModel.resourceType = eResourceType.Mana;
			effectResourceChangeModel.duration = -1f;
			effectResourceChangeModel.interval = 0.5f;
			effectResourceChangeModel.amount = new LinkedEffectValueModel("Stat_ManaRegeneration / 2.0");
			EffectContext effectContext3 = EffectContext.Create();
			effectContext3.Initialize(base.gameObject, base.gameObject, null);
			effectResourceChangeModel.CreateAndCast(base.gameObject, base.gameObject, effectContext3);
		}
	}

	// Token: 0x06001E3B RID: 7739 RVA: 0x000C7558 File Offset: 0x000C5758
	public void ApplyUltimateRefund()
	{
		this.EnergyResource.ChangeValue(new ResourceChange(base.gameObject, this.UltimateEnergyRefund.Value));
	}

	// Token: 0x06001E3C RID: 7740 RVA: 0x000C7588 File Offset: 0x000C5788
	public void OnEquipmentChanged(ItemInstance item, eItemSlot slot)
	{
		if (this.onHitPointsChange != null)
		{
			this.onHitPointsChange(this.HealthResource.Value, false);
		}
	}

	// Token: 0x06001E3D RID: 7741 RVA: 0x000C75B8 File Offset: 0x000C57B8
	public void HealthResourceChanged(float newHitPoints, ResourceChange change)
	{
		DamageComputation damageComputation = change.Metadata as DamageComputation;
		ReplicationView replicationView = change.Owner.FusionGetComponent<ReplicationView>();
		if (replicationView == null)
		{
			replicationView = base.gameObject.FusionGetComponent<ReplicationView>();
		}
		if (this._viewRPC != null && replicationView != null)
		{
			this._viewRPC.RPC("EvaluateHealthChangeRPC", RPCMode.OthersBuffered, new object[]
			{
				change.Amount,
				replicationView.viewId,
				damageComputation
			});
		}
		this.EvaluateHealthChange(change.Amount, change.Owner, damageComputation);
		if (damageComputation != null)
		{
			CodeObjectManager.DamageComputation.Destroy(damageComputation);
		}
	}

	// Token: 0x06001E3E RID: 7742 RVA: 0x000C7670 File Offset: 0x000C5870
	public void EnergyResourceChanged(float newEnergy, ResourceChange change)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		this.SetEnergyRPC(newEnergy);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("SetEnergyRPC", RPCMode.Others, new object[]
			{
				newEnergy
			});
		}
	}

	// Token: 0x06001E3F RID: 7743 RVA: 0x000C76CC File Offset: 0x000C58CC
	public void ManaResourceChanged(float newMana, ResourceChange change)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		this.SetManaRPC(newMana);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("SetManaRPC", RPCMode.Others, new object[]
			{
				newMana
			});
		}
	}

	// Token: 0x06001E40 RID: 7744 RVA: 0x000C7728 File Offset: 0x000C5928
	public void TempHealthResourceChanged(float newTempHealth, ResourceChange change)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			return;
		}
		this.SetTempHealthRPC(newTempHealth);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("SetTempHealthRPC", RPCMode.Others, new object[]
			{
				newTempHealth
			});
		}
	}

	// Token: 0x06001E41 RID: 7745 RVA: 0x000C7780 File Offset: 0x000C5980
	public override void DealDamage(float damage, GameObject damageSource, Vector3? direction, EffectContext context, eDamageType damageType = eDamageType.None, eEffectChainType sourceChainType = eEffectChainType.Other)
	{
		if (this.CharacterModel.isPlayer)
		{
			if (!global::PlayerManager.IsLocalPlayer(base.gameObject))
			{
				return;
			}
			PlayerController playerController = global::PlayerManager.LocalPlayerController();
			if (playerController != null && playerController.BlockDamage)
			{
				return;
			}
		}
		else if (damageSource == null)
		{
			if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
			{
				return;
			}
		}
		else if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(damageSource, null))
		{
			return;
		}
		DamageComputation next = CodeObjectManager.DamageComputation.GetNext();
		next.Initialize(damage, damageType, sourceChainType, direction);
		float num = -next.Execute(damageSource, base.gameObject, context);
		AboutToTakeDamageEvent aboutToTakeDamageEvent = (AboutToTakeDamageEvent)CodeObjectManager.GetEventManager(typeof(AboutToTakeDamageEvent)).GetNext();
		aboutToTakeDamageEvent.Initialize(damageSource, base.gameObject, num);
		EventManager.instance.Raise(aboutToTakeDamageEvent);
		CodeObjectManager.GetEventManager(typeof(AboutToTakeDamageEvent)).Destroy(aboutToTakeDamageEvent);
		if (this._conditions.IsImmune)
		{
			return;
		}
		if (direction != null)
		{
		}
		this._healthResource.ChangeValue(new ResourceChange(damageSource, num, Time.time, next));
	}

	// Token: 0x06001E42 RID: 7746 RVA: 0x000C78A8 File Offset: 0x000C5AA8
	public override void Heal(float amount, GameObject source)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		if (this._conditions.IsImmune)
		{
			return;
		}
		if (this.onHeal != null)
		{
			this.onHeal(amount);
		}
		this._healthResource.ChangeValue(new ResourceChange(source, amount));
	}

	// Token: 0x06001E43 RID: 7747 RVA: 0x000C7908 File Offset: 0x000C5B08
	public override void ForceKill()
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		if (this._viewRPC != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			this._viewRPC.RPC("ForceKillRPC", RPCMode.Others, new object[0]);
		}
		this.ForceKillRPC();
	}

	// Token: 0x06001E44 RID: 7748 RVA: 0x000C796C File Offset: 0x000C5B6C
	public void HealthOrbPickup()
	{
		if (this.onPickupHealthOrb != null)
		{
			this.onPickupHealthOrb();
		}
	}

	// Token: 0x06001E45 RID: 7749 RVA: 0x000C7984 File Offset: 0x000C5B84
	public void ManaOrbPickup()
	{
		if (this.onPickupManaOrb != null)
		{
			this.onPickupManaOrb();
		}
	}

	// Token: 0x06001E46 RID: 7750 RVA: 0x000C799C File Offset: 0x000C5B9C
	public float GetRatingValue(eStatType stat, int otherLevel = -1)
	{
		Stat stat2 = this.GetStat(stat);
		if (otherLevel == -1)
		{
			return stat2.GetRatingValue(this.Level);
		}
		return stat2.GetRatingValue(otherLevel);
	}

	// Token: 0x06001E47 RID: 7751 RVA: 0x000C79CC File Offset: 0x000C5BCC
	public float GetAttackRate()
	{
		return this.AttackSpeed.Value + this.GetRatingValue(eStatType.AttackSpeedRating, -1);
	}

	// Token: 0x06001E48 RID: 7752 RVA: 0x000C79F0 File Offset: 0x000C5BF0
	public bool HasGreaterThanOrEqual(eResourceType type, float amount, bool treatAmountAsPercentage = false)
	{
		CappedResource resource = this.GetResource(type);
		if (treatAmountAsPercentage)
		{
			return resource.Normalized >= amount;
		}
		return resource.Value >= amount;
	}

	// Token: 0x06001E49 RID: 7753 RVA: 0x000C7A24 File Offset: 0x000C5C24
	public bool HasLessThanOrEqual(eResourceType type, float amount, bool treatAmountAsPercentage = false)
	{
		CappedResource resource = this.GetResource(type);
		if (treatAmountAsPercentage)
		{
			return resource.Normalized <= amount;
		}
		return resource.Value <= amount;
	}

	// Token: 0x06001E4A RID: 7754 RVA: 0x000C7A58 File Offset: 0x000C5C58
	public bool HasEqualTo(eResourceType type, float amount, bool treatAmountAsPercentage = false)
	{
		CappedResource resource = this.GetResource(type);
		if (treatAmountAsPercentage)
		{
			return Mathf.Abs(resource.Normalized - amount) <= 0.001f;
		}
		return Mathf.Abs(resource.Value - amount) <= 0.001f;
	}

	// Token: 0x06001E4B RID: 7755 RVA: 0x000C7AA4 File Offset: 0x000C5CA4
	public void UseResource(eResourceType type, float amount)
	{
		if (type != eResourceType.Mana)
		{
			if (type == eResourceType.Energy)
			{
				this.ChangeEnergyBy(-amount, base.gameObject);
			}
		}
		else
		{
			this.ChangeManaBy(-amount, base.gameObject);
		}
		if (amount > 0f)
		{
			this.ProcManager.FireEvent(ProcEvent.eType.SpendResource, base.gameObject, base.gameObject, amount);
		}
	}

	// Token: 0x06001E4C RID: 7756 RVA: 0x000C7B10 File Offset: 0x000C5D10
	public CappedResource GetResource(eResourceType type)
	{
		switch (type)
		{
		case eResourceType.Health:
			return this._healthResource;
		case eResourceType.Mana:
			return this._manaResource;
		case eResourceType.TempHealth:
			return this._tempHealthResource;
		case eResourceType.Energy:
			return this._energyResource;
		}
		return null;
	}

	// Token: 0x06001E4D RID: 7757 RVA: 0x000C7B60 File Offset: 0x000C5D60
	public void ChangeEnergyBy(float amount, GameObject source)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		this._energyResource.ChangeValue(new ResourceChange(source, amount));
	}

	// Token: 0x06001E4E RID: 7758 RVA: 0x000C7B8C File Offset: 0x000C5D8C
	public void ChangeManaBy(float amount, GameObject source)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		this._manaResource.ChangeValue(new ResourceChange(source, amount));
	}

	// Token: 0x06001E4F RID: 7759 RVA: 0x000C7BB8 File Offset: 0x000C5DB8
	public void ChangeTempHealthBy(float amount, GameObject source)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			return;
		}
		this._tempHealthResource.ChangeValue(new ResourceChange(source, amount));
	}

	// Token: 0x06001E50 RID: 7760 RVA: 0x000C7BEC File Offset: 0x000C5DEC
	public void ResetResources()
	{
		bool hasDied = this._hasDied;
		this._hasDied = false;
		this.ResetHealth();
		this.ResetEnergy(hasDied);
		this.ResetMana();
	}

	// Token: 0x06001E51 RID: 7761 RVA: 0x000C7C1C File Offset: 0x000C5E1C
	public void ReviveFromRPC()
	{
		this._hasDied = false;
		this.EvaluateHealthChange(this.MaxHitPoints.Value, base.gameObject, null);
		this.SetManaRPC(this.MaxMana.Value);
	}

	// Token: 0x06001E52 RID: 7762 RVA: 0x000C7C5C File Offset: 0x000C5E5C
	public void ResetHealth()
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, this._network))
		{
			return;
		}
		this._healthResource.ChangeValue(new ResourceChange(base.gameObject, this._healthResource.MaxValue.Value));
	}

	// Token: 0x06001E53 RID: 7763 RVA: 0x000C7CA8 File Offset: 0x000C5EA8
	public void ResetEnergy(bool wasDead = false)
	{
		int num = (int)this.StartingEnergy.BaseValue;
		if (this._characterModel.isPlayer && base.gameObject.FusionGetComponent<PlayerController>().IsLocal)
		{
			num += (int)GuildUIController.GetGuildBuff(GuildRewardData.eBuffType.UltimateCharger);
			FusionSectorBattleCartelRankReward cartelInfluenceForCurrentDungeon = SectorMapHelper.GetCartelInfluenceForCurrentDungeon();
			if (cartelInfluenceForCurrentDungeon != null)
			{
				num += Mathf.FloorToInt(cartelInfluenceForCurrentDungeon.UltimateEnergyBoost * this.MaxEnergy.Value);
			}
			num = (int)Mathf.Min((float)num, this.MaxEnergy.Value);
		}
		this.EnergyResourceChanged((float)num, null);
	}

	// Token: 0x06001E54 RID: 7764 RVA: 0x000C7D34 File Offset: 0x000C5F34
	public void ResetMana()
	{
		this.ManaResourceChanged(this.StartingMana.Value, null);
	}

	// Token: 0x06001E55 RID: 7765 RVA: 0x000C7D48 File Offset: 0x000C5F48
	public void RefillEnergy()
	{
		this.EnergyResourceChanged(this.MaxEnergy.Value, null);
	}

	// Token: 0x06001E56 RID: 7766 RVA: 0x000C7D5C File Offset: 0x000C5F5C
	public void RefillMana()
	{
		this.ManaResourceChanged(this.MaxMana.Value, null);
	}

	// Token: 0x06001E57 RID: 7767 RVA: 0x000C7D70 File Offset: 0x000C5F70
	public float GetSpiritProRating(eElement? againstElement = null)
	{
		if (againstElement == null)
		{
			return 1f;
		}
		float strongSpiritsAmount = 0f;
		SpiritInventoryComponent spiritInventoryComponent = base.gameObject.FusionGetComponent<SpiritInventoryComponent>();
		if (spiritInventoryComponent != null)
		{
			spiritInventoryComponent.EachActiveSpirit(delegate(int i, SpiritInstance spirit)
			{
				if (spirit == null)
				{
					return;
				}
				eElement? eElement = spirit.Model.element.StrongAgainst();
				if (eElement.GetValueOrDefault() == againstElement.GetValueOrDefault() && eElement != null == (againstElement != null))
				{
					strongSpiritsAmount += MetaPowerCalculator.GetSlotWeight(spirit.Model.GetDesiredSlot());
				}
			});
		}
		return 1f + (GlobalBalanceData.Instance.elementalStrongMultiplier - 1f) * strongSpiritsAmount;
	}

	// Token: 0x06001E58 RID: 7768 RVA: 0x000C7DF8 File Offset: 0x000C5FF8
	public int GetCurrentOffense(eElement againstElement = eElement.None)
	{
		return MetaPowerCalculator.GetOffense(this, new eElement?(againstElement), null, null);
	}

	// Token: 0x06001E59 RID: 7769 RVA: 0x000C7E1C File Offset: 0x000C601C
	public int GetCurrentDefense(eDamageType againstElement = eDamageType.None, bool skipElementProtection = false)
	{
		return MetaPowerCalculator.GetDefense(this, againstElement, skipElementProtection);
	}

	// Token: 0x06001E5A RID: 7770 RVA: 0x000C7E28 File Offset: 0x000C6028
	public int GetCurrentMetaPower(eDamageType againstElement = eDamageType.None, int numPlayers = 1)
	{
		eElement eElement = againstElement.ToElement();
		return Mathf.RoundToInt(((float)this.GetCurrentOffense(eElement) * this.GetSpiritProRating(new eElement?(eElement)) + (float)this.GetCurrentDefense(againstElement, false)) * (GlobalBalanceData.Instance.metapowerScaling[numPlayers - 1] / 100f + 1f));
	}

	// Token: 0x06001E5B RID: 7771 RVA: 0x000C7E7C File Offset: 0x000C607C
	public void GetCurrentMetaPowerAll(eDamageType againstElement, int numPlayers, out int character, out int items, out int spirits, out int bonus, out int multiplayerBonus)
	{
		int currentMetaPower = this.GetCurrentMetaPower(againstElement, numPlayers);
		multiplayerBonus = Mathf.Max(currentMetaPower - this.GetCurrentMetaPower(againstElement, 1), 0);
		bonus = Mathf.Max(this.GetCurrentDefense(againstElement, false) - this.GetCurrentDefense(againstElement, true), 0);
		SpiritInventoryComponent spiritInventoryComponent = base.gameObject.FusionGetComponent<SpiritInventoryComponent>();
		GameObject go = base.gameObject;
		spiritInventoryComponent.EachActiveSpirit(delegate(int i, SpiritInstance spirit)
		{
			if (spirit == null)
			{
				return;
			}
			spirit.RemoveBonuses(go);
		});
		spirits = Mathf.Max(currentMetaPower - multiplayerBonus - bonus - this.GetCurrentMetaPower(againstElement, 1), 0);
		ItemInventoryComponent itemInventory = base.gameObject.FusionGetComponent<ItemInventoryComponent>();
		itemInventory.EachActiveItem(delegate(int i, ItemInstance item)
		{
			if (item == null)
			{
				return;
			}
			itemInventory.RemoveBonuses(item);
		});
		items = Mathf.Max(currentMetaPower - multiplayerBonus - bonus - spirits - this.GetCurrentMetaPower(againstElement, 1), 0);
		character = Mathf.Max(currentMetaPower - multiplayerBonus - bonus - spirits - items, 0);
		itemInventory.EachActiveItem(delegate(int i, ItemInstance item)
		{
			if (item == null)
			{
				return;
			}
			itemInventory.ApplyBonuses(item.Model.slot, item);
		});
		spiritInventoryComponent.EachActiveSpirit(delegate(int i, SpiritInstance spirit)
		{
			if (spirit == null)
			{
				return;
			}
			spirit.ApplyBonuses(go);
		});
	}

	// Token: 0x06001E5C RID: 7772 RVA: 0x000C7F94 File Offset: 0x000C6194
	public void AddModifier(StatModifier modifier)
	{
		Stat stat = this.GetStat(modifier.AffectedStat);
		if (stat == null)
		{
			MetaStat metaStat = this.GetMetaStat(modifier.AffectedStat);
			if (metaStat != null)
			{
				stat = metaStat.GetOrAddStat(modifier.MetaStatParameter);
			}
		}
		if (stat != null)
		{
			stat.AddModifier(modifier);
		}
	}

	// Token: 0x06001E5D RID: 7773 RVA: 0x000C7FE4 File Offset: 0x000C61E4
	public void RemoveModifier(StatModifier modifier)
	{
		Stat stat = this.GetStat(modifier.AffectedStat);
		if (stat == null)
		{
			MetaStat metaStat = this.GetMetaStat(modifier.AffectedStat);
			if (metaStat != null)
			{
				stat = metaStat.GetStat(modifier.MetaStatParameter);
			}
		}
		if (stat != null)
		{
			stat.RemoveModifier(modifier);
		}
	}

	// Token: 0x06001E5E RID: 7774 RVA: 0x000C8034 File Offset: 0x000C6234
	public float GetDamageReductionFromDirection(Vector3 directionIn)
	{
		float num = 1f;
		foreach (Effect effect in this.EffectReceiver.Effects)
		{
			if (effect is EffectDirectionalShield)
			{
				EffectDirectionalShield effectDirectionalShield = effect as EffectDirectionalShield;
				float num2 = Vector3.Angle(Quaternion.Euler(0f, effectDirectionalShield.facing, 0f) * base.transform.forward, -directionIn);
				if (num2 < effectDirectionalShield.coneAngle / 2f)
				{
					num -= effectDirectionalShield.reduction;
				}
			}
		}
		return num;
	}

	// Token: 0x06001E5F RID: 7775 RVA: 0x000C8100 File Offset: 0x000C6300
	private void OnHitPointsChanged(float newHitPoints, bool crit)
	{
		if (this._hasDied)
		{
			return;
		}
		if (this._percentEventIndex < this._percentEventList.Count)
		{
			StatsComponent statsComponent = base.gameObject.FusionGetComponent<StatsComponent>();
			while (this._percentEventIndex < this._percentEventList.Count && statsComponent.HealthResource.Normalized <= this._percentEventList[this._percentEventIndex].percentage)
			{
				RewardsComponent rewardsComponent = base.gameObject.FusionGetComponent<RewardsComponent>();
				if (rewardsComponent == null)
				{
					return;
				}
				float num = UnityEngine.Random.Range(0f, 1f);
				PercentEventModel.eEventType eventType = this._percentEventList[this._percentEventIndex].eventType;
				if (eventType == PercentEventModel.eEventType.DropHealth || eventType == PercentEventModel.eEventType.DropHealthAndMana)
				{
					DungeonModel currentDungeon = GameStateManager.Instance.GetCurrentDungeon();
					float num2 = 1f;
					if (currentDungeon != null)
					{
						num2 = currentDungeon.healthOrbMultiplier;
					}
					if (num <= this._percentEventList[this._percentEventIndex].chance * num2)
					{
						rewardsComponent.dropHealth();
					}
				}
				num = UnityEngine.Random.Range(0f, 1f);
				if (eventType == PercentEventModel.eEventType.DropMana || eventType == PercentEventModel.eEventType.DropHealthAndMana)
				{
					DungeonModel currentDungeon2 = GameStateManager.Instance.GetCurrentDungeon();
					float num3 = 1f;
					if (currentDungeon2 != null)
					{
						num3 = currentDungeon2.manaOrbMultiplier;
					}
					if (num <= this._percentEventList[this._percentEventIndex].chance * num3)
					{
						rewardsComponent.dropMana();
					}
				}
				this._percentEventIndex++;
			}
		}
	}

	// Token: 0x06001E60 RID: 7776 RVA: 0x000C8294 File Offset: 0x000C6494
	public void ResetTracking()
	{
		this._damageReceived = 0f;
		this._damageDealt = 0f;
	}

	// Token: 0x06001E61 RID: 7777 RVA: 0x000C82AC File Offset: 0x000C64AC
	public override EffectReceiver GetEffectReceiver()
	{
		return this.EffectReceiver;
	}

	// Token: 0x06001E62 RID: 7778 RVA: 0x000C82B4 File Offset: 0x000C64B4
	protected virtual void Awake()
	{
		this._effectReceiver = new EffectReceiver(base.gameObject);
		this._viewRPC = base.FindReplicationViewForComponent<StatsComponent>();
		this.InitStats();
		this._network = base.GetComponent<NetworkOwnershipComponent>();
	}

	// Token: 0x06001E63 RID: 7779 RVA: 0x000C82F0 File Offset: 0x000C64F0
	private void Update()
	{
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Update();
		}
		if (this.IsAlive)
		{
			this._timeSinceRegen += Time.deltaTime;
			if (this._timeSinceRegen > 0.5f)
			{
				float num = this.HealthRegeneration.Value / 2f;
				if (num > 0f)
				{
					this._healthResource.ChangeValue(new ResourceChange(base.gameObject, num));
				}
				this._timeSinceRegen = 0f;
			}
		}
	}

	// Token: 0x06001E64 RID: 7780 RVA: 0x000C8380 File Offset: 0x000C6580
	public string GetTaggedDescription(string description)
	{
		return Regex.Replace(description, "%\\d+d[d,t,x,c,x]", delegate(Match m)
		{
			string text = m.ToString();
			char c = text[text.Length - 1];
			text = text.Substring(1, text.Length - 3);
			int num = Convert.ToInt32(text);
			eDamageType type = eDamageType.None;
			char c2 = c;
			switch (c2)
			{
			case 'c':
				type = eDamageType.Chemical;
				break;
			case 'd':
				type = eDamageType.Disruption;
				break;
			case 'e':
				type = eDamageType.Explosive;
				break;
			default:
				if (c2 != 't')
				{
					if (c2 == 'x')
					{
						type = eDamageType.None;
					}
				}
				else
				{
					type = eDamageType.Toxic;
				}
				break;
			}
			float num2 = this.Damage.Value * ((float)num / 100f);
			Stat abilityPowerRating = this.AbilityPowerRating;
			float num3 = abilityPowerRating.GetRatingValue(this.Level) * num2;
			return type.GetColorTag() + ((int)Mathf.Round(num2 + num3)).ToString() + "[FFFFFF]";
		});
	}

	// Token: 0x06001E65 RID: 7781 RVA: 0x000C839C File Offset: 0x000C659C
	[FusionRPC]
	protected void EvaluateHealthChangeRPC(float healthChangeAmount, ViewId damageSourceViewId, DamageComputation damageComputation)
	{
		GameObject objectFromViewId = EB.Replication.Manager.GetObjectFromViewId(damageSourceViewId);
		this.EvaluateHealthChange(healthChangeAmount, objectFromViewId, damageComputation);
	}

	// Token: 0x06001E66 RID: 7782 RVA: 0x000C83BC File Offset: 0x000C65BC
	private void EvaluateHealthChange(float healthChangeAmount, GameObject damageSource, DamageComputation damageComputation)
	{
		if (this._hasDied)
		{
			return;
		}
		if (this._healthResource == null)
		{
			return;
		}
		this._healthResource.ForceSetValue(this._healthResource.Value + healthChangeAmount);
		this.ShowLocalHealthBar = (this._healthResource.Value < this.MaxHitPoints.Value);
		if (this._healthResource.Value < this._healthResource.PreviousValue || this._healthResource.PreviousValue < 0f)
		{
			this._latestDamageSource = damageSource;
			OnDamageEvent onDamageEvent = (OnDamageEvent)CodeObjectManager.GetEventManager(typeof(OnDamageEvent)).GetNext();
			onDamageEvent.Initialize(base.gameObject, damageSource, this._healthResource.PreviousValue - this._healthResource.Value);
			EventManager.instance.Raise(onDamageEvent);
			CodeObjectManager.GetEventManager(typeof(OnDamageEvent)).Destroy(onDamageEvent);
		}
		bool flag = false;
		if (damageComputation != null && damageComputation.Attacker != null)
		{
			StatsComponent statsComponent = damageComputation.Attacker.FusionGetComponent<StatsComponent>();
			if (statsComponent != null && this.ProcManager != null && statsComponent.ProcManager != null)
			{
				if (damageComputation.WasDirectionallyShielded && damageComputation.InitialAmount > 0f)
				{
					this.ProcManager.FireEvent(ProcEvent.eType.DirectionallyShielded, base.gameObject, damageComputation.Attacker, damageComputation.FinalAmount);
					this.IsShielded = (damageComputation.FinalAmount < 0.001f);
				}
				if (damageComputation.FinalAmount > 0f)
				{
					if (damageComputation.DidCrit)
					{
						statsComponent.ProcManager.FireEvent(ProcEvent.eType.Crit, damageComputation.Attacker, base.gameObject, damageComputation.FinalAmount);
						flag = true;
					}
					if (damageComputation.DidDeflect)
					{
						this.ProcManager.FireEvent(ProcEvent.eType.Deflect, base.gameObject, damageComputation.Attacker, damageComputation.FinalAmount);
					}
					statsComponent.ProcManager.FireEvent(ProcEvent.eType.DealDamage, damageComputation.Attacker, base.gameObject, damageComputation.FinalAmount);
					this.ProcManager.FireEvent(ProcEvent.eType.TakeDamage, base.gameObject, damageComputation.Attacker, damageComputation.FinalAmount);
					if (damageComputation.SourceChainType == eEffectChainType.AutoAttack)
					{
						statsComponent.ProcManager.FireEvent(ProcEvent.eType.AttackHit, damageComputation.Attacker, base.gameObject, damageComputation.FinalAmount);
					}
				}
				DungeonStatsCollector.Instance.AddDamage(damageComputation.FinalAmount, damageComputation.Attacker, base.gameObject);
				this._damageReceived += damageComputation.FinalAmount;
				statsComponent.DamageDealt += damageComputation.FinalAmount;
				if (this.onTakeDamage != null)
				{
					this.onTakeDamage(damageComputation);
				}
				if (this.onAttackedBy != null)
				{
					this.onAttackedBy(damageComputation.Attacker);
				}
			}
		}
		CappedResourceUpdateEvent cappedResourceUpdateEvent = (CappedResourceUpdateEvent)CodeObjectManager.GetEventManager(typeof(CappedResourceUpdateEvent)).GetNext();
		cappedResourceUpdateEvent.Initialize(base.gameObject, this._healthResource);
		EventManager.instance.Raise(cappedResourceUpdateEvent);
		CodeObjectManager.GetEventManager(typeof(CappedResourceUpdateEvent)).Destroy(cappedResourceUpdateEvent);
		if (this.onHitPointsChange != null)
		{
			this.onHitPointsChange(this._healthResource.Value, flag);
		}
		if (!this.IsAlive)
		{
			this.ProcManager.FireEvent(ProcEvent.eType.Death, damageSource, base.gameObject, 0f);
			if (damageSource != null)
			{
				StatsComponent statsComponent2 = damageSource.FusionGetComponent<StatsComponent>();
				if (statsComponent2 != null)
				{
					statsComponent2.ProcManager.FireEvent(ProcEvent.eType.KillingBlow, damageSource, base.gameObject, 0f);
				}
			}
			if (this._effectReceiver != null)
			{
				this._effectReceiver.Clear();
			}
			if (flag)
			{
				GameObject o = (GameObject)ObjectManager.instance.GetNext("Bundles/VFX/FX_Hits/FX_Crit_Pop", base.transform.position, default(Quaternion), string.Empty);
				ObjectManager.instance.DestroyManagedObject(o, 2f, false);
			}
			this.FireOnDeathEvent(damageSource, false);
			this._hasDied = true;
		}
	}

	// Token: 0x06001E67 RID: 7783 RVA: 0x000C87BC File Offset: 0x000C69BC
	[FusionRPC]
	protected void ForceKillRPC()
	{
		if (this._healthResource != null)
		{
			this._healthResource.ForceSetValue(0f);
		}
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Clear();
		}
		this.FireOnDeathEvent(null, true);
	}

	// Token: 0x06001E68 RID: 7784 RVA: 0x000C8804 File Offset: 0x000C6A04
	[FusionRPC]
	protected void SetEnergyRPC(float energy)
	{
		if (this._energyResource == null)
		{
			return;
		}
		this._energyResource.ForceSetValue(energy);
		if (this.onEnergyChange != null)
		{
			this.onEnergyChange(energy);
		}
	}

	// Token: 0x06001E69 RID: 7785 RVA: 0x000C8844 File Offset: 0x000C6A44
	[FusionRPC]
	protected void SetManaRPC(float mana)
	{
		if (this._manaResource == null)
		{
			return;
		}
		this._manaResource.ForceSetValue(mana);
		if (this.onManaChange != null)
		{
			this.onManaChange(mana);
		}
	}

	// Token: 0x06001E6A RID: 7786 RVA: 0x000C8884 File Offset: 0x000C6A84
	[FusionRPC]
	protected void SetTempHealthRPC(float tempHP)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this._tempHealthResource.ForceSetValue(tempHP);
			if (Mathf.Abs(tempHP) <= 0.001f)
			{
				this.ProcManager.FireEvent(ProcEvent.eType.TempHealth0, base.gameObject, base.gameObject, 0f);
			}
		}
	}

	// Token: 0x06001E6B RID: 7787 RVA: 0x000C88E0 File Offset: 0x000C6AE0
	public void ClearViewRPC()
	{
		this._viewRPC = null;
	}

	// Token: 0x06001E6C RID: 7788 RVA: 0x000C88EC File Offset: 0x000C6AEC
	private void SetArmorRating(float value)
	{
		this.SetArmorRatingRPC(value);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("SetArmorRatingRPC", RPCMode.Others, new object[]
			{
				value
			});
		}
	}

	// Token: 0x06001E6D RID: 7789 RVA: 0x000C8934 File Offset: 0x000C6B34
	[FusionRPC]
	protected void SetArmorRatingRPC(float value)
	{
		this.ArmorRating.BaseValue = value;
	}

	// Token: 0x06001E6E RID: 7790 RVA: 0x000C8944 File Offset: 0x000C6B44
	private void SetDamageBaseValue(float value)
	{
		this.SetDamageBaseValueRPC(value);
		if (this._viewRPC != null)
		{
			this._viewRPC.RPC("SetDamageBaseValueRPC", RPCMode.Others, new object[]
			{
				value
			});
		}
	}

	// Token: 0x06001E6F RID: 7791 RVA: 0x000C898C File Offset: 0x000C6B8C
	[FusionRPC]
	protected void SetDamageBaseValueRPC(float value)
	{
		this.Damage.BaseValue = value;
	}

	// Token: 0x17000426 RID: 1062
	// (get) Token: 0x06001E70 RID: 7792 RVA: 0x000C899C File Offset: 0x000C6B9C
	// (set) Token: 0x06001E71 RID: 7793 RVA: 0x000C89A4 File Offset: 0x000C6BA4
	[Stat(eStatType.MaxHitPoints, null)]
	[Foldout(eStatFoldouts.Health)]
	public Stat MaxHitPoints { get; set; }

	// Token: 0x17000427 RID: 1063
	// (get) Token: 0x06001E72 RID: 7794 RVA: 0x000C89B0 File Offset: 0x000C6BB0
	// (set) Token: 0x06001E73 RID: 7795 RVA: 0x000C89B8 File Offset: 0x000C6BB8
	[Stat(eStatType.MaxTempHitPoints, null)]
	[Foldout(eStatFoldouts.Health)]
	public Stat MaxTempHitPoints { get; set; }

	// Token: 0x17000428 RID: 1064
	// (get) Token: 0x06001E74 RID: 7796 RVA: 0x000C89C4 File Offset: 0x000C6BC4
	// (set) Token: 0x06001E75 RID: 7797 RVA: 0x000C89CC File Offset: 0x000C6BCC
	[Foldout(eStatFoldouts.Accuracy)]
	[Stat(eStatType.Accuracy, null)]
	public Stat Accuracy { get; set; }

	// Token: 0x17000429 RID: 1065
	// (get) Token: 0x06001E76 RID: 7798 RVA: 0x000C89D8 File Offset: 0x000C6BD8
	// (set) Token: 0x06001E77 RID: 7799 RVA: 0x000C89E0 File Offset: 0x000C6BE0
	[Stat(eStatType.AccuracyRating, null)]
	[Foldout(eStatFoldouts.Accuracy)]
	public Stat AccuracyRating { get; set; }

	// Token: 0x1700042A RID: 1066
	// (get) Token: 0x06001E78 RID: 7800 RVA: 0x000C89EC File Offset: 0x000C6BEC
	// (set) Token: 0x06001E79 RID: 7801 RVA: 0x000C89F4 File Offset: 0x000C6BF4
	[Foldout(eStatFoldouts.Dodge)]
	[Stat(eStatType.Dodge, null)]
	public Stat Dodge { get; set; }

	// Token: 0x1700042B RID: 1067
	// (get) Token: 0x06001E7A RID: 7802 RVA: 0x000C8A00 File Offset: 0x000C6C00
	// (set) Token: 0x06001E7B RID: 7803 RVA: 0x000C8A08 File Offset: 0x000C6C08
	[Stat(eStatType.DodgeRating, null)]
	[Foldout(eStatFoldouts.Dodge)]
	public Stat DodgeRating { get; set; }

	// Token: 0x1700042C RID: 1068
	// (get) Token: 0x06001E7C RID: 7804 RVA: 0x000C8A14 File Offset: 0x000C6C14
	// (set) Token: 0x06001E7D RID: 7805 RVA: 0x000C8A1C File Offset: 0x000C6C1C
	[Stat(eStatType.ControlRating, null)]
	public Stat ControlRating { get; set; }

	// Token: 0x1700042D RID: 1069
	// (get) Token: 0x06001E7E RID: 7806 RVA: 0x000C8A28 File Offset: 0x000C6C28
	// (set) Token: 0x06001E7F RID: 7807 RVA: 0x000C8A30 File Offset: 0x000C6C30
	[Foldout(eStatFoldouts.Crit)]
	[Stat(eStatType.Crit, null)]
	public Stat Crit { get; set; }

	// Token: 0x1700042E RID: 1070
	// (get) Token: 0x06001E80 RID: 7808 RVA: 0x000C8A3C File Offset: 0x000C6C3C
	// (set) Token: 0x06001E81 RID: 7809 RVA: 0x000C8A44 File Offset: 0x000C6C44
	[Stat(eStatType.Deflection, null)]
	public Stat Deflection { get; set; }

	// Token: 0x1700042F RID: 1071
	// (get) Token: 0x06001E82 RID: 7810 RVA: 0x000C8A50 File Offset: 0x000C6C50
	// (set) Token: 0x06001E83 RID: 7811 RVA: 0x000C8A58 File Offset: 0x000C6C58
	[Stat(eStatType.ElementDamageRating, typeof(eElement))]
	public MetaStat ElementDamageRating { get; set; }

	// Token: 0x17000430 RID: 1072
	// (get) Token: 0x06001E84 RID: 7812 RVA: 0x000C8A64 File Offset: 0x000C6C64
	// (set) Token: 0x06001E85 RID: 7813 RVA: 0x000C8A6C File Offset: 0x000C6C6C
	[Stat(eStatType.ElementProtectionRating, typeof(eElement))]
	public MetaStat ElementProtectionRating { get; set; }

	// Token: 0x17000431 RID: 1073
	// (get) Token: 0x06001E86 RID: 7814 RVA: 0x000C8A78 File Offset: 0x000C6C78
	// (set) Token: 0x06001E87 RID: 7815 RVA: 0x000C8A80 File Offset: 0x000C6C80
	[Foldout(eStatFoldouts.Armor)]
	[Stat(eStatType.ArmorRating, null)]
	public Stat ArmorRating { get; set; }

	// Token: 0x17000432 RID: 1074
	// (get) Token: 0x06001E88 RID: 7816 RVA: 0x000C8A8C File Offset: 0x000C6C8C
	// (set) Token: 0x06001E89 RID: 7817 RVA: 0x000C8A94 File Offset: 0x000C6C94
	[Stat(eStatType.ResistanceRating, null)]
	public Stat ResistanceRating { get; set; }

	// Token: 0x17000433 RID: 1075
	// (get) Token: 0x06001E8A RID: 7818 RVA: 0x000C8AA0 File Offset: 0x000C6CA0
	// (set) Token: 0x06001E8B RID: 7819 RVA: 0x000C8AA8 File Offset: 0x000C6CA8
	[Stat(eStatType.DeflectionRating, null)]
	public Stat DeflectionRating { get; set; }

	// Token: 0x17000434 RID: 1076
	// (get) Token: 0x06001E8C RID: 7820 RVA: 0x000C8AB4 File Offset: 0x000C6CB4
	// (set) Token: 0x06001E8D RID: 7821 RVA: 0x000C8ABC File Offset: 0x000C6CBC
	[Stat(eStatType.Size, null)]
	public Stat Size { get; set; }

	// Token: 0x17000435 RID: 1077
	// (get) Token: 0x06001E8E RID: 7822 RVA: 0x000C8AC8 File Offset: 0x000C6CC8
	// (set) Token: 0x06001E8F RID: 7823 RVA: 0x000C8AD0 File Offset: 0x000C6CD0
	[Stat(eStatType.Range, null)]
	public Stat Range { get; set; }

	// Token: 0x17000436 RID: 1078
	// (get) Token: 0x06001E90 RID: 7824 RVA: 0x000C8ADC File Offset: 0x000C6CDC
	// (set) Token: 0x06001E91 RID: 7825 RVA: 0x000C8AE4 File Offset: 0x000C6CE4
	[Foldout(eStatFoldouts.Damage)]
	[Stat(eStatType.Damage, null)]
	public Stat Damage { get; set; }

	// Token: 0x17000437 RID: 1079
	// (get) Token: 0x06001E92 RID: 7826 RVA: 0x000C8AF0 File Offset: 0x000C6CF0
	// (set) Token: 0x06001E93 RID: 7827 RVA: 0x000C8AF8 File Offset: 0x000C6CF8
	[Foldout(eStatFoldouts.Attack_Speed)]
	[Stat(eStatType.AttackSpeed, null)]
	public Stat AttackSpeed { get; set; }

	// Token: 0x17000438 RID: 1080
	// (get) Token: 0x06001E94 RID: 7828 RVA: 0x000C8B04 File Offset: 0x000C6D04
	// (set) Token: 0x06001E95 RID: 7829 RVA: 0x000C8B0C File Offset: 0x000C6D0C
	[Stat(eStatType.AttackSpeedRating, null)]
	[Foldout(eStatFoldouts.Health)]
	public Stat AttackSpeedRating { get; set; }

	// Token: 0x17000439 RID: 1081
	// (get) Token: 0x06001E96 RID: 7830 RVA: 0x000C8B18 File Offset: 0x000C6D18
	// (set) Token: 0x06001E97 RID: 7831 RVA: 0x000C8B20 File Offset: 0x000C6D20
	[Stat(eStatType.CritRating, null)]
	[Foldout(eStatFoldouts.Crit)]
	public Stat CritRating { get; set; }

	// Token: 0x1700043A RID: 1082
	// (get) Token: 0x06001E98 RID: 7832 RVA: 0x000C8B2C File Offset: 0x000C6D2C
	// (set) Token: 0x06001E99 RID: 7833 RVA: 0x000C8B34 File Offset: 0x000C6D34
	[Stat(eStatType.CritMagnitude, null)]
	[Foldout(eStatFoldouts.Crit)]
	public Stat CritMagnitude { get; set; }

	// Token: 0x1700043B RID: 1083
	// (get) Token: 0x06001E9A RID: 7834 RVA: 0x000C8B40 File Offset: 0x000C6D40
	// (set) Token: 0x06001E9B RID: 7835 RVA: 0x000C8B48 File Offset: 0x000C6D48
	[Foldout(eStatFoldouts.Energy)]
	[Stat(eStatType.MaxEnergy, null)]
	public Stat MaxEnergy { get; set; }

	// Token: 0x1700043C RID: 1084
	// (get) Token: 0x06001E9C RID: 7836 RVA: 0x000C8B54 File Offset: 0x000C6D54
	// (set) Token: 0x06001E9D RID: 7837 RVA: 0x000C8B5C File Offset: 0x000C6D5C
	[Stat(eStatType.StartingEnergy, null)]
	[Foldout(eStatFoldouts.Energy)]
	public Stat StartingEnergy { get; set; }

	// Token: 0x1700043D RID: 1085
	// (get) Token: 0x06001E9E RID: 7838 RVA: 0x000C8B68 File Offset: 0x000C6D68
	// (set) Token: 0x06001E9F RID: 7839 RVA: 0x000C8B70 File Offset: 0x000C6D70
	[Stat(eStatType.MaxMana, null)]
	[Foldout(eStatFoldouts.Mana)]
	public Stat MaxMana { get; set; }

	// Token: 0x1700043E RID: 1086
	// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x000C8B7C File Offset: 0x000C6D7C
	// (set) Token: 0x06001EA1 RID: 7841 RVA: 0x000C8B84 File Offset: 0x000C6D84
	[Foldout(eStatFoldouts.Mana)]
	[Stat(eStatType.StartingMana, null)]
	public Stat StartingMana { get; set; }

	// Token: 0x1700043F RID: 1087
	// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000C8B90 File Offset: 0x000C6D90
	// (set) Token: 0x06001EA3 RID: 7843 RVA: 0x000C8B98 File Offset: 0x000C6D98
	[Foldout(eStatFoldouts.Movement)]
	[Stat(eStatType.MovementSpeed, null)]
	public Stat MovementSpeed { get; set; }

	// Token: 0x17000440 RID: 1088
	// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x000C8BA4 File Offset: 0x000C6DA4
	// (set) Token: 0x06001EA5 RID: 7845 RVA: 0x000C8BAC File Offset: 0x000C6DAC
	[Stat(eStatType.RotationSpeedMultipler, null)]
	[Foldout(eStatFoldouts.Movement)]
	public Stat RotationSpeedMultipler { get; set; }

	// Token: 0x17000441 RID: 1089
	// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x000C8BB8 File Offset: 0x000C6DB8
	// (set) Token: 0x06001EA7 RID: 7847 RVA: 0x000C8BC0 File Offset: 0x000C6DC0
	[Stat(eStatType.RecoveryRating, null)]
	[Foldout(eStatFoldouts.Recovery)]
	public StatModifier RecoveryRating { get; set; }

	// Token: 0x17000442 RID: 1090
	// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x000C8BCC File Offset: 0x000C6DCC
	// (set) Token: 0x06001EA9 RID: 7849 RVA: 0x000C8BD4 File Offset: 0x000C6DD4
	[Stat(eStatType.ExtraAutoAttackTargets, null)]
	public Stat ExtraAutoAttackTargets { get; set; }

	// Token: 0x17000443 RID: 1091
	// (get) Token: 0x06001EAA RID: 7850 RVA: 0x000C8BE0 File Offset: 0x000C6DE0
	// (set) Token: 0x06001EAB RID: 7851 RVA: 0x000C8BE8 File Offset: 0x000C6DE8
	[Foldout(eStatFoldouts.Health)]
	[Stat(eStatType.MinHealth, null)]
	public Stat MinHealth { get; set; }

	// Token: 0x17000444 RID: 1092
	// (get) Token: 0x06001EAC RID: 7852 RVA: 0x000C8BF4 File Offset: 0x000C6DF4
	// (set) Token: 0x06001EAD RID: 7853 RVA: 0x000C8BFC File Offset: 0x000C6DFC
	[Stat(eStatType.DamageReduction, null)]
	[Foldout(eStatFoldouts.Damage_Reduction)]
	public Stat DamageReduction { get; set; }

	// Token: 0x17000445 RID: 1093
	// (get) Token: 0x06001EAE RID: 7854 RVA: 0x000C8C08 File Offset: 0x000C6E08
	// (set) Token: 0x06001EAF RID: 7855 RVA: 0x000C8C10 File Offset: 0x000C6E10
	[Stat(eStatType.PowerRating, null)]
	public Stat PowerRating { get; set; }

	// Token: 0x17000446 RID: 1094
	// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x000C8C1C File Offset: 0x000C6E1C
	// (set) Token: 0x06001EB1 RID: 7857 RVA: 0x000C8C24 File Offset: 0x000C6E24
	[Foldout(eStatFoldouts.Armor)]
	[Stat(eStatType.ArmorPenetrationRating, null)]
	public Stat ArmorPenetrationRating { get; set; }

	// Token: 0x17000447 RID: 1095
	// (get) Token: 0x06001EB2 RID: 7858 RVA: 0x000C8C30 File Offset: 0x000C6E30
	// (set) Token: 0x06001EB3 RID: 7859 RVA: 0x000C8C38 File Offset: 0x000C6E38
	[Stat(eStatType.ArmorPenetration, null)]
	[Foldout(eStatFoldouts.Armor)]
	public Stat ArmorPenetration { get; set; }

	// Token: 0x17000448 RID: 1096
	// (get) Token: 0x06001EB4 RID: 7860 RVA: 0x000C8C44 File Offset: 0x000C6E44
	// (set) Token: 0x06001EB5 RID: 7861 RVA: 0x000C8C4C File Offset: 0x000C6E4C
	[Foldout(eStatFoldouts.Armor)]
	[Stat(eStatType.ProtectionRating, null)]
	public Stat ProtectionRating { get; set; }

	// Token: 0x17000449 RID: 1097
	// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x000C8C58 File Offset: 0x000C6E58
	// (set) Token: 0x06001EB7 RID: 7863 RVA: 0x000C8C60 File Offset: 0x000C6E60
	[Foldout(eStatFoldouts.Movement)]
	[Stat(eStatType.BonusMovementSpeed, null)]
	public StatModifier BonusMovementSpeed { get; set; }

	// Token: 0x1700044A RID: 1098
	// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x000C8C6C File Offset: 0x000C6E6C
	// (set) Token: 0x06001EB9 RID: 7865 RVA: 0x000C8C74 File Offset: 0x000C6E74
	[Stat(eStatType.Control, null)]
	public Stat Control { get; set; }

	// Token: 0x1700044B RID: 1099
	// (get) Token: 0x06001EBA RID: 7866 RVA: 0x000C8C80 File Offset: 0x000C6E80
	// (set) Token: 0x06001EBB RID: 7867 RVA: 0x000C8C88 File Offset: 0x000C6E88
	[Stat(eStatType.Resistance, null)]
	public Stat Resistance { get; set; }

	// Token: 0x1700044C RID: 1100
	// (get) Token: 0x06001EBC RID: 7868 RVA: 0x000C8C94 File Offset: 0x000C6E94
	// (set) Token: 0x06001EBD RID: 7869 RVA: 0x000C8C9C File Offset: 0x000C6E9C
	[Stat(eStatType.Affinity, null)]
	public Stat Affinity { get; set; }

	// Token: 0x1700044D RID: 1101
	// (get) Token: 0x06001EBE RID: 7870 RVA: 0x000C8CA8 File Offset: 0x000C6EA8
	// (set) Token: 0x06001EBF RID: 7871 RVA: 0x000C8CB0 File Offset: 0x000C6EB0
	[Stat(eStatType.VitalityRating, null)]
	public StatModifier VitalityRating { get; set; }

	// Token: 0x1700044E RID: 1102
	// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x000C8CBC File Offset: 0x000C6EBC
	// (set) Token: 0x06001EC1 RID: 7873 RVA: 0x000C8CC4 File Offset: 0x000C6EC4
	[Stat(eStatType.ElementDamage, typeof(eElement))]
	public MetaStat ElementDamage { get; set; }

	// Token: 0x1700044F RID: 1103
	// (get) Token: 0x06001EC2 RID: 7874 RVA: 0x000C8CD0 File Offset: 0x000C6ED0
	// (set) Token: 0x06001EC3 RID: 7875 RVA: 0x000C8CD8 File Offset: 0x000C6ED8
	[Stat(eStatType.ElementProtection, typeof(eElement))]
	public MetaStat ElementProtection { get; set; }

	// Token: 0x17000450 RID: 1104
	// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x000C8CE4 File Offset: 0x000C6EE4
	// (set) Token: 0x06001EC5 RID: 7877 RVA: 0x000C8CEC File Offset: 0x000C6EEC
	[Stat(eStatType.AbilityDamage, typeof(AbilityModel))]
	public MetaStat AbilityDamage { get; set; }

	// Token: 0x17000451 RID: 1105
	// (get) Token: 0x06001EC6 RID: 7878 RVA: 0x000C8CF8 File Offset: 0x000C6EF8
	// (set) Token: 0x06001EC7 RID: 7879 RVA: 0x000C8D00 File Offset: 0x000C6F00
	[Stat(eStatType.ElementVsFireDamage, typeof(eElement))]
	public MetaStat ElementVsFireDamage { get; set; }

	// Token: 0x17000452 RID: 1106
	// (get) Token: 0x06001EC8 RID: 7880 RVA: 0x000C8D0C File Offset: 0x000C6F0C
	// (set) Token: 0x06001EC9 RID: 7881 RVA: 0x000C8D14 File Offset: 0x000C6F14
	[Stat(eStatType.ElementVsIceDamage, typeof(eElement))]
	public MetaStat ElementVsIceDamage { get; set; }

	// Token: 0x17000453 RID: 1107
	// (get) Token: 0x06001ECA RID: 7882 RVA: 0x000C8D20 File Offset: 0x000C6F20
	// (set) Token: 0x06001ECB RID: 7883 RVA: 0x000C8D28 File Offset: 0x000C6F28
	[Stat(eStatType.ElementVsNatureDamage, typeof(eElement))]
	public MetaStat ElementVsNatureDamage { get; set; }

	// Token: 0x17000454 RID: 1108
	// (get) Token: 0x06001ECC RID: 7884 RVA: 0x000C8D34 File Offset: 0x000C6F34
	// (set) Token: 0x06001ECD RID: 7885 RVA: 0x000C8D3C File Offset: 0x000C6F3C
	[Stat(eStatType.ElementVsArcaneDamage, typeof(eElement))]
	public MetaStat ElementVsArcaneDamage { get; set; }

	// Token: 0x17000455 RID: 1109
	// (get) Token: 0x06001ECE RID: 7886 RVA: 0x000C8D48 File Offset: 0x000C6F48
	// (set) Token: 0x06001ECF RID: 7887 RVA: 0x000C8D50 File Offset: 0x000C6F50
	[Stat(eStatType.ElementVsVoidDamage, typeof(eElement))]
	public MetaStat ElementVsVoidDamage { get; set; }

	// Token: 0x17000456 RID: 1110
	// (get) Token: 0x06001ED0 RID: 7888 RVA: 0x000C8D5C File Offset: 0x000C6F5C
	// (set) Token: 0x06001ED1 RID: 7889 RVA: 0x000C8D64 File Offset: 0x000C6F64
	[Foldout(eStatFoldouts.Spirit_Type)]
	[Stat(eStatType.SpiritAbilityPowerTypeBonus, typeof(SpiritModel.eType))]
	public StatModifierMetaStat SpiritAbilityPowerTypeBonus { get; set; }

	// Token: 0x17000457 RID: 1111
	// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x000C8D70 File Offset: 0x000C6F70
	// (set) Token: 0x06001ED3 RID: 7891 RVA: 0x000C8D78 File Offset: 0x000C6F78
	[Stat(eStatType.SpiritVitalityTypeBonus, typeof(SpiritModel.eType))]
	[Foldout(eStatFoldouts.Spirit_Type)]
	public StatModifierMetaStat SpiritVitalityTypeBonus { get; set; }

	// Token: 0x17000458 RID: 1112
	// (get) Token: 0x06001ED4 RID: 7892 RVA: 0x000C8D84 File Offset: 0x000C6F84
	// (set) Token: 0x06001ED5 RID: 7893 RVA: 0x000C8D8C File Offset: 0x000C6F8C
	[Stat(eStatType.SpiritRecoveryTypeBonus, typeof(SpiritModel.eType))]
	[Foldout(eStatFoldouts.Spirit_Type)]
	public StatModifierMetaStat SpiritRecoveryTypeBonus { get; set; }

	// Token: 0x17000459 RID: 1113
	// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x000C8D98 File Offset: 0x000C6F98
	// (set) Token: 0x06001ED7 RID: 7895 RVA: 0x000C8DA0 File Offset: 0x000C6FA0
	[Stat(eStatType.SpiritAbilityPowerElementBonus, typeof(eElement))]
	public StatModifierMetaStat SpiritAbilityPowerElementBonus { get; set; }

	// Token: 0x1700045A RID: 1114
	// (get) Token: 0x06001ED8 RID: 7896 RVA: 0x000C8DAC File Offset: 0x000C6FAC
	// (set) Token: 0x06001ED9 RID: 7897 RVA: 0x000C8DB4 File Offset: 0x000C6FB4
	[Stat(eStatType.SpiritVitalityElementBonus, typeof(eElement))]
	public StatModifierMetaStat SpiritVitalityElementBonus { get; set; }

	// Token: 0x1700045B RID: 1115
	// (get) Token: 0x06001EDA RID: 7898 RVA: 0x000C8DC0 File Offset: 0x000C6FC0
	// (set) Token: 0x06001EDB RID: 7899 RVA: 0x000C8DC8 File Offset: 0x000C6FC8
	[Stat(eStatType.SpiritRecoveryElementBonus, typeof(eElement))]
	public StatModifierMetaStat SpiritRecoveryElementBonus { get; set; }

	// Token: 0x1700045C RID: 1116
	// (get) Token: 0x06001EDC RID: 7900 RVA: 0x000C8DD4 File Offset: 0x000C6FD4
	// (set) Token: 0x06001EDD RID: 7901 RVA: 0x000C8DDC File Offset: 0x000C6FDC
	[Stat(eStatType.UltimateEnergyRefund, null)]
	public Stat UltimateEnergyRefund { get; set; }

	// Token: 0x1700045D RID: 1117
	// (get) Token: 0x06001EDE RID: 7902 RVA: 0x000C8DE8 File Offset: 0x000C6FE8
	// (set) Token: 0x06001EDF RID: 7903 RVA: 0x000C8DF0 File Offset: 0x000C6FF0
	[Stat(eStatType.AbilityPowerRating, null)]
	[Foldout(eStatFoldouts.Ability_Power_Rating)]
	public Stat AbilityPowerRating { get; set; }

	// Token: 0x1700045E RID: 1118
	// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x000C8DFC File Offset: 0x000C6FFC
	// (set) Token: 0x06001EE1 RID: 7905 RVA: 0x000C8E04 File Offset: 0x000C7004
	[Stat(eStatType.HPFromHealthOrbs, null)]
	[Foldout(eStatFoldouts.Health)]
	public Stat HPFromHealthOrbs { get; set; }

	// Token: 0x1700045F RID: 1119
	// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x000C8E10 File Offset: 0x000C7010
	// (set) Token: 0x06001EE3 RID: 7907 RVA: 0x000C8E18 File Offset: 0x000C7018
	[Stat(eStatType.BonusArmorRating, null)]
	[Foldout(eStatFoldouts.Armor)]
	public StatModifier BonusArmorRating { get; set; }

	// Token: 0x17000460 RID: 1120
	// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x000C8E24 File Offset: 0x000C7024
	// (set) Token: 0x06001EE5 RID: 7909 RVA: 0x000C8E2C File Offset: 0x000C702C
	[Stat(eStatType.ManaRegeneration, null)]
	[Foldout(eStatFoldouts.Mana)]
	public Stat ManaRegeneration { get; set; }

	// Token: 0x17000461 RID: 1121
	// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x000C8E38 File Offset: 0x000C7038
	// (set) Token: 0x06001EE7 RID: 7911 RVA: 0x000C8E40 File Offset: 0x000C7040
	[Stat(eStatType.HealthRegeneration, null)]
	[Foldout(eStatFoldouts.Health)]
	public Stat HealthRegeneration { get; set; }

	// Token: 0x17000462 RID: 1122
	// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x000C8E4C File Offset: 0x000C704C
	// (set) Token: 0x06001EE9 RID: 7913 RVA: 0x000C8E54 File Offset: 0x000C7054
	[Stat(eStatType.DeflectionMagnitude, null)]
	public Stat DeflectionMagnitude { get; set; }

	// Token: 0x17000463 RID: 1123
	// (get) Token: 0x06001EEA RID: 7914 RVA: 0x000C8E60 File Offset: 0x000C7060
	// (set) Token: 0x06001EEB RID: 7915 RVA: 0x000C8E68 File Offset: 0x000C7068
	[Stat(eStatType.StrongOnPowerUpXPMissions, null)]
	[Foldout(eStatFoldouts.Spirit_Type)]
	public Stat StrongOnPowerUpXPMissions { get; set; }

	// Token: 0x17000464 RID: 1124
	// (get) Token: 0x06001EEC RID: 7916 RVA: 0x000C8E74 File Offset: 0x000C7074
	// (set) Token: 0x06001EED RID: 7917 RVA: 0x000C8E7C File Offset: 0x000C707C
	[Stat(eStatType.StrongOnPowerUpMaterialMissions, null)]
	[Foldout(eStatFoldouts.Spirit_Type)]
	public Stat StrongOnPowerUpMaterialMissions { get; set; }

	// Token: 0x17000465 RID: 1125
	// (get) Token: 0x06001EEE RID: 7918 RVA: 0x000C8E88 File Offset: 0x000C7088
	// (set) Token: 0x06001EEF RID: 7919 RVA: 0x000C8E90 File Offset: 0x000C7090
	[Foldout(eStatFoldouts.Spirit_Type)]
	[Stat(eStatType.StrongOnEvoMaterialMissions, null)]
	public Stat StrongOnEvoMaterialMissions { get; set; }

	// Token: 0x17000466 RID: 1126
	// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x000C8E9C File Offset: 0x000C709C
	// (set) Token: 0x06001EF1 RID: 7921 RVA: 0x000C8EA4 File Offset: 0x000C70A4
	[Foldout(eStatFoldouts.Spirit_Type)]
	[Stat(eStatType.StrongOnSpiritFinderMissions, null)]
	public Stat StrongOnSpiritFinderMissions { get; set; }

	// Token: 0x17000467 RID: 1127
	// (get) Token: 0x06001EF2 RID: 7922 RVA: 0x000C8EB0 File Offset: 0x000C70B0
	// (set) Token: 0x06001EF3 RID: 7923 RVA: 0x000C8EB8 File Offset: 0x000C70B8
	[Stat(eStatType.StrongOnGearFinderMissions, null)]
	[Foldout(eStatFoldouts.Spirit_Type)]
	public Stat StrongOnGearFinderMissions { get; set; }

	// Token: 0x17000468 RID: 1128
	// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x000C8EC4 File Offset: 0x000C70C4
	// (set) Token: 0x06001EF5 RID: 7925 RVA: 0x000C8ECC File Offset: 0x000C70CC
	[Stat(eStatType.StrongOnGoldFinderMissions, null)]
	[Foldout(eStatFoldouts.Spirit_Type)]
	public Stat StrongOnGoldFinderMissions { get; set; }

	// Token: 0x17000469 RID: 1129
	// (get) Token: 0x06001EF6 RID: 7926 RVA: 0x000C8ED8 File Offset: 0x000C70D8
	// (set) Token: 0x06001EF7 RID: 7927 RVA: 0x000C8EE0 File Offset: 0x000C70E0
	[Foldout(eStatFoldouts.Spirit_Type)]
	[Stat(eStatType.StrongOnConsumableFinderMissions, null)]
	public Stat StrongOnConsumableFinderMissions { get; set; }

	// Token: 0x1700046A RID: 1130
	// (get) Token: 0x06001EF8 RID: 7928 RVA: 0x000C8EEC File Offset: 0x000C70EC
	// (set) Token: 0x06001EF9 RID: 7929 RVA: 0x000C8EF4 File Offset: 0x000C70F4
	[Stat(eStatType.LuckyMissions, null)]
	public Stat LuckyMissions { get; set; }

	// Token: 0x1700046B RID: 1131
	// (get) Token: 0x06001EFA RID: 7930 RVA: 0x000C8F00 File Offset: 0x000C7100
	// (set) Token: 0x06001EFB RID: 7931 RVA: 0x000C8F08 File Offset: 0x000C7108
	[Stat(eStatType.StrongOnCartelMissions, null)]
	[Foldout(eStatFoldouts.Spirit_Type)]
	public Stat StrongOnCartelMissions { get; set; }

	// Token: 0x1700046C RID: 1132
	// (get) Token: 0x06001EFC RID: 7932 RVA: 0x000C8F14 File Offset: 0x000C7114
	// (set) Token: 0x06001EFD RID: 7933 RVA: 0x000C8F1C File Offset: 0x000C711C
	[Stat(eStatType.StrongOnBattleRunMissions, null)]
	[Foldout(eStatFoldouts.Spirit_Type)]
	public Stat StrongOnBattleRunMissions { get; set; }

	// Token: 0x1700046D RID: 1133
	// (get) Token: 0x06001EFE RID: 7934 RVA: 0x000C8F28 File Offset: 0x000C7128
	// (set) Token: 0x06001EFF RID: 7935 RVA: 0x000C8F30 File Offset: 0x000C7130
	[Foldout(eStatFoldouts.Spirit_Type)]
	[Stat(eStatType.StrongOnResistanceMissions, null)]
	public Stat StrongOnResistanceMissions { get; set; }

	// Token: 0x1700046E RID: 1134
	// (get) Token: 0x06001F00 RID: 7936 RVA: 0x000C8F3C File Offset: 0x000C713C
	// (set) Token: 0x06001F01 RID: 7937 RVA: 0x000C8F44 File Offset: 0x000C7144
	[Foldout(eStatFoldouts.Spirit_Type)]
	[Stat(eStatType.StrongOnShipPartFinder, null)]
	public Stat StrongOnShipPartFinder { get; set; }

	// Token: 0x1700046F RID: 1135
	// (get) Token: 0x06001F02 RID: 7938 RVA: 0x000C8F50 File Offset: 0x000C7150
	// (set) Token: 0x06001F03 RID: 7939 RVA: 0x000C8F58 File Offset: 0x000C7158
	[Foldout(eStatFoldouts.Spirit_Type)]
	[Stat(eStatType.StrongOnFactionMissions, typeof(eFaction))]
	public StatModifierMetaStat StrongOnFactionMissions { get; set; }

	// Token: 0x17000470 RID: 1136
	// (get) Token: 0x06001F04 RID: 7940 RVA: 0x000C8F64 File Offset: 0x000C7164
	// (set) Token: 0x06001F05 RID: 7941 RVA: 0x000C8F6C File Offset: 0x000C716C
	[Foldout(eStatFoldouts.Spirit_Type)]
	[Stat(eStatType.LeadershipForSpiritType, typeof(SpiritModel.eType))]
	public StatModifierMetaStat LeadershipForSpiritType { get; set; }

	// Token: 0x17000471 RID: 1137
	// (get) Token: 0x06001F06 RID: 7942 RVA: 0x000C8F78 File Offset: 0x000C7178
	// (set) Token: 0x06001F07 RID: 7943 RVA: 0x000C8F80 File Offset: 0x000C7180
	[Stat(eStatType.LeadershipForBackground, typeof(SpiritModel.eBackground))]
	[Foldout(eStatFoldouts.Spirit_Type)]
	public StatModifierMetaStat LeadershipForBackground { get; set; }

	// Token: 0x17000472 RID: 1138
	// (get) Token: 0x06001F08 RID: 7944 RVA: 0x000C8F8C File Offset: 0x000C718C
	// (set) Token: 0x06001F09 RID: 7945 RVA: 0x000C8F94 File Offset: 0x000C7194
	[Stat(eStatType.CooldownReduction, null)]
	public Stat CooldownReduction { get; set; }

	// Token: 0x17000473 RID: 1139
	// (get) Token: 0x06001F0A RID: 7946 RVA: 0x000C8FA0 File Offset: 0x000C71A0
	public static int MaxStatIntValue
	{
		get
		{
			if (StatsComponent._maxStatIntValue == 0)
			{
				foreach (object obj in Enum.GetValues(typeof(eStatType)))
				{
					eStatType a = (eStatType)((int)obj);
					StatsComponent._maxStatIntValue = Mathf.Max((int)a, StatsComponent._maxStatIntValue);
				}
			}
			return StatsComponent._maxStatIntValue;
		}
	}

	// Token: 0x06001F0B RID: 7947 RVA: 0x000C9030 File Offset: 0x000C7230
	public static StatAttribute GetStatAttribute(eStatType stat)
	{
		if (StatsComponent._statAttributes == null)
		{
			StatsComponent._statAttributes = new Dictionary<eStatType, StatAttribute>();
			foreach (PropertyInfo propertyInfo in typeof(StatsComponent).GetProperties())
			{
				foreach (Attribute attribute in propertyInfo.GetCustomAttributes(true))
				{
					if (attribute is StatAttribute)
					{
						StatAttribute statAttribute = attribute as StatAttribute;
						StatsComponent._statAttributes[statAttribute.StatType] = statAttribute;
					}
				}
			}
		}
		StatAttribute result = null;
		StatsComponent._statAttributes.TryGetValue(stat, out result);
		return result;
	}

	// Token: 0x06001F0C RID: 7948 RVA: 0x000C90E0 File Offset: 0x000C72E0
	public Stat GetStat(eStatType stat)
	{
		if (this._allStats == null)
		{
			return null;
		}
		Stat result = null;
		this._allStats.TryGetValue((int)stat, out result);
		return result;
	}

	// Token: 0x06001F0D RID: 7949 RVA: 0x000C910C File Offset: 0x000C730C
	public MetaStat GetMetaStat(eStatType stat)
	{
		if (this._allMetaStats == null)
		{
			return null;
		}
		MetaStat result = null;
		this._allMetaStats.TryGetValue((int)stat, out result);
		return result;
	}

	// Token: 0x06001F0E RID: 7950 RVA: 0x000C9138 File Offset: 0x000C7338
	private void PullStatsFromModel(CharacterTuningData tuningData)
	{
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		dictionary.Add("Level", (float)this.Level);
		dictionary.Add("DungeonScalar", GameStateManager.Instance.GetDungeonScalars().metapowerScale);
		dictionary.Add("DungeonScalarMetapower", GameStateManager.Instance.GetDungeonScalars().metapowerScale);
		dictionary.Add("DungeonScalarDamage", GameStateManager.Instance.GetDungeonScalars().damageScale);
		dictionary.Add("DungeonScalarHealth", GameStateManager.Instance.GetDungeonScalars().healthScale);
		BasicStatsUtils.PullBasicStatsFromModel(this, this._characterModel, dictionary);
		if (tuningData != null)
		{
			if (tuningData.AttackRangeModifier != 0f)
			{
				this.Range.BaseValue *= 1f + tuningData.AttackRangeModifier;
			}
			if (tuningData.MovementSpeedModifier != 0f)
			{
				this.MovementSpeed.BaseValue *= 1f + tuningData.MovementSpeedModifier;
			}
			if (tuningData.AttackSpeedModifier != 0f)
			{
				this.AttackSpeed.BaseValue *= 1f + tuningData.AttackSpeedModifier;
			}
		}
		if (this._characterModel.team != eTeamId.Player)
		{
			GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
			if (gameState != null && gameState.Dungeon != null)
			{
				QuestDifficulty.QuestDifficultyType taskDifficulty = DungeonSetupManager.Instance.TaskDifficulty;
				int diff = (int)((taskDifficulty == QuestDifficulty.QuestDifficultyType.Unknown) ? gameState.Dungeon.difficulty : ((eDungeonDifficulty)taskDifficulty));
				float dungeonMetaPower = gameState.Dungeon.GetDungeonMetaPower(gameState.DungeonLevel, diff);
				this.MaxHitPoints.BaseValue *= dungeonMetaPower / 20f;
				this.Damage.BaseValue *= dungeonMetaPower / 20f;
			}
		}
		foreach (Stat stat in this._allStats.Values)
		{
			stat.CharacterLevel = this.Level;
		}
	}

	// Token: 0x06001F0F RID: 7951 RVA: 0x000C9368 File Offset: 0x000C7568
	private void InitStats()
	{
		this._allStats = new Dictionary<int, Stat>();
		this._allMetaStats = new Dictionary<int, MetaStat>();
		BasicStatsUtils.InitStats(this, this._allStats, this._allMetaStats);
	}

	// Token: 0x06001F10 RID: 7952 RVA: 0x000C93A0 File Offset: 0x000C75A0
	public void UpdateBaseRange(float baseRange)
	{
		this.Range.BaseValue = baseRange;
	}

	// Token: 0x06001F11 RID: 7953 RVA: 0x000C93B0 File Offset: 0x000C75B0
	public void ClearAllStatsModifiers()
	{
		if (this._allStats != null && this._allStats.Count > 0)
		{
			foreach (KeyValuePair<int, Stat> keyValuePair in this._allStats)
			{
				keyValuePair.Value.ClearModifiers();
			}
		}
	}

	// Token: 0x04001751 RID: 5969
	public bool shouldLogDamage;

	// Token: 0x04001752 RID: 5970
	private CharacterModel _characterModel;

	// Token: 0x04001753 RID: 5971
	private EffectReceiver _effectReceiver;

	// Token: 0x04001754 RID: 5972
	private ConditionComponent _conditions;

	// Token: 0x04001755 RID: 5973
	protected ProcManager _procManager;

	// Token: 0x04001756 RID: 5974
	protected ReplicationView _viewRPC;

	// Token: 0x04001757 RID: 5975
	private eTeamId _team;

	// Token: 0x04001758 RID: 5976
	private int _level = 1;

	// Token: 0x04001759 RID: 5977
	private HealthResource _healthResource;

	// Token: 0x0400175A RID: 5978
	private TempHealthResource _tempHealthResource;

	// Token: 0x0400175B RID: 5979
	private ManaResource _manaResource;

	// Token: 0x0400175C RID: 5980
	private EnergyResource _energyResource;

	// Token: 0x0400175D RID: 5981
	private int _percentEventIndex;

	// Token: 0x0400175E RID: 5982
	private List<PercentEventModel> _percentEventList;

	// Token: 0x0400175F RID: 5983
	private NetworkOwnershipComponent _network;

	// Token: 0x04001760 RID: 5984
	private eDamageType _elementalType;

	// Token: 0x04001761 RID: 5985
	private bool _hasDied;

	// Token: 0x04001762 RID: 5986
	private float _timeSinceRegen;

	// Token: 0x04001763 RID: 5987
	private float _damageDealt;

	// Token: 0x04001764 RID: 5988
	private float _damageReceived;

	// Token: 0x04001765 RID: 5989
	private StatsSnapshot _snapShot;

	// Token: 0x04001766 RID: 5990
	private GameObject _latestDamageSource;

	// Token: 0x04001767 RID: 5991
	private static Dictionary<eStatType, StatAttribute> _statAttributes;

	// Token: 0x04001768 RID: 5992
	private Dictionary<int, Stat> _allStats;

	// Token: 0x04001769 RID: 5993
	private Dictionary<int, MetaStat> _allMetaStats;

	// Token: 0x0400176A RID: 5994
	private static int _maxStatIntValue;

	// Token: 0x02000B6E RID: 2926
	// (Invoke) Token: 0x060058F4 RID: 22772
	public delegate void OnHitPointsChange(float newHitPoints, bool crit);

	// Token: 0x02000B6F RID: 2927
	// (Invoke) Token: 0x060058F8 RID: 22776
	public delegate void OnManaChange(float newValue);

	// Token: 0x02000B70 RID: 2928
	// (Invoke) Token: 0x060058FC RID: 22780
	public delegate void OnEnergyChange(float newValue);

	// Token: 0x02000B71 RID: 2929
	// (Invoke) Token: 0x06005900 RID: 22784
	public delegate void OnAttackedBy(GameObject attacker);

	// Token: 0x02000B72 RID: 2930
	// (Invoke) Token: 0x06005904 RID: 22788
	public delegate void OnTakeDamage(DamageComputation damage);

	// Token: 0x02000B73 RID: 2931
	// (Invoke) Token: 0x06005908 RID: 22792
	public delegate void OnHeal(float amout);
}
