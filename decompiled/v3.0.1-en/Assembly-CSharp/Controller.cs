using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Replication;
using UnityEngine;

// Token: 0x020002BF RID: 703
public class Controller : BaseComponent
{
	// Token: 0x1400002E RID: 46
	// (add) Token: 0x06001783 RID: 6019 RVA: 0x000A5BC0 File Offset: 0x000A3DC0
	// (remove) Token: 0x06001784 RID: 6020 RVA: 0x000A5BDC File Offset: 0x000A3DDC
	public event System.Action<float> onSizeChanged;

	// Token: 0x17000346 RID: 838
	// (get) Token: 0x06001785 RID: 6021 RVA: 0x000A5BF8 File Offset: 0x000A3DF8
	// (set) Token: 0x06001786 RID: 6022 RVA: 0x000A5C00 File Offset: 0x000A3E00
	public GameObject nameUI
	{
		get
		{
			return this._nameUI;
		}
		set
		{
			this._nameUI = value;
		}
	}

	// Token: 0x17000347 RID: 839
	// (get) Token: 0x06001787 RID: 6023 RVA: 0x000A5C0C File Offset: 0x000A3E0C
	public CharacterComponent CharacterComponent
	{
		get
		{
			return this._characterComponent;
		}
	}

	// Token: 0x17000348 RID: 840
	// (set) Token: 0x06001788 RID: 6024 RVA: 0x000A5C14 File Offset: 0x000A3E14
	protected int Seed
	{
		set
		{
			this._randomSeedGenerator = new System.Random(value);
		}
	}

	// Token: 0x17000349 RID: 841
	// (get) Token: 0x06001789 RID: 6025 RVA: 0x000A5C24 File Offset: 0x000A3E24
	// (set) Token: 0x0600178A RID: 6026 RVA: 0x000A5C2C File Offset: 0x000A3E2C
	public float SizeScale
	{
		get
		{
			return this._sizeScale;
		}
		private set
		{
			this._sizeScale = value;
			if (this.SkinnedRigPrefab != null)
			{
				this.SkinnedRigPrefab.transform.localScale = Vector3.one * this._sizeScale;
			}
			if (this.shadow != null)
			{
				this.shadow.transform.localScale = Vector3.one * this._sizeScale;
			}
			if (base.GetComponent<Collider>() != null)
			{
				(base.GetComponent<Collider>() as BoxCollider).size = this._originalColliderSize * this._sizeScale;
			}
			if (this.onSizeChanged != null)
			{
				this.onSizeChanged(this._sizeScale);
			}
		}
	}

	// Token: 0x1700034A RID: 842
	// (get) Token: 0x0600178B RID: 6027 RVA: 0x000A5CF0 File Offset: 0x000A3EF0
	public int SlotSize
	{
		get
		{
			if (this._characterModel != null)
			{
				return Mathf.RoundToInt(Mathf.Clamp((float)this._characterModel.slotSize * this.SizeScale, 1f, 2f));
			}
			return 1;
		}
	}

	// Token: 0x1700034B RID: 843
	// (get) Token: 0x0600178C RID: 6028 RVA: 0x000A5D38 File Offset: 0x000A3F38
	public StatsComponent Stats
	{
		get
		{
			return this._statsComponent;
		}
	}

	// Token: 0x1700034C RID: 844
	// (get) Token: 0x0600178D RID: 6029 RVA: 0x000A5D40 File Offset: 0x000A3F40
	public AbilityComponent AbilityComponent
	{
		get
		{
			return this._abilityComponent;
		}
	}

	// Token: 0x1700034D RID: 845
	// (get) Token: 0x0600178E RID: 6030 RVA: 0x000A5D48 File Offset: 0x000A3F48
	public CharacterTargetingComponent Targeting
	{
		get
		{
			return this._targetingComponent;
		}
	}

	// Token: 0x1700034E RID: 846
	// (get) Token: 0x0600178F RID: 6031 RVA: 0x000A5D50 File Offset: 0x000A3F50
	public CombatController CombatController
	{
		get
		{
			return this._combatController;
		}
	}

