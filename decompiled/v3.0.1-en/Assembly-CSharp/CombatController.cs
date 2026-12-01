using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002B9 RID: 697
public class CombatController : MonoBehaviour
{
	// Token: 0x14000023 RID: 35
	// (add) Token: 0x060016E3 RID: 5859 RVA: 0x000A32DC File Offset: 0x000A14DC
	// (remove) Token: 0x060016E4 RID: 5860 RVA: 0x000A32F8 File Offset: 0x000A14F8
	protected event CombatController.EffectEventHandler OnEffectEvent;

	// Token: 0x14000024 RID: 36
	// (add) Token: 0x060016E5 RID: 5861 RVA: 0x000A3314 File Offset: 0x000A1514
	// (remove) Token: 0x060016E6 RID: 5862 RVA: 0x000A3330 File Offset: 0x000A1530
	public event Action AutoAttackChangedEvent;

	// Token: 0x14000025 RID: 37
	// (add) Token: 0x060016E7 RID: 5863 RVA: 0x000A334C File Offset: 0x000A154C
	// (remove) Token: 0x060016E8 RID: 5864 RVA: 0x000A3368 File Offset: 0x000A1568
	public event Action OnEnterCombat;

	// Token: 0x14000026 RID: 38
	// (add) Token: 0x060016E9 RID: 5865 RVA: 0x000A3384 File Offset: 0x000A1584
	// (remove) Token: 0x060016EA RID: 5866 RVA: 0x000A33A0 File Offset: 0x000A15A0
	public event Action OnLeaveCombat;

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x060016EB RID: 5867 RVA: 0x000A33BC File Offset: 0x000A15BC
	// (set) Token: 0x060016EC RID: 5868 RVA: 0x000A33C4 File Offset: 0x000A15C4
	public int AnimationLayer { get; set; }

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x060016ED RID: 5869 RVA: 0x000A33D0 File Offset: 0x000A15D0
	// (set) Token: 0x060016EE RID: 5870 RVA: 0x000A33D8 File Offset: 0x000A15D8
	public int ShouldMuteAutoAttackSounds
	{
		get
		{
			return this._shouldMuteAutoAttackSounds;
		}
		set
		{
			if (value < 0)
			{
				this._shouldMuteAutoAttackSounds = 0;
			}
			else
			{
				this._shouldMuteAutoAttackSounds = value;
			}
		}
	}

