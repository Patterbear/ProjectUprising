using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004E2 RID: 1250
public class EffectContext : IPoolable
{
	// Token: 0x14000068 RID: 104
	// (add) Token: 0x0600291B RID: 10523 RVA: 0x000F2214 File Offset: 0x000F0414
	// (remove) Token: 0x0600291C RID: 10524 RVA: 0x000F2230 File Offset: 0x000F0430
	public event Action OnContextDestroyed;

	// Token: 0x170005C7 RID: 1479
	// (get) Token: 0x0600291D RID: 10525 RVA: 0x000F224C File Offset: 0x000F044C
	// (set) Token: 0x0600291E RID: 10526 RVA: 0x000F2254 File Offset: 0x000F0454
	public Ability Ability
	{
		get
		{
			return this._ability;
		}
		private set
		{
			this._ability = value;
		}
	}

	// Token: 0x170005C8 RID: 1480
	// (get) Token: 0x0600291F RID: 10527 RVA: 0x000F2260 File Offset: 0x000F0460
	// (set) Token: 0x06002920 RID: 10528 RVA: 0x000F2268 File Offset: 0x000F0468
	public CombatController Combat
	{
		get
		{
			return this._combat;
		}
		set
		{
			this._combat = value;
		}
	}

	// Token: 0x170005C9 RID: 1481
	// (get) Token: 0x06002921 RID: 10529 RVA: 0x000F2274 File Offset: 0x000F0474
	// (set) Token: 0x06002922 RID: 10530 RVA: 0x000F227C File Offset: 0x000F047C
	public GameObject Source
	{
		get
		{
			return this._source;
		}
		set
		{
			this._source = value;
		}
	}

	// Token: 0x170005CA RID: 1482
	// (get) Token: 0x06002923 RID: 10531 RVA: 0x000F2288 File Offset: 0x000F0488
	// (set) Token: 0x06002924 RID: 10532 RVA: 0x000F2290 File Offset: 0x000F0490
	public GameObject Target
	{
		get
		{
			return this._target;
		}
		set
		{
			this._target = value;
		}
	}

	// Token: 0x06002925 RID: 10533 RVA: 0x000F229C File Offset: 0x000F049C
	public bool IsCasterImportant()
	{
		return this._casterIsImportant;
	}

	// Token: 0x170005CB RID: 1483
	// (get) Token: 0x06002926 RID: 10534 RVA: 0x000F22A4 File Offset: 0x000F04A4
	public StatsComponent SourceStatsComponent
	{
		get
		{
			if (this._sourceStats != null)
			{
				return this._sourceStats;
			}
			if (this._source != null)
			{
				this._sourceStats = this._source.GetComponent<StatsComponent>();
			}
			return this._sourceStats;
		}
	}

	// Token: 0x170005CC RID: 1484
	// (get) Token: 0x06002927 RID: 10535 RVA: 0x000F22F4 File Offset: 0x000F04F4
	public BaseStatsComponent SourceBaseStatsComponent
	{
		get
		{
			if (this._sourceBaseStats != null)
			{
				return this._sourceBaseStats;
			}
			if (this._source != null)
			{
				this._sourceBaseStats = this._source.GetComponent<BaseStatsComponent>();
			}
			return this._sourceBaseStats;
		}
	}

	// Token: 0x170005CD RID: 1485
	// (get) Token: 0x06002928 RID: 10536 RVA: 0x000F2344 File Offset: 0x000F0544
	public Collider TargetCollider
	{
		get
		{
			if (this._targetCollider != null)
			{
				return this._targetCollider;
			}
			if (this._target != null)
			{
				this._targetCollider = this._target.GetComponent<Collider>();
			}
			return this._targetCollider;
		}
	}

	// Token: 0x170005CE RID: 1486
	// (get) Token: 0x06002929 RID: 10537 RVA: 0x000F2394 File Offset: 0x000F0594
	public Collider SourceCollider
	{
		get
		{
			if (this._sourceCollider != null)
			{
				return this._sourceCollider;
			}
			if (this._source != null)
			{
				this._sourceCollider = this._source.GetComponent<Collider>();
			}
			return this._sourceCollider;
		}
	}

	// Token: 0x170005CF RID: 1487
	// (get) Token: 0x0600292A RID: 10538 RVA: 0x000F23E4 File Offset: 0x000F05E4
	// (set) Token: 0x0600292B RID: 10539 RVA: 0x000F23EC File Offset: 0x000F05EC
	public Vector3 SourcePosition { get; set; }

	// Token: 0x170005D0 RID: 1488
	// (get) Token: 0x0600292C RID: 10540 RVA: 0x000F23F8 File Offset: 0x000F05F8
	// (set) Token: 0x0600292D RID: 10541 RVA: 0x000F2400 File Offset: 0x000F0600
	public Vector3 TargetPosition { get; set; }