	// Token: 0x1700034F RID: 847
	// (get) Token: 0x06001790 RID: 6032 RVA: 0x000A5D58 File Offset: 0x000A3F58
	// (set) Token: 0x06001791 RID: 6033 RVA: 0x000A5D60 File Offset: 0x000A3F60
	public GameObject SkinnedRigPrefab
	{
		get
		{
			return this._skinnedRigPrefabInstance;
		}
		protected set
		{
			this._skinnedRigPrefabInstance = value;
		}
	}

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x06001792 RID: 6034 RVA: 0x000A5D6C File Offset: 0x000A3F6C
	public CharacterModel CharacterModel
	{
		get
		{
			return this._characterModel;
		}
	}

	// Token: 0x17000351 RID: 849
	// (get) Token: 0x06001793 RID: 6035 RVA: 0x000A5D74 File Offset: 0x000A3F74
	public List<Controller> SpawnedCharacters
	{
		get
		{
			return this._spawnedCharacters;
		}
	}

	// Token: 0x06001794 RID: 6036 RVA: 0x000A5D7C File Offset: 0x000A3F7C
	public bool IsEnemy(eTeamId otherTeam)
	{
		return this.CharacterModel.team.IsEnemy(otherTeam);
	}

	// Token: 0x06001795 RID: 6037 RVA: 0x000A5D90 File Offset: 0x000A3F90
	public bool IsAlly(eTeamId otherTeam)
	{
		return this.CharacterModel.team.IsAlly(otherTeam);
	}

	// Token: 0x06001796 RID: 6038 RVA: 0x000A5DA4 File Offset: 0x000A3FA4
	protected void InitializeSize()
	{
		this._statsComponent.Size.onStatModified += this.OnSizeChanged;
		if (base.GetComponent<Collider>() != null)
		{
			this._originalColliderSize = (base.GetComponent<Collider>() as BoxCollider).size;
		}
		this.SizeScale = this._statsComponent.Size.Value;
	}

	// Token: 0x06001797 RID: 6039 RVA: 0x000A5E0C File Offset: 0x000A400C
	public void OnSizeChanged()
	{
		this._sizeTarget = this._statsComponent.Size.Value;
		base.StopCoroutine("ChangeSize");
		base.StartCoroutine("ChangeSize", this._sizeScale);
	}

	// Token: 0x06001798 RID: 6040 RVA: 0x000A5E54 File Offset: 0x000A4054
	private IEnumerator ChangeSize(float originalSize)
	{
		float timeToLerp = Mathf.Abs(this._sizeTarget - originalSize) / GlobalBalanceData.Instance.sizeScalingSpeed;
		float currentTime = 0f;
		while (currentTime < timeToLerp)
		{
			yield return null;
			currentTime += UnityEngine.Time.deltaTime;
			this.SizeScale = Mathf.Lerp(originalSize, this._sizeTarget, currentTime / timeToLerp);
		}
		this.SizeScale = this._sizeTarget;
		yield break;
	}

	// Token: 0x06001799 RID: 6041 RVA: 0x000A5E80 File Offset: 0x000A4080
	public void SetAsQuestTarget(bool isActive)
	{
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		if (isActive)
		{
			if (this._currentlyPlayingEffect == null)
			{
				EffectContext effectContext = EffectContext.Create();
				effectContext.Initialize(base.gameObject, base.gameObject, null);
				this._currentlyPlayingEffect = this._selectionEffect.CreateAndCast(base.gameObject, base.gameObject, effectContext);
				EventManager.instance.AddListener<OnDamageEvent>(new EventManager.EventDelegate<OnDamageEvent>(this.OnDamage), 0);
				EventManager.instance.AddListener<OnDeathEvent>(new EventManager.EventDelegate<OnDeathEvent>(this.OnDeath), 0);
			}
		}
		else if (this._currentlyPlayingEffect != null)
		{
			EventManager.instance.RemoveListener<OnDeathEvent>(new EventManager.EventDelegate<OnDeathEvent>(this.OnDeath));
			EventManager.instance.RemoveListener<OnDamageEvent>(new EventManager.EventDelegate<OnDamageEvent>(this.OnDamage));
			this._currentlyPlayingEffect.Remove();
			this._currentlyPlayingEffect = null;
		}
	}