	// Token: 0x17000328 RID: 808
	// (get) Token: 0x060016EF RID: 5871 RVA: 0x000A33F4 File Offset: 0x000A15F4
	public int AutoAttackType
	{
		get
		{
			return (this._attackSet.setType != AutoAttackSetModel.eSetType.Random) ? 0 : 1;
		}
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x060016F0 RID: 5872 RVA: 0x000A3410 File Offset: 0x000A1610
	public bool UseIdleToAimAnimation
	{
		get
		{
			return this._attackSet.useIdleToAimAnimation;
		}
	}

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x060016F1 RID: 5873 RVA: 0x000A3420 File Offset: 0x000A1620
	public bool UseAimToIdleAnimation
	{
		get
		{
			return this._attackSet.useAimToIdleAnimation;
		}
	}

	// Token: 0x1700032B RID: 811
	// (get) Token: 0x060016F2 RID: 5874 RVA: 0x000A3430 File Offset: 0x000A1630
	public int EnemiesAttackingMe
	{
		get
		{
			return this._enemiesAttackingMe;
		}
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x060016F3 RID: 5875 RVA: 0x000A3438 File Offset: 0x000A1638
	public bool IsInCombat
	{
		get
		{
			GameObject currentTarget = this.GetCurrentTarget();
			StatsComponent statsComponent = (!(currentTarget != null)) ? null : currentTarget.GetComponent<StatsComponent>();
			CombatController x = (!(currentTarget != null)) ? null : currentTarget.GetComponent<CombatController>();
			bool flag = currentTarget != null && x != null && statsComponent != null && statsComponent.HealthResource.Value > 0f;
			return this._enemiesAttackingMe > 0 || flag;
		}
	}

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x060016F4 RID: 5876 RVA: 0x000A34C8 File Offset: 0x000A16C8
	public bool IsMelee
	{
		get
		{
			return this._combatType == CombatController.eCombatType.Melee;
		}
	}

	// Token: 0x1700032E RID: 814
	// (get) Token: 0x060016F5 RID: 5877 RVA: 0x000A34D4 File Offset: 0x000A16D4
	public bool IsRanged
	{
		get
		{
			return this._combatType == CombatController.eCombatType.Ranged;
		}
	}

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x060016F6 RID: 5878 RVA: 0x000A34E0 File Offset: 0x000A16E0
	public float AttackRange
	{
		get
		{
			return this.StatsComponent.Range.Value * this._controller.SizeScale;
		}
	}

	// Token: 0x17000330 RID: 816
	// (get) Token: 0x060016F7 RID: 5879 RVA: 0x000A350C File Offset: 0x000A170C
	public float AttackRangeSq
	{
		get
		{
			float attackRange = this.AttackRange;
			return attackRange * attackRange;
		}
	}

	// Token: 0x17000331 RID: 817
	// (get) Token: 0x060016F8 RID: 5880 RVA: 0x000A3524 File Offset: 0x000A1724
	public bool CanInterruptCombo
	{
		get
		{
			return this._canInterruptCombo;
		}
	}

	// Token: 0x17000332 RID: 818
	// (get) Token: 0x060016F9 RID: 5881 RVA: 0x000A352C File Offset: 0x000A172C
	public bool HasAttackHit
	{
		get
		{
			return this._hasAttackHit;
		}
	}

	// Token: 0x17000333 RID: 819
	// (get) Token: 0x060016FA RID: 5882 RVA: 0x000A3534 File Offset: 0x000A1734
	public bool CanMoveAndAttack
	{
		get
		{
			return this._attackSet.movementSlowFactor > 0f;
		}
	}

	// Token: 0x17000334 RID: 820
	// (get) Token: 0x060016FB RID: 5883 RVA: 0x000A3548 File Offset: 0x000A1748
	public float AttackMovementSlowFactor
	{
		get
		{
			return this._attackSet.movementSlowFactor;
		}
	}

	// Token: 0x17000335 RID: 821
	// (get) Token: 0x060016FC RID: 5884 RVA: 0x000A3558 File Offset: 0x000A1758
	public bool CanChargeAttack
	{
		get
		{
			return this.GetCurrentAttack().canCharge;
		}
	}

	// Token: 0x17000336 RID: 822
	// (get) Token: 0x060016FD RID: 5885 RVA: 0x000A3568 File Offset: 0x000A1768
	public AutoAttackSetModel AttackSet
	{
		get
		{
			return this._attackSet;
		}
	}

	// Token: 0x17000337 RID: 823
	// (get) Token: 0x060016FE RID: 5886 RVA: 0x000A3570 File Offset: 0x000A1770
	public double RandomValue
	{
		get
		{
			return this._randomGenerator.NextDouble();
		}
	}

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x060016FF RID: 5887 RVA: 0x000A3580 File Offset: 0x000A1780
	private StatsComponent StatsComponent
	{
		get
		{
			if (this._statsComponent == null)
			{
				this._statsComponent = base.GetComponent<StatsComponent>();
			}
			return this._statsComponent;
		}
	}

	// Token: 0x06001700 RID: 5888 RVA: 0x000A35A8 File Offset: 0x000A17A8
	public void Initialize(Transform muzzleParentTransform, CharacterModel character, int attackLayerMask)
	{
		this._currentAttackIndex = 0;
		this._canInterruptCombo = false;
		this._hasAttackHit = false;
		this._animController = base.GetComponent<AnimationController>();
		this._attackLayerMask = attackLayerMask;
		this._characterModel = character;
		this._characterComponent = base.GetComponent<CharacterComponent>();
		this._controller = base.GetComponent<Controller>();
		this._targetingComponent = base.GetComponent<CharacterTargetingComponent>();
		SpiritInventoryComponent component = base.GetComponent<SpiritInventoryComponent>();
		ItemInventoryComponent component2 = base.GetComponent<ItemInventoryComponent>();
		if (component != null)
		{
			component.AutoAttackSpiritActivatedEvent += this.ActivateSpirit;
			component.AutoAttackSpiritDeactivatedEvent += this.DeactivateSpirit;
		}
		if (component2 != null)
		{
			component2.ItemActivatedEvent += this.ActivateItem;
			component2.ItemDeactivatedEvent += this.DeactivateItem;
		}
		this.StatsComponent.onTakeDamage += this.OnTakeDamage;
		LocomotionComponentAPP component3 = base.GetComponent<LocomotionComponentAPP>();
		if (component3 != null)
		{
			component3.OnStartedMoving = new Action(this.OnStartedMoving);
			component3.OnStoppedMoving = new Action(this.OnStoppedMoving);
			component3.OnIsMoving = new Action(this.OnIsMoving);
		}
		base.enabled = true;
	}

	// Token: 0x06001701 RID: 5889 RVA: 0x000A36E0 File Offset: 0x000A18E0
	public void OnEnable()
	{
		base.StartCoroutine(this.CheckCombatStatus());
	}

	// Token: 0x06001702 RID: 5890 RVA: 0x000A36F0 File Offset: 0x000A18F0
	public void OnDisable()
	{
		base.StopCoroutine("CheckCombatStatus");
	}

	// Token: 0x06001703 RID: 5891 RVA: 0x000A3700 File Offset: 0x000A1900
	public void SetAutoAttack(AutoAttackSetModel attackSet)
	{
		if (this._characterModel.isPlayer && this._passiveEffect != null)
		{
			this._passiveEffect.Remove();
		}
		this._attackSet = attackSet;
		this.ResetAttackSequence();
		this._combatType = ((!this._attackSet.IsRanged) ? CombatController.eCombatType.Melee : CombatController.eCombatType.Ranged);
		this.StatsComponent.UpdateBaseRange(attackSet.range);
		if (this._characterModel.isPlayer)
		{
			if (GameStateManager.Instance.State == eGameState.Dungeon)
			{
				this._attackSet.Preload();
			}
			else if (GameStateManager.Instance.State == eGameState.Overworld)
			{
				this._attackSet.PreloadPassivesOnly();
			}
		}
		this.SendEffectEvent(eEffectEvent.AutoAttackChanged);
		if (this._attackSet.passiveEffects != null)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.gameObject, base.gameObject, this);
			this._passiveEffect = this._attackSet.passiveEffects.CreateAndCast(base.gameObject, base.gameObject, effectContext);
		}
		if (this.AutoAttackChangedEvent != null)
		{
			this.AutoAttackChangedEvent();
		}
	}