	// Token: 0x170005D1 RID: 1489
	// (get) Token: 0x0600292E RID: 10542 RVA: 0x000F240C File Offset: 0x000F060C
	// (set) Token: 0x0600292F RID: 10543 RVA: 0x000F2460 File Offset: 0x000F0660
	public Vector3 OriginPosition
	{
		get
		{
			Vector3? origin = this._origin;
			if (origin != null)
			{
				return this._origin.GetValueOrDefault();
			}
			if (null != this.Source)
			{
				return this.Source.transform.position;
			}
			return this.SourcePosition;
		}
		set
		{
			this._origin = new Vector3?(value);
		}
	}

	// Token: 0x170005D2 RID: 1490
	// (get) Token: 0x06002930 RID: 10544 RVA: 0x000F2470 File Offset: 0x000F0670
	// (set) Token: 0x06002931 RID: 10545 RVA: 0x000F2478 File Offset: 0x000F0678
	public Transform OriginTransform
	{
		get
		{
			return this._originTransform;
		}
		set
		{
			this._originTransform = value;
		}
	}

	// Token: 0x170005D3 RID: 1491
	// (get) Token: 0x06002932 RID: 10546 RVA: 0x000F2484 File Offset: 0x000F0684
	// (set) Token: 0x06002933 RID: 10547 RVA: 0x000F248C File Offset: 0x000F068C
	public eEffectChainType ChainType
	{
		get
		{
			return this._chainType;
		}
		set
		{
			this._chainType = value;
		}
	}

	// Token: 0x170005D4 RID: 1492
	// (get) Token: 0x06002934 RID: 10548 RVA: 0x000F2498 File Offset: 0x000F0698
	// (set) Token: 0x06002935 RID: 10549 RVA: 0x000F24A0 File Offset: 0x000F06A0
	public bool Muted { get; set; }

	// Token: 0x170005D5 RID: 1493
	public float? this[string key]
	{
		get
		{
			if (this._contextValues == null)
			{
				return null;
			}
			if (!this._contextValues.ContainsKey(key))
			{
				return null;
			}
			return new float?(this._contextValues[key]);
		}
		set
		{
			if (this._contextValues == null)
			{
				this._contextValues = new Dictionary<string, float>();
			}
			if (value == null)
			{
				this._contextValues.Remove(key);
			}
			else
			{
				this._contextValues[key] = value.Value;
			}
		}
	}

	// Token: 0x170005D6 RID: 1494
	// (get) Token: 0x06002938 RID: 10552 RVA: 0x000F2554 File Offset: 0x000F0754
	public bool IsRefAlive
	{
		get
		{
			return this._isRefAlive;
		}
	}

	// Token: 0x170005D7 RID: 1495
	// (get) Token: 0x06002939 RID: 10553 RVA: 0x000F255C File Offset: 0x000F075C
	public Vector3? Direction
	{
		get
		{
			return new Vector3?((this.TargetPosition - this.OriginPosition).normalized);
		}
	}

	// Token: 0x170005D8 RID: 1496
	// (get) Token: 0x0600293A RID: 10554 RVA: 0x000F2588 File Offset: 0x000F0788
	public StatsSnapshot Stats
	{
		get
		{
			return this._statsSnapshot;
		}
	}

	// Token: 0x0600293B RID: 10555 RVA: 0x000F2590 File Offset: 0x000F0790
	public GameObject GetObject(string key)
	{
		if (this._contextObjects == null)
		{
			return null;
		}
		GameObject result = null;
		this._contextObjects.TryGetValue(key, out result);
		return result;
	}

	// Token: 0x0600293C RID: 10556 RVA: 0x000F25BC File Offset: 0x000F07BC
	public void AddObject(string key, GameObject gameObject)
	{
		if (this._contextObjects == null)
		{
			this._contextObjects = new Dictionary<string, GameObject>();
		}
		if (gameObject == null)
		{
			this._contextObjects.Remove(key);
		}
		else
		{
			this._contextObjects[key] = gameObject;
		}
	}

	// Token: 0x0600293D RID: 10557 RVA: 0x000F260C File Offset: 0x000F080C
	public void Initialize(Ability ability = null)
	{
		this.Ability = ability;
		this.GrabStatsSnapshot();
		this._isRefAlive = true;
	}

	// Token: 0x0600293E RID: 10558 RVA: 0x000F2624 File Offset: 0x000F0824
	public void Initialize(EffectContext originalContext)
	{
		this.Ability = originalContext.Ability;
		this.Combat = originalContext.Combat;
		this.Source = originalContext.Source;
		this.SourcePosition = originalContext.SourcePosition;
		this.Target = originalContext.Target;
		this.TargetPosition = originalContext.TargetPosition;
		this.ChainType = originalContext.ChainType;
		this.OriginTransform = originalContext.OriginTransform;
		this.OriginPosition = originalContext.OriginPosition;
		this.Muted = originalContext.Muted;
		this.LinkContextValues(originalContext);
		this.GrabStatsSnapshot();
		this._casterIsImportant = this.GetCasterImportance(this.Source);
		this._isRefAlive = true;
	}

