using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004E0 RID: 1248
public abstract class Effect : IPoolable
{
	// Token: 0x060028E7 RID: 10471 RVA: 0x000F1628 File Offset: 0x000EF828
	public Effect()
	{
	}

	// Token: 0x170005B9 RID: 1465
	// (get) Token: 0x060028E8 RID: 10472 RVA: 0x000F1630 File Offset: 0x000EF830
	public GameObject Owner
	{
		get
		{
			return this._owner;
		}
	}

	// Token: 0x170005BA RID: 1466
	// (get) Token: 0x060028E9 RID: 10473 RVA: 0x000F1638 File Offset: 0x000EF838
	public GameObject Target
	{
		get
		{
			if (this._target == null)
			{
				return null;
			}
			return this._target.Target as GameObject;
		}
	}

	// Token: 0x170005BB RID: 1467
	// (get) Token: 0x060028EA RID: 10474 RVA: 0x000F1658 File Offset: 0x000EF858
	public EffectModel Model
	{
		get
		{
			return this._model;
		}
	}

	// Token: 0x170005BC RID: 1468
	// (get) Token: 0x060028EB RID: 10475 RVA: 0x000F1660 File Offset: 0x000EF860
	public bool IsEnabled
	{
		get
		{
			return this._isEnabled;
		}
	}

	// Token: 0x170005BD RID: 1469
	// (get) Token: 0x060028EC RID: 10476 RVA: 0x000F1668 File Offset: 0x000EF868
	public virtual bool IsFinished
	{
		get
		{
			if (this.IsTemporary)
			{
				return this.RunningTime >= this.Duration;
			}
			return !this.IsPermanent;
		}
	}

	// Token: 0x170005BE RID: 1470
	// (get) Token: 0x060028ED RID: 10477 RVA: 0x000F16A0 File Offset: 0x000EF8A0
	public float RunningTime
	{
		get
		{
			return Time.time - this._startTime;
		}
	}

	// Token: 0x170005BF RID: 1471
	// (get) Token: 0x060028EE RID: 10478 RVA: 0x000F16B0 File Offset: 0x000EF8B0
	// (set) Token: 0x060028EF RID: 10479 RVA: 0x000F16DC File Offset: 0x000EF8DC
	public float TimeRemaining
	{
		get
		{
			if (this.IsPermanent)
			{
				return -1f;
			}
			return this.Duration - this.RunningTime;
		}
		set
		{
			if (value == -1f)
			{
				this.Duration = -1f;
			}
			else
			{
				this.Duration = this.RunningTime + value;
			}
		}
	}

	// Token: 0x170005C0 RID: 1472
	// (get) Token: 0x060028F0 RID: 10480 RVA: 0x000F1708 File Offset: 0x000EF908
	// (set) Token: 0x060028F1 RID: 10481 RVA: 0x000F1710 File Offset: 0x000EF910
	public string Label { get; set; }

	// Token: 0x170005C1 RID: 1473
	// (get) Token: 0x060028F2 RID: 10482 RVA: 0x000F171C File Offset: 0x000EF91C
	// (set) Token: 0x060028F3 RID: 10483 RVA: 0x000F1724 File Offset: 0x000EF924
	public EffectContext Context { get; private set; }

	// Token: 0x170005C2 RID: 1474
	// (get) Token: 0x060028F4 RID: 10484 RVA: 0x000F1730 File Offset: 0x000EF930
	// (set) Token: 0x060028F5 RID: 10485 RVA: 0x000F1738 File Offset: 0x000EF938
	public float Duration { get; set; }

	// Token: 0x170005C3 RID: 1475
	// (get) Token: 0x060028F6 RID: 10486 RVA: 0x000F1744 File Offset: 0x000EF944
	// (set) Token: 0x060028F7 RID: 10487 RVA: 0x000F174C File Offset: 0x000EF94C
	public bool WillBeRemoved { get; set; }

	// Token: 0x170005C4 RID: 1476
	// (get) Token: 0x060028F8 RID: 10488 RVA: 0x000F1758 File Offset: 0x000EF958
	public bool IsInstant
	{
		get
		{
			return this.Duration == 0f;
		}
	}

	// Token: 0x170005C5 RID: 1477
	// (get) Token: 0x060028F9 RID: 10489 RVA: 0x000F1768 File Offset: 0x000EF968
	public bool IsPermanent
	{
		get
		{
			return this.Duration < 0f;
		}
	}

	// Token: 0x170005C6 RID: 1478
	// (get) Token: 0x060028FA RID: 10490 RVA: 0x000F1778 File Offset: 0x000EF978
	public bool IsTemporary
	{
		get
		{
			return this.Duration > 0f;
		}
	}