	// Token: 0x06001704 RID: 5892 RVA: 0x000A3830 File Offset: 0x000A1A30
	public void UpdateController()
	{
	}

	// Token: 0x06001705 RID: 5893 RVA: 0x000A3834 File Offset: 0x000A1A34
	public void SetSeed(int seed)
	{
		this._randomGenerator = new System.Random(seed);
	}

	// Token: 0x06001706 RID: 5894 RVA: 0x000A3844 File Offset: 0x000A1A44
	public void ClearWeaponVFX()
	{
		this.SendEffectEvent(eEffectEvent.AutoAttackChanged);
	}

	// Token: 0x06001707 RID: 5895 RVA: 0x000A3854 File Offset: 0x000A1A54
	public AutoAttackModel ResetAttackSequence()
	{
		if (this._attackSet.setType == AutoAttackSetModel.eSetType.Random)
		{
			this._currentAttackIndex = Mathf.Min(4, UnityEngine.Random.Range(0, this._attackSet.Count));
		}
		else
		{
			this._currentAttackIndex = 0;
		}
		this._hasAttackHit = false;
		this._canInterruptCombo = false;
		return this.GetCurrentAttack();
	}

	// Token: 0x06001708 RID: 5896 RVA: 0x000A38B0 File Offset: 0x000A1AB0
	public AutoAttackModel GetCurrentAttack()
	{
		if (this._currentAttackIndex >= this._attackSet.Count)
		{
			this._currentAttackIndex = 0;
		}
		return this._attackSet[this._currentAttackIndex];
	}

	// Token: 0x06001709 RID: 5897 RVA: 0x000A38EC File Offset: 0x000A1AEC
	public float GetCurrentAttackIndex()
	{
		return (float)this._currentAttackIndex;
	}

	// Token: 0x0600170A RID: 5898 RVA: 0x000A38F8 File Offset: 0x000A1AF8
	private int GetAttackSetCount()
	{
		return this._attackSet.Count;
	}

