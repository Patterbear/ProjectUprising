using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200050A RID: 1290
public class EffectResourceChange : Effect
{
	// Token: 0x06002A71 RID: 10865 RVA: 0x000FAD44 File Offset: 0x000F8F44
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectResourceChangeModel effectResourceChangeModel = model as EffectResourceChangeModel;
		this._amount = effectResourceChangeModel.amount.CreateValue(owner, context, this);
		this._resourceType = effectResourceChangeModel.resourceType;
		this._interval = effectResourceChangeModel.interval;
		this._elementalType = effectResourceChangeModel.elementalType;
		this._ignoreDirection = effectResourceChangeModel.ignoreDirection;
		this._ignoreDestructibles = effectResourceChangeModel.ignoreDestructibles;
		this._ignoreShieldedTarget = effectResourceChangeModel.ignoreShieldedTarget;
		this._onlyEffectTargets = effectResourceChangeModel.onlyEffectTargets;
	}

	// Token: 0x06002A72 RID: 10866 RVA: 0x000FADCC File Offset: 0x000F8FCC
	protected override void Reset()
	{
		base.Reset();
		this._resourceType = eResourceType.Health;
		this._amount = null;
		this._interval = 0f;
		this._nextTick = 0f;
		this._ignoreDirection = false;
		this._ignoreDestructibles = false;
		this._ignoreShieldedTarget = false;
		this._onlyEffectTargets = false;
		this._elementalType = eDamageType.None;
		this._suppressEffect = false;
	}

	// Token: 0x06002A73 RID: 10867 RVA: 0x000FAE30 File Offset: 0x000F9030
	protected override void ApplyToTarget(GameObject target)
	{
		this.ApplyChange();
	}

	// Token: 0x06002A74 RID: 10868 RVA: 0x000FAE38 File Offset: 0x000F9038
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		this.ApplyChange();
	}

	// Token: 0x06002A75 RID: 10869 RVA: 0x000FAE40 File Offset: 0x000F9040
	public override void Start()
	{
		this._nextTick = Time.time + this._interval;
	}

	// Token: 0x06002A76 RID: 10870 RVA: 0x000FAE54 File Offset: 0x000F9054
	protected override void UpdateEffect()
	{
		if (!this._suppressEffect && Time.time >= this._nextTick)
		{
			this.ApplyChange();
		}
	}

	// Token: 0x06002A77 RID: 10871 RVA: 0x000FAE78 File Offset: 0x000F9078
	private void ApplyChange()
	{
		if (this._ignoreDestructibles && null != base.Target && null != base.Target.GetComponent<DestructibleStatsComponent>())
		{
			return;
		}
		if (this._onlyEffectTargets && (null == base.Target || base.Target.GetComponent<BaseStatsComponent>() == null))
		{
			return;
		}
		float value = this._amount.Value;
		if (this._resourceType == eResourceType.Health)
		{
			this.ApplyHealthChange(value, base.Owner);
		}
		else if (this._resourceType == eResourceType.Energy)
		{
			this.ApplyEnergyChange(value, base.Owner);
		}
		else if (this._resourceType == eResourceType.Mana)
		{
			this.ApplyManaChange(value, base.Owner);
		}
		else if (this._resourceType == eResourceType.TempHealth)
		{
			this.ApplyTempHealthChange(value, base.Owner);
		}
		this._nextTick += this._interval;
	}

	// Token: 0x06002A78 RID: 10872 RVA: 0x000FAF7C File Offset: 0x000F917C
	private void ApplyHealthChange(float amount, GameObject source)
	{
		BaseStatsComponent baseStatsComponent = this.GetBaseStatsComponent();
		if (baseStatsComponent == null)
		{
			return;
		}
		if (amount <= 0f)
		{
			baseStatsComponent.DealDamage(-amount, source, (!this._ignoreDirection) ? base.Context.Direction : null, base.Context, this._elementalType, base.Context.ChainType);
		}
		else
		{
			baseStatsComponent.Heal(amount, source);
			EventManager.instance.Raise(new HealEffectEvent(source, baseStatsComponent.gameObject, amount));
		}
	}

	// Token: 0x06002A79 RID: 10873 RVA: 0x000FB010 File Offset: 0x000F9210
	private void ApplyEnergyChange(float amount, GameObject source)
	{
		StatsComponent statsComponent = this.GetStatsComponent();
		if (statsComponent == null)
		{
			return;
		}
		if (this._ignoreShieldedTarget && base.Target != null)
		{
			StatsComponent component = base.Target.GetComponent<StatsComponent>();
			if (component != null)
			{
				EffectReceiver effectReceiver = component.EffectReceiver;
				foreach (Effect effect in effectReceiver.Effects)
				{
					if (effect is EffectDirectionalShield && effect.IsTemporary && component.IsShielded)
					{
						return;
					}
				}
			}
		}
		statsComponent.ChangeEnergyBy(amount, source);
	}

	// Token: 0x06002A7A RID: 10874 RVA: 0x000FB0F0 File Offset: 0x000F92F0
	private void ApplyTempHealthChange(float amount, GameObject source)
	{
		StatsComponent statsComponent = this.GetStatsComponent();
		if (statsComponent == null)
		{
			return;
		}
		statsComponent.ChangeTempHealthBy(amount, source);
	}

	// Token: 0x06002A7B RID: 10875 RVA: 0x000FB11C File Offset: 0x000F931C
	private void ApplyManaChange(float amount, GameObject source)
	{
		StatsComponent statsComponent = this.GetStatsComponent();
		if (statsComponent == null)
		{
			return;
		}
		statsComponent.ChangeManaBy(amount, source);
	}

	// Token: 0x06002A7C RID: 10876 RVA: 0x000FB148 File Offset: 0x000F9348
	private StatsComponent GetStatsComponent()
	{
		return base.GetReceiverComponent() as StatsComponent;
	}

	// Token: 0x06002A7D RID: 10877 RVA: 0x000FB158 File Offset: 0x000F9358
	private BaseStatsComponent GetBaseStatsComponent()
	{
		return base.GetReceiverComponent() as BaseStatsComponent;
	}

	// Token: 0x06002A7E RID: 10878 RVA: 0x000FB168 File Offset: 0x000F9368
	public override Dictionary<string, string> GetEditorInfo()
	{
		Dictionary<string, string> editorInfo = base.GetEditorInfo();
		editorInfo.Add("Resource Type", this._resourceType.ToString());
		editorInfo.Add("Amount", this._amount.Value.ToString());
		editorInfo.Add("Interval", this._interval.ToString());
		editorInfo.Add("Next Tick", Mathf.Round((this._nextTick - Time.time) * 100f) / 100f + "s");
		return editorInfo;
	}

	// Token: 0x06002A7F RID: 10879 RVA: 0x000FB204 File Offset: 0x000F9404
	public void SuppressEffect()
	{
		this._suppressEffect = true;
	}

	// Token: 0x06002A80 RID: 10880 RVA: 0x000FB210 File Offset: 0x000F9410
	public void StopSuppression()
	{
		this._suppressEffect = false;
	}

	// Token: 0x040033C2 RID: 13250
	private eResourceType _resourceType;

	// Token: 0x040033C3 RID: 13251
	private IReferencedValue<float> _amount;

	// Token: 0x040033C4 RID: 13252
	private float _interval;

	// Token: 0x040033C5 RID: 13253
	private float _nextTick;

	// Token: 0x040033C6 RID: 13254
	private bool _ignoreDirection;

	// Token: 0x040033C7 RID: 13255
	private bool _ignoreDestructibles;

	// Token: 0x040033C8 RID: 13256
	private bool _ignoreShieldedTarget;

	// Token: 0x040033C9 RID: 13257
	private bool _onlyEffectTargets;

	// Token: 0x040033CA RID: 13258
	private eDamageType _elementalType;

	// Token: 0x040033CB RID: 13259
	private bool _suppressEffect;
}