	// Token: 0x060028FB RID: 10491 RVA: 0x000F1788 File Offset: 0x000EF988
	public virtual void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		this._owner = owner;
		this._model = model;
		this._isEnabled = true;
		this.Context = context;
		if (model.UseDurationFormula)
		{
			this.Duration = this._model.durationFormula.CreateValue(owner, context, this).Value;
		}
		else
		{
			this.Duration = this._model.Duration;
		}
		if (model.endEvents != (eEffectEvent)0)
		{
			if (context.Ability != null)
			{
				context.Ability.AddEffectEventHandler(new Ability.EffectEventHandler(this.OnEffectEvent));
			}
			if (context.Combat != null)
			{
				context.Combat.AddEffectEventHandler(new CombatController.EffectEventHandler(this.OnEffectEvent));
			}
			if ((model.endEvents & eEffectEvent.AnimEvent) > (eEffectEvent)0 && context.Source != null)
			{
				AnimationController component = context.Source.GetComponent<AnimationController>();
				if (component != null)
				{
					component.OnEffectEvent += this.OnAnimationEffectEvent;
				}
			}
			if ((model.endEvents & eEffectEvent.EnterCombat) > (eEffectEvent)0 && owner != null)
			{
				CombatController component2 = owner.GetComponent<CombatController>();
				if (component2 != null)
				{
					component2.OnEnterCombat += delegate()
					{
						this.OnEffectEvent(eEffectEvent.EnterCombat);
					};
				}
			}
			if ((model.endEvents & eEffectEvent.LeaveCombat) > (eEffectEvent)0 && owner != null)
			{
				CombatController component3 = owner.GetComponent<CombatController>();
				if (component3 != null)
				{
					component3.OnEnterCombat += delegate()
					{
						this.OnEffectEvent(eEffectEvent.LeaveCombat);
					};
				}
			}
		}
	}

	// Token: 0x060028FC RID: 10492 RVA: 0x000F191C File Offset: 0x000EFB1C
	public void OnPoolActivate()
	{
		this.Reset();
	}

	// Token: 0x060028FD RID: 10493 RVA: 0x000F1924 File Offset: 0x000EFB24
	public void OnPoolDeactivate()
	{
		this.Reset();
	}

	// Token: 0x060028FE RID: 10494 RVA: 0x000F192C File Offset: 0x000EFB2C
	protected virtual void Reset()
	{
		this._model = null;
		this._owner = null;
		this._startTime = 0f;
		this._isEnabled = false;
		this._target = null;
		this.WillBeRemoved = false;
		this.Label = null;
		this.Context = null;
		this.Duration = 0f;
		this._siblingEffect = null;
	}

	// Token: 0x060028FF RID: 10495 RVA: 0x000F1988 File Offset: 0x000EFB88
	public void Enable()
	{
		this._isEnabled = true;
	}

	// Token: 0x06002900 RID: 10496 RVA: 0x000F1994 File Offset: 0x000EFB94
	public void Disable()
	{
		this._isEnabled = false;
	}

	// Token: 0x06002901 RID: 10497 RVA: 0x000F19A0 File Offset: 0x000EFBA0
	public virtual void Remove()
	{
		if (!this.IsInstant)
		{
			EffectReceiver effectReceiver = this.GetEffectReceiver();
			if (effectReceiver != null)
			{
				effectReceiver.RemoveEffect(this);
			}
		}
	}

	// Token: 0x06002902 RID: 10498 RVA: 0x000F19CC File Offset: 0x000EFBCC
	public void RemoveQueued()
	{
		if (!this.IsInstant)
		{
			EffectReceiver effectReceiver = this.GetEffectReceiver();
			if (effectReceiver != null)
			{
				effectReceiver.RemoveQueued(this);
			}
		}
	}

	// Token: 0x06002903 RID: 10499 RVA: 0x000F19F8 File Offset: 0x000EFBF8
	public void Cast(GameObject target)
	{
		if (this.Target != null)
		{
			Debug.LogWarning("Can only cast an effect on one target. Go back to the effect model to create a copy.");
		}
		this._target = new WeakReference(target);
		if (this.IsTargetImmune() && this.Context.Source != target)
		{
			this.Destroy();
			return;
		}
		if (this.Context.Ability != null)
		{
			this.Context.Ability.OnHitTarget(target);
		}
		if (!this.IsInstant)
		{
			EffectReceiver effectReceiver = this.GetEffectReceiver();
			if (effectReceiver != null)
			{
				this._startTime = Time.time;
				effectReceiver.AddEffect(this);
			}
		}
		else
		{
			this.ApplyToTarget(target);
			this.Destroy();
		}
		if (this.Model != null && this.Model.hasSiblingEffect && this.Model.siblingEffect != null)
		{
			this._siblingEffect = this.Model.siblingEffect.CreateAndCast(this.Owner, target, this.Context);
		}
	}

	// Token: 0x06002904 RID: 10500 RVA: 0x000F1B0C File Offset: 0x000EFD0C
	public void Cast(Vector3 targetPosition)
	{
		if (!this.IsInstant)
		{
			if (!this.IsTargetImmune())
			{
				EffectReceiver effectReceiver = this.GetEffectReceiver();
				if (effectReceiver != null)
				{
					this._startTime = Time.time;
					effectReceiver.AddEffect(this);
				}
			}
		}
		else
		{
			this.ApplyAtPosition(targetPosition);
			this.Destroy();
		}
		if (this.Model != null && this.Model.hasSiblingEffect && this.Model.siblingEffect != null)
		{
			this._siblingEffect = this.Model.siblingEffect.CreateAndCast(this.Owner, targetPosition, this.Context);
		}
	}

	// Token: 0x06002905 RID: 10501 RVA: 0x000F1BBC File Offset: 0x000EFDBC
	public bool Update()
	{
		if (this.IsEnabled)
		{
			this.UpdateEffect();
		}
		return this.IsFinished;
	}

	// Token: 0x06002906 RID: 10502 RVA: 0x000F1BE4 File Offset: 0x000EFDE4
	public virtual Dictionary<string, string> GetEditorInfo()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (this.IsPermanent)
		{
			dictionary.Add("Duration", "Permanent");
		}
		if (this.IsTemporary)
		{
			float num = this.Duration - (Time.time - this._startTime);
			num = Mathf.Round(num * 100f) / 100f;
			dictionary.Add("Duration", this.Duration.ToString() + "s (" + num.ToString() + "s Left)");
		}
		return dictionary;
	}

	// Token: 0x06002907 RID: 10503 RVA: 0x000F1C74 File Offset: 0x000EFE74
	public override string ToString()
	{
		return GameUtils.ConvertToFriendlyName(base.ToString()) + " (" + this.Label + ")";
	}

	// Token: 0x06002908 RID: 10504 RVA: 0x000F1CA4 File Offset: 0x000EFEA4
	protected EffectReceiver GetEffectReceiver()
	{
		UnityEngine.Object receiverComponent = this.GetReceiverComponent();
		if (receiverComponent == null)
		{
			return null;
		}
		return (receiverComponent as IEffectReceiverComponent).GetEffectReceiver();
	}

	// Token: 0x06002909 RID: 10505 RVA: 0x000F1CD4 File Offset: 0x000EFED4
	public Component GetReceiverComponent()
	{
		Type receiverComponentType = this._model.GetReceiverComponentType();
		if (receiverComponentType == null)
		{
			Debug.LogWarning("Effect model " + base.GetType().ToString() + " does not define a receiver component type.");
			return null;
		}
		if (this._model.owner == EffectModel.eOwner.Global && receiverComponentType == typeof(IEffectReceiverComponent))
		{
			return GlobalEffectReceiver.Instance;
		}
		if (this._model.owner != EffectModel.eOwner.Source || !(this.Context.Source != null))
		{
			return (!(this.Target == null)) ? this.Target.GetComponent(receiverComponentType) : null;
		}
		Component[] components = this.Context.Source.GetComponents(receiverComponentType);
		if (components.Length == 0)
		{
			return null;
		}
		foreach (Component component in components)
		{
			if (component is IEffectReceiverComponent && (component as IEffectReceiverComponent).GetEffectReceiver() != null)
			{
				return component;
			}
		}
		return components[0];
	}

	// Token: 0x0600290A RID: 10506 RVA: 0x000F1DE4 File Offset: 0x000EFFE4
	protected bool IsTargetOnNavmesh()
	{
		GameObject gameObject = this.Target;
		if (null != this._model && this._model.owner == EffectModel.eOwner.Source && this.Context != null && this.Context.Source != null)
		{
			gameObject = this.Context.Source;
		}
		if (gameObject != null && gameObject.GetComponent<EnemyController>() != null)
		{
			LocomotionComponentAPP component = gameObject.GetComponent<LocomotionComponentAPP>();
			if (component != null)
			{
				return component.HasWalkedOnNavmesh;
			}
		}
		return true;
	}

	// Token: 0x0600290B RID: 10507 RVA: 0x000F1E80 File Offset: 0x000F0080
	protected virtual bool IsTargetImmune()
	{
		GameObject gameObject;
		if (null != this._model && this._model.owner == EffectModel.eOwner.Source && this.Context != null && this.Context.Source != null)
		{
			gameObject = this.Context.Source;
		}
		else
		{
			gameObject = this.Target;
		}
		if (gameObject != null)
		{
			ConditionComponent component = gameObject.GetComponent<ConditionComponent>();
			if (component != null)
			{
				return component.IsImmune;
			}
		}
		return false;
	}

	// Token: 0x0600290C RID: 10508 RVA: 0x000F1F14 File Offset: 0x000F0114
	protected virtual void OnEffectEvent(eEffectEvent evt)
	{
		if (this.Model == null)
		{
			return;
		}
		if ((evt & this.Model.endEvents) == evt)
		{
			this.Remove();
		}
	}

	// Token: 0x0600290D RID: 10509 RVA: 0x000F1F44 File Offset: 0x000F0144
	protected void OnAnimationEffectEvent(int index)
	{
		if (this.Model == null)
		{
			return;
		}
		if (this.Model.endEventAnimIndex == index)
		{
			this.OnEffectEvent(eEffectEvent.AnimEvent);
		}
	}

	// Token: 0x0600290E RID: 10510 RVA: 0x000F1F80 File Offset: 0x000F0180
	public void ResetTime()
	{
		this._startTime = Time.time;
	}

	// Token: 0x0600290F RID: 10511 RVA: 0x000F1F90 File Offset: 0x000F0190
	public void StopEffect()
	{
		if (this.Context.Ability != null)
		{
			this.Context.Ability.RemoveEffectEventHandler(new Ability.EffectEventHandler(this.OnEffectEvent));
		}
		if (null != this.Context.Combat)
		{
			this.Context.Combat.RemoveEffectEventHandler(new CombatController.EffectEventHandler(this.OnEffectEvent));
		}
		if ((this.Model.endEvents & eEffectEvent.AnimEvent) > (eEffectEvent)0 && this.Context.Source != null)
		{
			AnimationController component = this.Context.Source.GetComponent<AnimationController>();
			if (component != null)
			{
				component.OnEffectEvent -= this.OnAnimationEffectEvent;
			}
		}
		this.Stop();
		if (this.Model.hasEndEffect && this.Model.endEffect != null)
		{
			GameObject target = this.Context.Target;
			if (target != null)
			{
				this.Model.endEffect.CreateAndCast(this.Owner, target, this.Context);
			}
			else
			{
				this.Model.endEffect.CreateAndCast(this.Owner, this.Context.TargetPosition, this.Context);
			}
		}
		if (this._siblingEffect != null)
		{
			this._siblingEffect.Remove();
		}
		if (!this.Context.IsRefAlive)
		{
			DebugSystem.LogError("Context reference is not alive by end of effect");
		}
		this.Destroy();
	}

	// Token: 0x06002910 RID: 10512 RVA: 0x000F2120 File Offset: 0x000F0320
	private void Destroy()
	{
		this.Context.ReleaseReference();
		CodeObjectManager.GetEffectManager(base.GetType()).Destroy(this);
	}

	// Token: 0x06002911 RID: 10513 RVA: 0x000F214C File Offset: 0x000F034C
	public virtual void Start()
	{
	}

	// Token: 0x06002912 RID: 10514 RVA: 0x000F2150 File Offset: 0x000F0350
	protected virtual void Stop()
	{
	}

	// Token: 0x06002913 RID: 10515 RVA: 0x000F2154 File Offset: 0x000F0354
	protected virtual void ApplyToTarget(GameObject target)
	{
	}

	// Token: 0x06002914 RID: 10516 RVA: 0x000F2158 File Offset: 0x000F0358
	protected virtual void ApplyAtPosition(Vector3 targetPosition)
	{
	}

	// Token: 0x06002915 RID: 10517 RVA: 0x000F215C File Offset: 0x000F035C
	protected virtual void UpdateEffect()
	{
	}

	// Token: 0x06002916 RID: 10518 RVA: 0x000F2160 File Offset: 0x000F0360
	public static int SortTargetCollider(Collider a, Collider b)
	{
		BaseStatsComponent component = a.gameObject.GetComponent<BaseStatsComponent>();
		BaseStatsComponent component2 = b.gameObject.GetComponent<BaseStatsComponent>();
		return Effect.SortTargetCollider(component, component2);
	}

	// Token: 0x06002917 RID: 10519 RVA: 0x000F218C File Offset: 0x000F038C
	public static int SortTargetCollider(BaseStatsComponent aStats, BaseStatsComponent bStats)
	{
		long num = (!(aStats == null)) ? aStats.TargetSortValue : long.MinValue;
		long value = (!(bStats == null)) ? bStats.TargetSortValue : long.MinValue;
		return -num.CompareTo(value);
	}

	// Token: 0x040032AD RID: 12973
	private EffectModel _model;

	// Token: 0x040032AE RID: 12974
	private GameObject _owner;

	// Token: 0x040032AF RID: 12975
	private float _startTime;

	// Token: 0x040032B0 RID: 12976
	private bool _isEnabled;

	// Token: 0x040032B1 RID: 12977
	private WeakReference _target;

	// Token: 0x040032B2 RID: 12978
	private Effect _siblingEffect;
}