	// Token: 0x0600179A RID: 6042 RVA: 0x000A5F64 File Offset: 0x000A4164
	public virtual bool CanFireAbilityOn(Ability ability, GameObject target, Vector3? position)
	{
		return true;
	}

	// Token: 0x0600179B RID: 6043 RVA: 0x000A5F68 File Offset: 0x000A4168
	public float GetResourceValue(eResourceType resourceType, bool percent)
	{
		CappedResource resource = this._statsComponent.GetResource(resourceType);
		return (!percent) ? resource.Value : resource.Normalized;
	}

	// Token: 0x0600179C RID: 6044 RVA: 0x000A5F9C File Offset: 0x000A419C
	public void ForceTeleport(Vector3 position, Quaternion rotation)
	{
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			this.ForceTeleportRPC(position, rotation);
		}
		else if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null) && this._viewRPC != null)
		{
			this.ForceTeleportRPC(position, rotation);
			this._viewRPC.RPC("ForceTeleportRPC", RPCMode.Others, new object[]
			{
				position,
				rotation
			});
		}
	}

	// Token: 0x0600179D RID: 6045 RVA: 0x000A601C File Offset: 0x000A421C
	[FusionRPC]
	protected void ForceTeleportRPC(Vector3 position, Quaternion rotation)
	{
		EffectModel effectModel = (EffectModel)FusionLoader.Load("PlayMaker/TeleportEffect", eFileExtension.ASSET);
		EffectContext effectContext = EffectContext.Create();
		effectContext.Initialize(base.gameObject, position, null);
		effectModel.Preload();
		effectModel.CreateAndCast(base.gameObject, position, effectContext);
		base.gameObject.transform.rotation = rotation;
	}

	// Token: 0x0600179E RID: 6046 RVA: 0x000A6074 File Offset: 0x000A4274
	public void CastAbility(int abilityIndex, GameObject target, Vector3? position)
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null) && this._abilityComponent.IsAvailable(abilityIndex))
		{
			if (this._isAbilityWaiting && abilityIndex != this._waitingAbilityIndex)
			{
				this._abilityComponent.GetAbility(this._waitingAbilityIndex).EndInterrupt();
			}
			this.CastAbilityReceivedRPC(abilityIndex, target, position);
			if (this._viewRPC != null)
			{
				if (target == null)
				{
					this._viewRPC.RPC("CastAbilityRPC", RPCMode.Others, new object[]
					{
						abilityIndex,
						null,
						position
					});
				}
				else
				{
					this._viewRPC.RPC("CastAbilityRPC", RPCMode.Others, new object[]
					{
						abilityIndex,
						target.GetComponent<ReplicationView>().viewId,
						position
					});
				}
			}
		}
	}

	// Token: 0x0600179F RID: 6047 RVA: 0x000A6160 File Offset: 0x000A4360
	public void FinishAbility(int abilityIndex, float actualDuration)
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.FinishAbilityRPC(abilityIndex, actualDuration);
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("FinishAbilityRPC", RPCMode.Others, new object[]
				{
					abilityIndex,
					actualDuration
				});
			}
		}
	}

	// Token: 0x060017A0 RID: 6048 RVA: 0x000A61C0 File Offset: 0x000A43C0
	public void ApplyAbility(int abilityIndex, GameObject target, Vector3? position)
	{
		if (!NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			return;
		}
		this.ApplyAbilityReceivedRPC(abilityIndex, target, position);
		if (this._viewRPC != null)
		{
			if (null == target)
			{
				this._viewRPC.RPC("ApplyAbilityRPC", RPCMode.Others, new object[]
				{
					abilityIndex,
					null,
					position
				});
			}
			else
			{
				this._viewRPC.RPC("ApplyAbilityRPC", RPCMode.Others, new object[]
				{
					abilityIndex,
					target.GetComponent<ReplicationView>().viewId,
					position
				});
			}
		}
	}

	// Token: 0x060017A1 RID: 6049 RVA: 0x000A6270 File Offset: 0x000A4470
	public void EndAbility(int abilityIndex)
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.EndAbilityRPC(abilityIndex);
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("EndAbilityRPC", RPCMode.Others, new object[]
				{
					abilityIndex
				});
			}
		}
	}

	// Token: 0x060017A2 RID: 6050 RVA: 0x000A62C8 File Offset: 0x000A44C8
	public void InterruptAbility()
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.InterruptAbilityRPC();
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("InterruptAbilityRPC", RPCMode.Others, new object[0]);
			}
		}
	}

	// Token: 0x060017A3 RID: 6051 RVA: 0x000A6314 File Offset: 0x000A4514
	public void FinishAbilityAnimation()
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.FinishAbilityAnimationRPC();
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("FinishAbilityAnimationRPC", RPCMode.Others, new object[0]);
			}
		}
	}

	// Token: 0x060017A4 RID: 6052 RVA: 0x000A6360 File Offset: 0x000A4560
	public Ability FindAbility(string abilityName)
	{
		return this._abilityComponent.FindAbility(abilityName);
	}

	// Token: 0x060017A5 RID: 6053 RVA: 0x000A6370 File Offset: 0x000A4570
	public Ability GetAbility(int abilityIndex)
	{
		return this._abilityComponent.GetAbility(abilityIndex);
	}

	// Token: 0x060017A6 RID: 6054 RVA: 0x000A6380 File Offset: 0x000A4580
	public void StartPreparingToCast(int index)
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			this.StartPreparingToCastRPC(index);
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("StartPreparingToCastRPC", RPCMode.Others, new object[]
				{
					index
				});
			}
		}
	}

	// Token: 0x060017A7 RID: 6055 RVA: 0x000A63D8 File Offset: 0x000A45D8
	public void UpdatePreparingAbility(Vector3 position)
	{
		if (this._isAbilityWaiting)
		{
			this._abilityComponent.GetAbility(this._waitingAbilityIndex).UpdatePreparingTarget(position);
		}
	}

	// Token: 0x060017A8 RID: 6056 RVA: 0x000A6408 File Offset: 0x000A4608
	public void AddSpawnedCharacter(GameObject spawnedCharacter)
	{
		Controller component = spawnedCharacter.GetComponent<Controller>();
		if (component != null)
		{
			this._spawnedCharacters.Add(component);
			component._statsComponent.onDeath += this.OnSpawnedEnemyDeath;
		}
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x000A644C File Offset: 0x000A464C
	public Transform GetHUDAnchor()
	{
		if (this._hudAnchor == null)
		{
			this._hudAnchor = base.transform.FindChild("HUDAnchor");
		}
		return this._hudAnchor;
	}

	// Token: 0x060017AA RID: 6058 RVA: 0x000A647C File Offset: 0x000A467C
	protected void Awake()
	{
		EffectPrefabModel effectPrefabModel = ScriptableObject.CreateInstance<EffectPrefabModel>();
		effectPrefabModel.location = EffectPrefabModel.eLocation.TargetHead;
		effectPrefabModel.duration = -1f;
		effectPrefabModel.updateEveryFrame = true;
		this._selectionEffect = effectPrefabModel;
		this._characterComponent = base.GetComponent<CharacterComponent>();
		this._statsComponent = base.GetComponent<StatsComponent>();
		this._viewRPC = base.FindReplicationViewForComponent<Controller>();
		this._abilityComponent = base.GetComponent<AbilityComponent>();
		this._targetingComponent = base.GetComponent<CharacterTargetingComponent>();
		this._combatController = base.GetComponent<CombatController>();
		this._nameUI = null;
		if (this._statsComponent != null)
		{
			this._statsComponent.onDeath += this.OnSelfDeath;
		}
	}

	// Token: 0x060017AB RID: 6059 RVA: 0x000A6528 File Offset: 0x000A4728
	protected virtual void OnDisable()
	{
		if (TeamManager.HasInstance)
		{
			TeamManager.Instance.UnregisterTeamMember(this);
		}
	}

	// Token: 0x060017AC RID: 6060 RVA: 0x000A6540 File Offset: 0x000A4740
	[FusionRPC]
	protected void CastAbilityRPC(int abilityIndex, ViewId? targetViewId, Vector3? position)
	{
		this.CastAbilityReceivedRPC(abilityIndex, (targetViewId == null) ? null : Manager.GetObjectFromViewId(targetViewId.GetValueOrDefault()), position);
	}

	// Token: 0x060017AD RID: 6061 RVA: 0x000A6574 File Offset: 0x000A4774
	protected void CastAbilityReceivedRPC(int abilityIndex, GameObject target, Vector3? position)
	{
		if (this._isAbilityWaiting)
		{
			this._isAbilityWaiting = false;
			this._waitingAbilityIndex = -1;
		}
		this._abilityComponent.CastAbility(abilityIndex, target, position);
	}

	// Token: 0x060017AE RID: 6062 RVA: 0x000A65AC File Offset: 0x000A47AC
	[FusionRPC]
	protected void FinishAbilityRPC(int abilityIndex, float actualDuration)
	{
		Ability ability = this._abilityComponent.GetAbility(abilityIndex);
		if (ability != null)
		{
			ability.FinishCastingHitEffects(actualDuration);
			ability.EndFinish();
		}
	}

	// Token: 0x060017AF RID: 6063 RVA: 0x000A65DC File Offset: 0x000A47DC
	[FusionRPC]
	protected void ApplyAbilityRPC(int index, ViewId? targetViewId, Vector3? position)
	{
		this.ApplyAbilityReceivedRPC(index, (targetViewId == null) ? null : Manager.GetObjectFromViewId(targetViewId.GetValueOrDefault()), position);
	}

	// Token: 0x060017B0 RID: 6064 RVA: 0x000A6610 File Offset: 0x000A4810
	protected void ApplyAbilityReceivedRPC(int index, GameObject target, Vector3? position)
	{
		Ability ability = this._abilityComponent.GetAbility(index);
		if (ability != null)
		{
			ability.ApplyHitEffects(target, position);
		}
	}

	// Token: 0x060017B1 RID: 6065 RVA: 0x000A663C File Offset: 0x000A483C
	[FusionRPC]
	protected void EndAbilityRPC(int index)
	{
		this._isAbilityWaiting = false;
		this._waitingAbilityIndex = -1;
		Ability ability = this._abilityComponent.GetAbility(index);
		if (ability != null)
		{
			ability.EndFinish();
		}
	}

	// Token: 0x060017B2 RID: 6066 RVA: 0x000A6670 File Offset: 0x000A4870
	[FusionRPC]
	protected void InterruptAbilityRPC()
	{
		this._characterComponent.InterruptCasting();
	}

	// Token: 0x060017B3 RID: 6067 RVA: 0x000A6680 File Offset: 0x000A4880
	[FusionRPC]
	protected void StartPreparingToCastRPC(int index)
	{
		Ability ability = this._abilityComponent.GetAbility(index);
		if (ability != null)
		{
			this._isAbilityWaiting = true;
			this._waitingAbilityIndex = index;
			ability.StartPreparingToCast();
		}
	}

	// Token: 0x060017B4 RID: 6068 RVA: 0x000A66B4 File Offset: 0x000A48B4
	[FusionRPC]
	protected void FinishAbilityAnimationRPC()
	{
		this._characterComponent.AnimController.SetDesiredState(eCharacterStateCommand.Idle);
	}

	// Token: 0x060017B5 RID: 6069 RVA: 0x000A66C8 File Offset: 0x000A48C8
	private void OnDamage(OnDamageEvent e)
	{
		if (this._currentlyPlayingEffect != null && e.target == base.gameObject)
		{
			this.SetAsQuestTarget(false);
		}
	}

	// Token: 0x060017B6 RID: 6070 RVA: 0x000A6700 File Offset: 0x000A4900
	private void OnDeath(OnDeathEvent e)
	{
		if (this._currentlyPlayingEffect != null && e.target == base.gameObject)
		{
			this.SetAsQuestTarget(false);
		}
	}

	// Token: 0x060017B7 RID: 6071 RVA: 0x000A6738 File Offset: 0x000A4938
	private void OnSpawnedEnemyDeath(GameObject killed, GameObject killer, bool isForceKill)
	{
		Controller controller = this._spawnedCharacters.Find((Controller match) => match.gameObject == killed);
		if (controller != null)
		{
			controller._statsComponent.onDeath -= this.OnSpawnedEnemyDeath;
			this._spawnedCharacters.Remove(controller);
		}
	}

	// Token: 0x060017B8 RID: 6072 RVA: 0x000A679C File Offset: 0x000A499C
	private void OnSelfDeath(GameObject killed, GameObject killer, bool isForceKill)
	{
		for (int i = 0; i < this._spawnedCharacters.Count; i++)
		{
			this._spawnedCharacters[i]._statsComponent.onDeath -= this.OnSpawnedEnemyDeath;
		}
		this._spawnedCharacters.Clear();
	}

	// Token: 0x060017B9 RID: 6073 RVA: 0x000A67F4 File Offset: 0x000A49F4
	protected IEnumerator RefreshSeedCoroutine()
	{
		WaitForSeconds wait = new WaitForSeconds(5f);
		for (;;)
		{
			this.RefreshSeeds();
			yield return wait;
		}
		yield break;
	}

	// Token: 0x060017BA RID: 6074 RVA: 0x000A6810 File Offset: 0x000A4A10
	protected virtual void RefreshSeeds()
	{
		this.CombatController.SetSeed(this._randomSeedGenerator.Next());
		this.AbilityComponent.SetSeed(this._randomSeedGenerator.Next());
	}

	// Token: 0x060017BB RID: 6075 RVA: 0x000A684C File Offset: 0x000A4A4C
	protected List<GameObject> FindFriendsInRadius(int layer, float radius, Vector3? aroundPosition, bool returnFirstMatch = false)
	{
		List<GameObject> list = new List<GameObject>();
		int layerMask = 1 << layer;
		Vector3 startPosition = (aroundPosition == null) ? base.transform.position : aroundPosition.Value;
		Collider[] array = Physics.OverlapSphere(startPosition, radius, layerMask);
		if (array.Length == 0)
		{
			return list;
		}
		Array.Sort<Collider>(array, delegate(Collider a, Collider b)
		{
			Vector3 vector = a.transform.position - startPosition;
			Vector3 vector2 = b.transform.position - startPosition;
			float num = vector.magnitude / radius;
			float value = vector2.magnitude / radius;
			return num.CompareTo(value);
		});
		foreach (Collider collider in array)
		{
			if (!(collider.gameObject.name == base.gameObject.name))
			{
				BaseStatsComponent component = collider.GetComponent<BaseStatsComponent>();
				if (!(collider.GetComponent<PixieLogicComponent>() != null))
				{
					if (this.IsAlly(component.Team))
					{
						list.Add(collider.gameObject);
						if (returnFirstMatch)
						{
							return list;
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x04001309 RID: 4873
	private const float TimeBetweenSeedRefresh = 5f;

	// Token: 0x0400130A RID: 4874
	private GameObject _nameUI;

	// Token: 0x0400130B RID: 4875
	protected CharacterComponent _characterComponent;

	// Token: 0x0400130C RID: 4876
	public GameObject shadow;

	// Token: 0x0400130D RID: 4877
	private Vector3 _originalColliderSize;

	// Token: 0x0400130E RID: 4878
	private System.Random _randomSeedGenerator;

	// Token: 0x0400130F RID: 4879
	private float _sizeScale = 1f;

	// Token: 0x04001310 RID: 4880
	private float _sizeTarget;

	// Token: 0x04001311 RID: 4881
	protected ReplicationView _viewRPC;

	// Token: 0x04001312 RID: 4882
	protected StatsComponent _statsComponent;

	// Token: 0x04001313 RID: 4883
	protected AbilityComponent _abilityComponent;

	// Token: 0x04001314 RID: 4884
	protected CharacterTargetingComponent _targetingComponent;

	// Token: 0x04001315 RID: 4885
	protected CombatController _combatController;

	// Token: 0x04001316 RID: 4886
	private EffectModel _selectionEffect;

	// Token: 0x04001317 RID: 4887
	private Effect _currentlyPlayingEffect;

	// Token: 0x04001318 RID: 4888
	private GameObject _skinnedRigPrefabInstance;

	// Token: 0x04001319 RID: 4889
	protected CharacterModel _characterModel;

	// Token: 0x0400131A RID: 4890
	private List<Controller> _spawnedCharacters = new List<Controller>();

	// Token: 0x0400131B RID: 4891
	protected bool _isAbilityWaiting;

	// Token: 0x0400131C RID: 4892
	protected int _waitingAbilityIndex;

	// Token: 0x0400131D RID: 4893
	private Transform _hudAnchor;
}
