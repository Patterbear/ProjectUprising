using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004E7 RID: 1255
public class EffectReceiver
{
	// Token: 0x06002974 RID: 10612 RVA: 0x000F3384 File Offset: 0x000F1584
	public EffectReceiver(GameObject owner)
	{
		this._effects = new List<Effect>();
	}

	// Token: 0x170005E4 RID: 1508
	// (get) Token: 0x06002975 RID: 10613 RVA: 0x000F33C4 File Offset: 0x000F15C4
	public List<Effect> Effects
	{
		get
		{
			return this._effects;
		}
	}

	// Token: 0x06002976 RID: 10614 RVA: 0x000F33CC File Offset: 0x000F15CC
	public void AddEffect(Effect effect)
	{
		if (effect == null)
		{
			return;
		}
		if (this._isIterating)
		{
			this._queuedAdditions.Enqueue(effect);
			return;
		}
		if (!effect.WillBeRemoved)
		{
			if (effect.Model.isUnique && this._uniqueEffects.ContainsKey(effect.Model.uniqueName))
			{
				this.ResolveUniqueConflict(effect);
				return;
			}
			this.AddAndStartEffect(effect);
		}
	}

	// Token: 0x06002977 RID: 10615 RVA: 0x000F3440 File Offset: 0x000F1640
	public void RemoveEffect(Effect effect)
	{
		if (effect == null)
		{
			return;
		}
		if (this._isIterating)
		{
			this.RemoveQueued(effect);
			return;
		}
		if (GameUtils.FastRemove<Effect>(this._effects, effect))
		{
			if (effect.Model.isUnique)
			{
				this._uniqueEffects.Remove(effect.Model.uniqueName);
			}
			effect.StopEffect();
		}
	}

	// Token: 0x06002978 RID: 10616 RVA: 0x000F34A8 File Offset: 0x000F16A8
	public void RemoveQueued(Effect effect)
	{
		if (!effect.WillBeRemoved)
		{
			effect.WillBeRemoved = true;
			this._queuedRemovals.Enqueue(effect);
		}
	}

	// Token: 0x06002979 RID: 10617 RVA: 0x000F34C8 File Offset: 0x000F16C8
	public void Clear()
	{
		if (this._isClearing)
		{
			return;
		}
		this._isIterating = true;
		this._isClearing = true;
		foreach (Effect effect in this._effects)
		{
			effect.StopEffect();
		}
		this._isIterating = false;
		this._isClearing = false;
		this._effects.Clear();
		this._uniqueEffects.Clear();
		this._queuedAdditions.Clear();
		this._queuedRemovals.Clear();
	}

	// Token: 0x0600297A RID: 10618 RVA: 0x000F3584 File Offset: 0x000F1784
	public void Update()
	{
		this.FlushQueuedEffects();
		this._isIterating = true;
		int i = 0;
		while (i < this._effects.Count)
		{
			Effect effect = this._effects[i];
			bool flag = effect.Update();
			if (!this._isIterating)
			{
				break;
			}
			if (flag)
			{
				if (effect.Model.isUnique)
				{
					this._uniqueEffects.Remove(effect.Model.uniqueName);
				}
				GameUtils.FastRemove<Effect>(this._effects, i);
				effect.StopEffect();
			}
			else
			{
				i++;
			}
		}
		this._isIterating = false;
		this.FlushQueuedEffects();
	}

	// Token: 0x0600297B RID: 10619 RVA: 0x000F3630 File Offset: 0x000F1830
	private void FlushQueuedEffects()
	{
		while (this._queuedAdditions.Count > 0)
		{
			this.AddEffect(this._queuedAdditions.Dequeue());
		}
		while (this._queuedRemovals.Count > 0)
		{
			Effect effect = this._queuedRemovals.Dequeue();
			effect.WillBeRemoved = false;
			this.RemoveEffect(effect);
		}
	}

	// Token: 0x0600297C RID: 10620 RVA: 0x000F3694 File Offset: 0x000F1894
	private void AddAndStartEffect(Effect effect)
	{
		if (effect.Model.isUnique)
		{
			this._uniqueEffects.Add(effect.Model.uniqueName, effect);
		}
		this._effects.Add(effect);
		effect.Start();
	}

	// Token: 0x0600297D RID: 10621 RVA: 0x000F36DC File Offset: 0x000F18DC
	private void ResolveUniqueConflict(Effect newEffect)
	{
		Effect effect = this._uniqueEffects[newEffect.Model.uniqueName];
		if (effect.IsPermanent)
		{
			return;
		}
		EffectContext context = effect.Context;
		EffectContext context2 = newEffect.Context;
		float num = Mathf.Max(effect.TimeRemaining, newEffect.TimeRemaining);
		if (newEffect.IsPermanent)
		{
			num = -1f;
		}
		float statValue = context.GetStatValue(eStatType.Damage);
		float statValue2 = context2.GetStatValue(eStatType.Damage);
		if (statValue > statValue2 && num != -1f)
		{
			effect.TimeRemaining = num;
		}
		else
		{
			newEffect.Duration = num;
			this.RemoveEffect(effect);
			this.AddAndStartEffect(newEffect);
		}
	}

	// Token: 0x04003304 RID: 13060
	private List<Effect> _effects;

	// Token: 0x04003305 RID: 13061
	private Queue<Effect> _queuedAdditions = new Queue<Effect>();

	// Token: 0x04003306 RID: 13062
	private Queue<Effect> _queuedRemovals = new Queue<Effect>();

	// Token: 0x04003307 RID: 13063
	private bool _isIterating;

	// Token: 0x04003308 RID: 13064
	private bool _isClearing;

	// Token: 0x04003309 RID: 13065
	private Dictionary<string, Effect> _uniqueEffects = new Dictionary<string, Effect>();
}