	// Token: 0x0600293F RID: 10559 RVA: 0x000F26D0 File Offset: 0x000F08D0
	public void Initialize(GameObject source, GameObject target, Ability ability = null)
	{
		if (source == null)
		{
			DebugSystem.LogError("Trying to create effect context with null source!");
		}
		this.Source = source;
		this.SourcePosition = source.transform.position;
		this.Target = target;
		this.TargetPosition = target.transform.position;
		this.Ability = ability;
		this.Combat = source.GetComponent<CombatController>();
		this.ChainType = eEffectChainType.Ability;
		this.GrabStatsSnapshot();
		this._casterIsImportant = this.GetCasterImportance(this.Source);
		this._isRefAlive = true;
	}

	// Token: 0x06002940 RID: 10560 RVA: 0x000F275C File Offset: 0x000F095C
	public void Initialize(GameObject source, Vector3 targetPosition, Ability ability = null)
	{
		this.Source = source;
		this.SourcePosition = source.transform.position;
		this.TargetPosition = targetPosition;
		this.Ability = ability;
		this.Combat = source.GetComponent<CombatController>();
		this.ChainType = eEffectChainType.Ability;
		this.GrabStatsSnapshot();
		this._casterIsImportant = this.GetCasterImportance(this.Source);
		this._isRefAlive = true;
	}

	// Token: 0x06002941 RID: 10561 RVA: 0x000F27C4 File Offset: 0x000F09C4
	public void Initialize(GameObject source, GameObject target, CombatController combat)
	{
		this.Source = source;
		this.SourcePosition = source.transform.position;
		this.Target = target;
		this.TargetPosition = target.transform.position;
		this.Combat = combat;
		this.ChainType = eEffectChainType.AutoAttack;
		this.GrabStatsSnapshot();
		this._casterIsImportant = this.GetCasterImportance(this.Source);
		this._isRefAlive = true;
	}

	// Token: 0x06002942 RID: 10562 RVA: 0x000F2830 File Offset: 0x000F0A30
	public void Initialize(GameObject source, Vector3 targetPosition, CombatController combat)
	{
		this.Source = source;
		this.SourcePosition = source.transform.position;
		this.TargetPosition = targetPosition;
		this.Combat = combat;
		this.ChainType = eEffectChainType.AutoAttack;
		this.GrabStatsSnapshot();
		this._casterIsImportant = this.GetCasterImportance(this.Source);
		this._isRefAlive = true;
	}

	// Token: 0x06002943 RID: 10563 RVA: 0x000F288C File Offset: 0x000F0A8C
	public void OnPoolActivate()
	{
		this.Reset();
	}

	// Token: 0x06002944 RID: 10564 RVA: 0x000F2894 File Offset: 0x000F0A94
	public void OnPoolDeactivate()
	{
		this.Reset();
	}

	// Token: 0x06002945 RID: 10565 RVA: 0x000F289C File Offset: 0x000F0A9C
	protected bool GetCasterImportance(GameObject src)
	{
		bool flag = false;
		CharacterComponent component = src.GetComponent<CharacterComponent>();
		if (component != null)
		{
			flag = component.IsBoss;
		}
		return flag || PlayerManager.IsLocalPlayer(src);
	}

	// Token: 0x06002946 RID: 10566 RVA: 0x000F28D8 File Offset: 0x000F0AD8
	protected void Reset()
	{
		this.Muted = false;
		this.SourcePosition = default(Vector3);
		this.TargetPosition = default(Vector3);
		this._source = null;
		this._target = null;
		this._ability = null;
		this._combat = null;
		this._contextValues = null;
		this._contextObjects = null;
		this._origin = null;
		this._originTransform = null;
		this._chainType = eEffectChainType.Ability;
		this._aoeTargets = null;
		this._refCount = 0;
		this._isRefAlive = false;
		this._linkedContext = null;
		this._sourceStats = null;
		this._statsSnapshot = null;
		this.OnContextDestroyed = null;
		this._sourceBaseStats = null;
		this._sourceCollider = null;
		this._sourceStats = null;
		this._targetCollider = null;
	}

	// Token: 0x06002947 RID: 10567 RVA: 0x000F29A0 File Offset: 0x000F0BA0
	public void GrabStatsSnapshot()
	{
		if (this._source != null)
		{
			this._sourceStats = this._source.GetComponent<StatsComponent>();
			this._statsSnapshot = new StatsSnapshot();
			if (this._sourceStats)
			{
				this._sourceStats.SnapShot = this._statsSnapshot;
			}
		}
	}

