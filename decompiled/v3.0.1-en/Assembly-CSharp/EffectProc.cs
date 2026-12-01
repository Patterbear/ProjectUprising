using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000504 RID: 1284
public class EffectProc : Effect
{
	// Token: 0x06002A47 RID: 10823 RVA: 0x000F94CC File Offset: 0x000F76CC
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectProcModel effectProcModel = model as EffectProcModel;
		this._events = effectProcModel.procEvents;
		this._totalCharges = effectProcModel.charges;
		this._effectModel = effectProcModel.effect;
		this._effectModelCharge = effectProcModel.effectCharge;
		this._targetType = effectProcModel.effectTarget;
		this._animEventIndex = effectProcModel.animEventIndex;
		this._procCooldown = effectProcModel.procCooldown;
		this._buffType = effectProcModel.buff;
		this._conditionType = effectProcModel.condition;
		this._dotType = effectProcModel.dot;
	}

	// Token: 0x06002A48 RID: 10824 RVA: 0x000F9564 File Offset: 0x000F7764
	protected override void Reset()
	{
		base.Reset();
		this._events = new List<ProcEvent.eType>();
		this._totalCharges = 0;
		this._targetType = EffectProcModel.eTargetType.Source;
		this._effectModel = null;
		this._effectModelCharge = null;
		this._effectCharge = null;
		this._chargesUsed = 0;
		this._animEventIndex = 0;
	}

	// Token: 0x06002A49 RID: 10825 RVA: 0x000F95B4 File Offset: 0x000F77B4
	public override void Start()
	{
		StatsComponent statsComponent = this.GetStatsComponent();
		if (statsComponent != null && statsComponent.ProcManager != null)
		{
			for (int i = 0; i < this._events.Count; i++)
			{
				statsComponent.ProcManager.Subscribe(this._events[i], new ProcEvent.ProcEventHandler(this.FireEvent));
			}
		}
		EffectContext effectContext = EffectContext.Create();
		if (base.Context.Source != null)
		{
			effectContext.Initialize(base.Context.Source, base.Context.Source, null);
			effectContext.DeepCopyContextValues(base.Context);
			if (this._effectModelCharge != null && this._effectCharge == null)
			{
				this._effectCharge = this._effectModelCharge.CreateAndCast(base.Context.Source, base.Context.Source, effectContext);
			}
		}
	}

	// Token: 0x06002A4A RID: 10826 RVA: 0x000F96A8 File Offset: 0x000F78A8
	protected override void Stop()
	{
		if (this._effectCharge != null && this._chargesUsed < this._totalCharges)
		{
			this._effectCharge.Remove();
		}
		StatsComponent statsComponent = this.GetStatsComponent();
		if (statsComponent != null)
		{
			for (int i = 0; i < this._events.Count; i++)
			{
				statsComponent.ProcManager.Unsubscribe(this._events[i], new ProcEvent.ProcEventHandler(this.FireEvent));
			}
		}
	}

	// Token: 0x06002A4B RID: 10827 RVA: 0x000F9730 File Offset: 0x000F7930
	public void FireEvent(ProcEvent.eType evt, GameObject source, GameObject target, float amount)
	{
		if ((evt == ProcEvent.eType.AnimationEvent && amount != (float)this._animEventIndex) || (source != base.Owner && ((evt == ProcEvent.eType.BuffApplied && (EffectBuff.eEditorBuffType)amount != this._buffType) || (evt == ProcEvent.eType.ConditionApplied && (ConditionComponent.eCondition)amount != this._conditionType) || (evt == ProcEvent.eType.DoTApplied && (EffectDoT.eType)amount != this._dotType))))
		{
			return;
		}
		if (Time.time - this._lastProcTime < this._procCooldown)
		{
			return;
		}
		if (this._effectModel == null && this._effectModelCharge == null)
		{
			Debug.LogWarning("Effect proc has no sub effect in it. Remove the proc effect rather than setting its child to none.");
			return;
		}
		GameObject gameObject;
		switch (this._targetType)
		{
		default:
			gameObject = base.Context.Source;
			break;
		case EffectProcModel.eTargetType.ProcSource:
			gameObject = source;
			break;
		case EffectProcModel.eTargetType.ProcTarget:
			gameObject = target;
			break;
		}
		if (gameObject == null)
		{
			return;
		}
		if (!base.Context.IsRefAlive)
		{
			DebugSystem.LogError("The context on this proc effect has already been reset!");
		}
		if (base.Context.Source == null)
		{
			DebugSystem.LogError("Trying to launch projectile with a bad Context.Source");
			DebugSystem.LogError("Context.Target is " + base.Context.Target);
			DebugSystem.LogError("Context Reference is Alive? " + base.Context.IsRefAlive);
		}
		else
		{
			EffectContext effectContext = EffectContext.Create();
			if (base.Context.Source == null)
			{
				DebugSystem.LogError("Context source is null on this projectile after creating a new context!");
			}
			else
			{
				effectContext.Initialize(base.Context.Source, gameObject, base.Context.Ability);
				effectContext.DeepCopyContextValues(base.Context);
				effectContext["ProcAmount"] = new float?(amount);
				if (this._effectModel != null)
				{
					this._lastProcTime = Time.time;
					this._effectModel.CreateAndCast(base.Context.Source, gameObject, effectContext);
				}
			}
		}
		if (this._totalCharges != -1)
		{
			this._chargesUsed++;
			if (this._chargesUsed >= this._totalCharges)
			{
				if (this._effectCharge != null)
				{
					this._effectCharge.Remove();
				}
				this.Remove();
			}
		}
	}

	// Token: 0x06002A4C RID: 10828 RVA: 0x000F9994 File Offset: 0x000F7B94
	public override Dictionary<string, string> GetEditorInfo()
	{
		Dictionary<string, string> editorInfo = base.GetEditorInfo();
		for (int i = 0; i < this._events.Count; i++)
		{
			editorInfo.Add("Event " + i + ":", this._events[i].ToString());
		}
		if (this._totalCharges != -1)
		{
			editorInfo.Add("Charges", this._totalCharges - this._chargesUsed + "/" + this._totalCharges);
		}
		return editorInfo;
	}

	// Token: 0x06002A4D RID: 10829 RVA: 0x000F9A34 File Offset: 0x000F7C34
	private StatsComponent GetStatsComponent()
	{
		return base.GetReceiverComponent() as StatsComponent;
	}

	// Token: 0x0400339A RID: 13210
	private List<ProcEvent.eType> _events;

	// Token: 0x0400339B RID: 13211
	private int _totalCharges;

	// Token: 0x0400339C RID: 13212
	private EffectProcModel.eTargetType _targetType;

	// Token: 0x0400339D RID: 13213
	private EffectModel _effectModel;

	// Token: 0x0400339E RID: 13214
	private EffectModel _effectModelCharge;

	// Token: 0x0400339F RID: 13215
	private int _animEventIndex;

	// Token: 0x040033A0 RID: 13216
	private int _chargesUsed;

	// Token: 0x040033A1 RID: 13217
	private Effect _effectCharge;

	// Token: 0x040033A2 RID: 13218
	private float _lastProcTime;

	// Token: 0x040033A3 RID: 13219
	private float _procCooldown;

	// Token: 0x040033A4 RID: 13220
	private EffectBuff.eEditorBuffType _buffType;

	// Token: 0x040033A5 RID: 13221
	private ConditionComponent.eCondition _conditionType;

	// Token: 0x040033A6 RID: 13222
	private EffectDoT.eType _dotType;
}