	// Token: 0x0600170B RID: 5899 RVA: 0x000A3908 File Offset: 0x000A1B08
	public void StartAttack(GameObject target)
	{
		if (target == null)
		{
			return;
		}
		AutoAttackModel currentAttack = this.GetCurrentAttack();
		this.SendEffectEvent(eEffectEvent.AutoAttackStart);
		if (currentAttack.startAttackEffectModel != null)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.gameObject, target, this);
			effectContext.Muted = (this.ShouldMuteAutoAttackSounds > 0);
			currentAttack.startAttackEffectModel.CreateAndCast(base.gameObject, target, effectContext);
		}
	}

	// Token: 0x0600170C RID: 5900 RVA: 0x000A397C File Offset: 0x000A1B7C
	public void CancelAttack()
	{
		this.SendEffectEvent(eEffectEvent.AutoAttackCancel);
	}

	// Token: 0x0600170D RID: 5901 RVA: 0x000A3988 File Offset: 0x000A1B88
	public void TryAttack(GameObject target)
	{
		if (this._hasAttackHit)
		{
			return;
		}
		if (this != null && PlayerManager.IsLocalPlayer(base.gameObject))
		{
			DungeonTelemetryManager dungeonTelemetryManager = DungeonTelemetryManager.Current();
			if (dungeonTelemetryManager != null)
			{
				dungeonTelemetryManager.CountAutoAttackUsed(this.AttackSet);
			}
		}
		float attackLength = this.GetAttackLength();
		if (this._combatType == CombatController.eCombatType.Ranged)
		{
			AutoAttackModel currentAttack = this.GetCurrentAttack();
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.gameObject, target, this);
			effectContext["AttackLength"] = new float?(attackLength);
			effectContext.Muted = (this.ShouldMuteAutoAttackSounds > 0);
			currentAttack.attackEffectModel.CreateAndCast(base.gameObject, target, effectContext);
		}
		else
		{
			this.HitMelee(target, attackLength);
		}
		this.SendEffectEvent(eEffectEvent.AutoAttackHit);
		this._hasAttackHit = true;
	}

	// Token: 0x0600170E RID: 5902 RVA: 0x000A3A54 File Offset: 0x000A1C54
	public void StartChargeAttack(GameObject target)
	{
		AutoAttackModel currentAttack = this.GetCurrentAttack();
		if (currentAttack.startChargeEffectModel != null)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.gameObject, target, this);
			currentAttack.startChargeEffectModel.CreateAndCast(base.gameObject, target, effectContext);
		}
		this.SendEffectEvent(eEffectEvent.ChargeAttackStart);
	}

	// Token: 0x0600170F RID: 5903 RVA: 0x000A3AAC File Offset: 0x000A1CAC
	public void CancelChargeAttack()
	{
		this.SendEffectEvent(eEffectEvent.ChargeAttackCancel);
	}

	// Token: 0x06001710 RID: 5904 RVA: 0x000A3ABC File Offset: 0x000A1CBC
	public void ChargeAttack(GameObject target, float timeHeld)
	{
		if (this._combatType == CombatController.eCombatType.Ranged)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.gameObject, target, this);
			AutoAttackModel currentAttack = this.GetCurrentAttack();
			timeHeld = Mathf.Min(timeHeld, currentAttack.maxChargeTime);
			effectContext["ChargeTimeNormalized"] = new float?(timeHeld / currentAttack.maxChargeTime);
			effectContext["ChargeTime"] = new float?(timeHeld);
			currentAttack.chargeEffectModel.CreateAndCast(base.gameObject, target, effectContext);
			this.SendEffectEvent(eEffectEvent.ChargeAttackHit);
		}
		else
		{
			Debug.LogWarning("Melee charge attacks are not implemented");
		}
	}

	// Token: 0x06001711 RID: 5905 RVA: 0x000A3B58 File Offset: 0x000A1D58
	public AutoAttackModel IncrementAttackSequence()
	{
		if (this._attackSet.setType == AutoAttackSetModel.eSetType.Random)
		{
			this._currentAttackIndex = Mathf.Min(4, UnityEngine.Random.Range(0, this._attackSet.Count));
		}
		else
		{
			this._currentAttackIndex++;
			if (this._currentAttackIndex >= this._attackSet.Count)
			{
				this.ResetAttackSequence();
			}
		}
		this._hasAttackHit = false;
		this._canInterruptCombo = false;
		return this.GetCurrentAttack();
	}

	// Token: 0x06001712 RID: 5906 RVA: 0x000A3BD8 File Offset: 0x000A1DD8
	public List<GameObject> GetMeleeTargets()
	{
		AutoAttackModel currentAttack = this.GetCurrentAttack();
		int num = currentAttack.maxVictims;
		num += (int)this.StatsComponent.ExtraAutoAttackTargets.Value;
		if (num == 0)
		{
			return new List<GameObject>();
		}
		List<BaseStatsComponent> allCharactersInRange = this.GetAllCharactersInRange(this._attackLayerMask);
		allCharactersInRange.Sort(new Comparison<BaseStatsComponent>(Effect.SortTargetCollider));
		List<GameObject> list = new List<GameObject>();
		foreach (BaseStatsComponent baseStatsComponent in allCharactersInRange)
		{
			if (null != baseStatsComponent && Vector3.Angle(base.transform.forward, baseStatsComponent.transform.position - base.transform.position) < this._attackSet.coneWidthDegrees / 2f)
			{
				list.Add(baseStatsComponent.gameObject);
			}
		}
		int num2 = 0;
		List<GameObject> list2 = new List<GameObject>();
		GameObject currentTarget = this.GetCurrentTarget();
		if (currentTarget != null && list.Contains(currentTarget))
		{
			list2.Add(currentTarget);
			list.Remove(currentTarget);
			if (currentTarget.GetComponent<BaseStatsComponent>().IsCountedAsTarget)
			{
				num2++;
			}
		}
		IEnumerator<GameObject> enumerator2 = list.GetEnumerator();
		while (enumerator2.MoveNext() && num2 < num)
		{
			list2.Add(enumerator2.Current);
			BaseStatsComponent component = enumerator2.Current.GetComponent<BaseStatsComponent>();
			if (component == null)
			{
				Debug.LogError("Object " + enumerator2.Current + " was marked for attackable layer, but has no stats componenet!");
			}
			else if (enumerator2.Current.GetComponent<BaseStatsComponent>().IsCountedAsTarget)
			{
				num2++;
			}
		}
		return list2;
	}

	// Token: 0x06001713 RID: 5907 RVA: 0x000A3DC8 File Offset: 0x000A1FC8
	private void HitMelee(GameObject target, float attackLength)
	{
		AutoAttackModel currentAttack = this.GetCurrentAttack();
		ProcEvent.eType eventType = ProcEvent.eType.Combo1;
		switch (this._currentAttackIndex)
		{
		case 0:
			eventType = ProcEvent.eType.Combo1;
			break;
		case 1:
			eventType = ProcEvent.eType.Combo2;
			break;
		case 2:
			eventType = ProcEvent.eType.Combo3;
			break;
		case 3:
			eventType = ProcEvent.eType.Combo4;
			break;
		case 4:
			eventType = ProcEvent.eType.Combo5;
			break;
		}
		List<GameObject> meleeTargets = this.GetMeleeTargets();
		foreach (GameObject target2 in meleeTargets)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.gameObject, target2, this);
			effectContext["AttackLength"] = new float?(attackLength);
			effectContext.Muted = (this.ShouldMuteAutoAttackSounds > 0);
			currentAttack.attackEffectModel.CreateAndCast(base.gameObject, target2, effectContext);
			this.StatsComponent.ProcManager.FireEvent(ProcEvent.eType.ComboAny, base.gameObject, target2, 0f);
			this.StatsComponent.ProcManager.FireEvent(eventType, base.gameObject, target2, 0f);
		}
	}

	// Token: 0x06001714 RID: 5908 RVA: 0x000A3F0C File Offset: 0x000A210C
	private float GetAttackLength()
	{
		if (this._attackSet.setType == AutoAttackSetModel.eSetType.Combo)
		{
			if (this._currentAttackIndex == this._attackSet.attacks.Count - 1)
			{
				return this.GetCurrentAttackEvent(eAnimationEvent.ResetCombo, this.AnimationLayer);
			}
			return this.GetCurrentAttackEvent(eAnimationEvent.InterruptCombo, this.AnimationLayer);
		}
		else
		{
			if (this._attackSet.setType == AutoAttackSetModel.eSetType.Random)
			{
				return this.GetCurrentAttackEvent(eAnimationEvent.ResetCombo, this.AnimationLayer);
			}
			Debug.LogWarning("CombatController::GetAttackLength - New unsupported Attack Set type introduced: " + this._attackSet.setType + ", returning ResetCombo animation event timing");
			return this.GetCurrentAttackEvent(eAnimationEvent.ResetCombo, this.AnimationLayer);
		}
	}

	// Token: 0x06001715 RID: 5909 RVA: 0x000A3FB8 File Offset: 0x000A21B8
	private GameObject GetCurrentTarget()
	{
		CharacterTargetingComponent component = base.GetComponent<CharacterTargetingComponent>();
		return (!(component == null)) ? component.AttackTarget : null;
	}

	// Token: 0x06001716 RID: 5910 RVA: 0x000A3FE4 File Offset: 0x000A21E4
	public void OnStartAttack(GameObject attacker)
	{
		this._enemiesAttackingMe++;
	}

	// Token: 0x06001717 RID: 5911 RVA: 0x000A3FF4 File Offset: 0x000A21F4
	public void OnStopAttack(GameObject attacker)
	{
		this._enemiesAttackingMe--;
	}

	// Token: 0x06001718 RID: 5912 RVA: 0x000A4004 File Offset: 0x000A2204
	public float GetCurrentAttackEvent(eAnimationEvent evt, int layer = 0)
	{
		AnimationClip primaryAnimationClip = this._animController.GetPrimaryAnimationClip(layer);
		if (primaryAnimationClip == null)
		{
			return 1f;
		}
		string name = primaryAnimationClip.name;
		AnimationMetadata animationMetadata = AnimationMetadataCatalog.Instance.GetAnimationMetadata(name);
		float num;
		if (animationMetadata == null)
		{
			Debug.LogError("Failed to find animation metadata for " + name + ". Did you forget to reload it?");
			num = primaryAnimationClip.length;
		}
		else
		{
			num = animationMetadata.GetEventTime(evt);
			if (animationMetadata.GetEventTime(eAnimationEvent.Hit) == -1f)
			{
				return 1f;
			}
			if (num == -1f)
			{
				num = primaryAnimationClip.length;
			}
		}
		return num;
	}

	// Token: 0x06001719 RID: 5913 RVA: 0x000A40A0 File Offset: 0x000A22A0
	public bool CanInterrupt()
	{
		return this.GetCurrentAttackIndex() < (float)this.GetAttackSetCount() && this.CanInterruptCombo;
	}

	// Token: 0x0600171A RID: 5914 RVA: 0x000A40BC File Offset: 0x000A22BC
	public void AllowCombo()
	{
		this._canInterruptCombo = true;
	}

	// Token: 0x0600171B RID: 5915 RVA: 0x000A40C8 File Offset: 0x000A22C8
	public GameObject GetAnyTargetInRange()
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.AttackRange, this._attackLayerMask);
		if (array.Length == 0)
		{
			return null;
		}
		foreach (Collider collider in array)
		{
			if (collider.GetComponent<DestructibleComponent>() == null)
			{
				return collider.gameObject;
			}
		}
		return null;
	}

	// Token: 0x0600171C RID: 5916 RVA: 0x000A4130 File Offset: 0x000A2330
	public static bool HasLineOfSight(Vector3 from, Vector3 to, GameObject ignore)
	{
		Vector3 b = new Vector3(0f, GlobalBalanceData.Instance.verticalLOSOffset, 0f);
		int layerMask = 1 << GameEngine.Instance.obstacleLayer | 1 << GameEngine.Instance.groundLayer;
		RaycastHit raycastHit;
		return !Physics.Linecast(from + b, to + b, out raycastHit, layerMask) || (null != ignore && raycastHit.collider.gameObject == ignore);
	}

	// Token: 0x0600171D RID: 5917 RVA: 0x000A41B8 File Offset: 0x000A23B8
	public void ActivateSpirit(SpiritInstance spirit)
	{
		PlayerController component = base.GetComponent<PlayerController>();
		if (component != null)
		{
			if (spirit.Model.equippableInAutoAttack)
			{
				AutoAttackSetModel autoAttackSet = spirit.Model.GetAutoAttackSet(component.ClassId);
				this.SetAutoAttack((!(autoAttackSet != null)) ? this._characterModel.autoAttack : autoAttackSet);
			}
			else
			{
				this.SetAutoAttack(this._characterModel.autoAttack);
			}
		}
	}

	// Token: 0x0600171E RID: 5918 RVA: 0x000A4234 File Offset: 0x000A2434
	public void DeactivateSpirit()
	{
		PlayerController component = base.GetComponent<PlayerController>();
		if (component != null)
		{
			this._attackSet = this._characterModel.autoAttack;
			this.SendEffectEvent(eEffectEvent.AutoAttackChanged);
		}
	}

	// Token: 0x0600171F RID: 5919 RVA: 0x000A4270 File Offset: 0x000A2470
	public void ActivateItem(ItemInstance item, eItemSlot slot)
	{
		if (item.Model.autoAttackSet != null)
		{
			this.SetAutoAttack(item.Model.autoAttackSet);
		}
	}

	// Token: 0x06001720 RID: 5920 RVA: 0x000A42A4 File Offset: 0x000A24A4
	public void DeactivateItem(ItemInstance item, eItemSlot slot)
	{
		if (item.Model.autoAttackSet != null)
		{
			this.SetAutoAttack(this._characterModel.autoAttack);
		}
	}

	// Token: 0x06001721 RID: 5921 RVA: 0x000A42D0 File Offset: 0x000A24D0
	public bool IsInRangeOfTarget()
	{
		if (this._targetingComponent == null)
		{
			return false;
		}
		GameObject attackTarget = this._targetingComponent.AttackTarget;
		if (attackTarget == null)
		{
			return false;
		}
		BaseStatsComponent component = attackTarget.GetComponent<BaseStatsComponent>();
		if (component == null)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = this._statsComponent.Team.IsEnemy(component.Team);
		if (flag2)
		{
			flag = this.IsInCombatRange(attackTarget);
			if (flag)
			{
				flag = CombatController.HasLineOfSight(base.transform.position, attackTarget.transform.position, attackTarget);
			}
		}
		else if (component.Team == eTeamId.Interactable)
		{
			flag = (component as IInteractable).IsInRange(base.transform);
		}
		return flag;
	}

	// Token: 0x06001722 RID: 5922 RVA: 0x000A4390 File Offset: 0x000A2590
	public bool IsInCombatRange(GameObject target)
	{
		float num = 1f;
		if (this._characterComponent.State == eCharacterState.ChaseTarget || this._characterComponent.State == eCharacterState.ChaseTargetSlot)
		{
			num = 0.75f;
		}
		return this.IsInCombatRange(target.GetComponent<BaseStatsComponent>(), target.transform, this.AttackRange * num);
	}

	// Token: 0x06001723 RID: 5923 RVA: 0x000A43E8 File Offset: 0x000A25E8
	public bool IsInCombatRange(GameObject target, float range)
	{
		return this.IsInCombatRange(target.GetComponent<BaseStatsComponent>(), target.transform, range);
	}

	// Token: 0x06001724 RID: 5924 RVA: 0x000A4408 File Offset: 0x000A2608
	private bool IsInCombatRange(BaseStatsComponent target)
	{
		return this.IsInCombatRange(target, target.transform, this.AttackRange);
	}

	// Token: 0x06001725 RID: 5925 RVA: 0x000A4428 File Offset: 0x000A2628
	private bool IsInCombatRange(BaseStatsComponent target, Transform targetCharTransform, float range)
	{
		CharacterComponent component = target.GetComponent<CharacterComponent>();
		float num = (!(component != null)) ? 1f : component.RvoRadius;
		Vector3 vector = base.transform.position - targetCharTransform.position;
		float y = vector.y;
		vector.y = 0f;
		return Mathf.Abs(y) < range && vector.sqrMagnitude < (range + this._characterComponent.RvoRadius + num) * (range + this._characterComponent.RvoRadius + num);
	}

	// Token: 0x06001726 RID: 5926 RVA: 0x000A44BC File Offset: 0x000A26BC
	private void SendEffectEvent(eEffectEvent evt)
	{
		if (this.OnEffectEvent != null)
		{
			this.OnEffectEvent(evt);
		}
		while (this._effectEventHandlerBuffer.Count != 0)
		{
			List<CombatController.EffectEventHandler> list = new List<CombatController.EffectEventHandler>(this._effectEventHandlerBuffer);
			this._effectEventHandlerBuffer.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				this.OnEffectEvent = (CombatController.EffectEventHandler)Delegate.Combine(this.OnEffectEvent, list[i]);
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j](evt);
			}
		}
	}

	// Token: 0x06001727 RID: 5927 RVA: 0x000A4564 File Offset: 0x000A2764
	public void AddEffectEventHandler(CombatController.EffectEventHandler effectEvent)
	{
		this._effectEventHandlerBuffer.Add(effectEvent);
	}

	// Token: 0x06001728 RID: 5928 RVA: 0x000A4574 File Offset: 0x000A2774
	public void RemoveEffectEventHandler(CombatController.EffectEventHandler effectEvent)
	{
		if (this._effectEventHandlerBuffer.Contains(effectEvent))
		{
			this._effectEventHandlerBuffer.Remove(effectEvent);
		}
		else
		{
			this.OnEffectEvent = (CombatController.EffectEventHandler)Delegate.Remove(this.OnEffectEvent, effectEvent);
		}
	}

	// Token: 0x06001729 RID: 5929 RVA: 0x000A45BC File Offset: 0x000A27BC
	private List<BaseStatsComponent> GetAllCharactersInRange(int layerMask)
	{
		Collider[] array = Physics.OverlapSphere(base.transform.position, this.AttackRange + this._characterComponent.RvoRadius + 2.5f, layerMask);
		Array.Sort<Collider>(array, new Comparison<Collider>(Effect.SortTargetCollider));
		List<BaseStatsComponent> list = new List<BaseStatsComponent>();
		foreach (Collider collider in array)
		{
			BaseStatsComponent component = collider.GetComponent<BaseStatsComponent>();
			if (component != null && this.IsInCombatRange(component))
			{
				list.Add(component);
			}
		}
		return list;
	}

	// Token: 0x0600172A RID: 5930 RVA: 0x000A4658 File Offset: 0x000A2858
	private IEnumerator CheckCombatStatus()
	{
		WaitForSeconds wait = new WaitForSeconds(1f);
		for (;;)
		{
			if (this.StatsComponent != null && this.StatsComponent.IsAlive)
			{
				bool isInCombat = this.IsInCombat;
				if (!this._lastCombatStatus && isInCombat)
				{
					if (this.OnEnterCombat != null)
					{
						this.OnEnterCombat();
					}
					this.StatsComponent.ProcManager.FireEvent(ProcEvent.eType.EnterCombat, base.gameObject, base.gameObject, 0f);
				}
				if (this._lastCombatStatus && !isInCombat)
				{
					if (this.OnLeaveCombat != null)
					{
						this.OnLeaveCombat();
					}
					this.StatsComponent.ProcManager.FireEvent(ProcEvent.eType.LeaveCombat, base.gameObject, base.gameObject, 0f);
				}
				this._lastCombatStatus = isInCombat;
			}
			yield return wait;
		}
		yield break;
	}

	// Token: 0x0600172B RID: 5931 RVA: 0x000A4674 File Offset: 0x000A2874
	private void OnIsMoving()
	{
		this.StatsComponent.ProcManager.FireEvent(ProcEvent.eType.IsMoving, base.gameObject, base.gameObject, 0f);
	}

	// Token: 0x0600172C RID: 5932 RVA: 0x000A46A4 File Offset: 0x000A28A4
	private void OnTakeDamage(DamageComputation damage)
	{
		if (damage.FinalAmount > 0f)
		{
			this.SendEffectEvent(eEffectEvent.TakeDamage);
		}
	}

	// Token: 0x0600172D RID: 5933 RVA: 0x000A46C4 File Offset: 0x000A28C4
	private void OnStoppedMoving()
	{
		this.SendEffectEvent(eEffectEvent.StoppedMoving);
		this.StatsComponent.ProcManager.FireEvent(ProcEvent.eType.StoppedMoving, base.gameObject, base.gameObject, 0f);
	}

	// Token: 0x0600172E RID: 5934 RVA: 0x000A4700 File Offset: 0x000A2900
	private void OnStartedMoving()
	{
		this.SendEffectEvent(eEffectEvent.StartedMoving);
		this.StatsComponent.ProcManager.FireEvent(ProcEvent.eType.StartedMoving, base.gameObject, base.gameObject, 0f);
	}

	// Token: 0x040012B1 RID: 4785
	private CombatController.eCombatType _combatType;

	// Token: 0x040012B2 RID: 4786
	private StatsComponent _statsComponent;

	// Token: 0x040012B3 RID: 4787
	private AnimationController _animController;

	// Token: 0x040012B4 RID: 4788
	private CharacterComponent _characterComponent;

	// Token: 0x040012B5 RID: 4789
	private CharacterTargetingComponent _targetingComponent;

	// Token: 0x040012B6 RID: 4790
	private Controller _controller;

	// Token: 0x040012B7 RID: 4791
	private ReplicationView _replicationView;

	// Token: 0x040012B8 RID: 4792
	private AutoAttackSetModel _attackSet;

	// Token: 0x040012B9 RID: 4793
	private Effect _passiveEffect;

	// Token: 0x040012BA RID: 4794
	private CharacterModel _characterModel;

	// Token: 0x040012BB RID: 4795
	private int _currentAttackIndex;

	// Token: 0x040012BC RID: 4796
	private int _attackLayerMask;

	// Token: 0x040012BD RID: 4797
	private int _enemiesAttackingMe;

	// Token: 0x040012BE RID: 4798
	private bool _lastCombatStatus;

	// Token: 0x040012BF RID: 4799
	private bool _canInterruptCombo;

	// Token: 0x040012C0 RID: 4800
	private bool _hasAttackHit;

	// Token: 0x040012C1 RID: 4801
	private int _shouldMuteAutoAttackSounds;

	// Token: 0x040012C2 RID: 4802
	private System.Random _randomGenerator;

	// Token: 0x040012C3 RID: 4803
	private List<CombatController.EffectEventHandler> _effectEventHandlerBuffer = new List<CombatController.EffectEventHandler>();

	// Token: 0x020002BA RID: 698
	public enum eCombatType
	{
		// Token: 0x040012CA RID: 4810
		Melee,
		// Token: 0x040012CB RID: 4811
		Ranged
	}

	// Token: 0x02000B5A RID: 2906
	// (Invoke) Token: 0x060058A4 RID: 22692
	public delegate void EffectEventHandler(eEffectEvent evt);
}