	// Token: 0x06002948 RID: 10568 RVA: 0x000F29FC File Offset: 0x000F0BFC
	public void LinkContextValues(EffectContext otherContext)
	{
		this.ChainType = otherContext.ChainType;
		if (this.ChainType == eEffectChainType.Ability)
		{
			this.Ability = otherContext.Ability;
		}
		if (this.ChainType == eEffectChainType.AutoAttack)
		{
			this.Combat = otherContext.Combat;
		}
		this._contextValues = otherContext._contextValues;
		this._aoeTargets = otherContext._aoeTargets;
		otherContext.RetainReference();
		this._linkedContext = otherContext;
	}

	// Token: 0x06002949 RID: 10569 RVA: 0x000F2A6C File Offset: 0x000F0C6C
	public void DeepCopyContextValues(EffectContext otherContext)
	{
		if (otherContext._contextValues == null)
		{
			return;
		}
		this._contextValues = new Dictionary<string, float>();
		foreach (string key in otherContext._contextValues.Keys)
		{
			this._contextValues.Add(key, otherContext[key].Value);
		}
	}

	// Token: 0x0600294A RID: 10570 RVA: 0x000F2B04 File Offset: 0x000F0D04
	public void AddAOETarget(GameObject target)
	{
		if (this._aoeTargets == null)
		{
			this._aoeTargets = new HashSet<GameObject>();
		}
		if (!this._aoeTargets.Contains(target))
		{
			this._aoeTargets.Add(target);
		}
	}

	// Token: 0x0600294B RID: 10571 RVA: 0x000F2B48 File Offset: 0x000F0D48
	public bool HasAlreadyAOEHitTarget(GameObject target)
	{
		return this._aoeTargets != null && this._aoeTargets.Contains(target);
	}

	// Token: 0x0600294C RID: 10572 RVA: 0x000F2B64 File Offset: 0x000F0D64
	public void RetainReference()
	{
		this._refCount++;
	}

	// Token: 0x0600294D RID: 10573 RVA: 0x000F2B74 File Offset: 0x000F0D74
	public void ReleaseReference()
	{
		this._refCount--;
		if (this._refCount <= 0)
		{
			CodeObjectManager.EffectContext.Destroy(this);
			this._isRefAlive = false;
			if (this.OnContextDestroyed != null)
			{
				this.OnContextDestroyed();
			}
			if (this._linkedContext != null)
			{
				this._linkedContext.ReleaseReference();
			}
		}
	}

	// Token: 0x0600294E RID: 10574 RVA: 0x000F2BDC File Offset: 0x000F0DDC
	public float GetStatValue(eStatType stat)
	{
		if (this._sourceStats != null)
		{
			return this._sourceStats.GetStat(stat).Value;
		}
		return this._statsSnapshot.GetStatValue(stat);
	}

	// Token: 0x0600294F RID: 10575 RVA: 0x000F2C18 File Offset: 0x000F0E18
	public static EffectContext Create()
	{
		return CodeObjectManager.EffectContext.GetNext();
	}

	// Token: 0x040032BB RID: 12987
	private GameObject _source;

	// Token: 0x040032BC RID: 12988
	private GameObject _target;

	// Token: 0x040032BD RID: 12989
	private Ability _ability;

	// Token: 0x040032BE RID: 12990
	private CombatController _combat;

	// Token: 0x040032BF RID: 12991
	private Dictionary<string, float> _contextValues;

	// Token: 0x040032C0 RID: 12992
	private Dictionary<string, GameObject> _contextObjects;

	// Token: 0x040032C1 RID: 12993
	private Vector3? _origin;

	// Token: 0x040032C2 RID: 12994
	private Transform _originTransform;

	// Token: 0x040032C3 RID: 12995
	private eEffectChainType _chainType;

	// Token: 0x040032C4 RID: 12996
	private HashSet<GameObject> _aoeTargets;

	// Token: 0x040032C5 RID: 12997
	private int _refCount;

	// Token: 0x040032C6 RID: 12998
	private bool _isRefAlive;

	// Token: 0x040032C7 RID: 12999
	private bool _casterIsImportant;

	// Token: 0x040032C8 RID: 13000
	private EffectContext _linkedContext;

	// Token: 0x040032C9 RID: 13001
	private StatsSnapshot _statsSnapshot;

	// Token: 0x040032CA RID: 13002
	private StatsComponent _sourceStats;

	// Token: 0x040032CB RID: 13003
	private Collider _targetCollider;

	// Token: 0x040032CC RID: 13004
	private Collider _sourceCollider;

	// Token: 0x040032CD RID: 13005
	private BaseStatsComponent _sourceBaseStats;
}
