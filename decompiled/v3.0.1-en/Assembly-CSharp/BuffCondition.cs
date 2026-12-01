using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008E9 RID: 2281
public class BuffCondition
{
	// Token: 0x0600448C RID: 17548 RVA: 0x00164DE0 File Offset: 0x00162FE0
	public BuffCondition(Transform parent, BuffCondition.eBuffType type, StatsComponent statsComponent, CharacterComponent characterComponent)
	{
		this._characterComponent = characterComponent;
		this._type = type;
		this._stacks = 0;
		GlobalBuffDataElement buffData = GlobalBuffData.Instance.GetBuffData(type, 1);
		this._modifiers = new Dictionary<eStatType, StatModifier>();
		foreach (BuffStatInfo buffStatInfo in buffData.BuffStatInfos)
		{
			Stat stat = statsComponent.GetStat(buffStatInfo.stat);
			if (stat == null)
			{
				Debug.LogError("Buff failed to find stat: " + buffStatInfo.stat);
			}
			if (stat != null)
			{
				StatModifier.eCombinationType combinationType = buffStatInfo.combinationType;
				StatModifier statModifier = new StatModifier("Buff/Debuff " + this._type.ToString(), buffStatInfo.stat, 0f, combinationType);
				this._modifiers.Add(buffStatInfo.stat, statModifier);
				stat.AddModifier(statModifier);
			}
		}
		ObjectManager.instance.Preload(GlobalBuffData.Instance.GetVFXIconForBuff(this._type, 1));
		ObjectManager.instance.Preload(GlobalBuffData.Instance.GetVFXIconForBuff(this._type, -1));
		this._parent = parent;
		this._maxStacks = GlobalBuffData.Instance.maxBuffStacks;
	}

	// Token: 0x17000B28 RID: 2856
	// (get) Token: 0x0600448D RID: 17549 RVA: 0x00164F54 File Offset: 0x00163154
	public int NumStacks
	{
		get
		{
			return this._stacks;
		}
	}

	// Token: 0x17000B29 RID: 2857
	// (get) Token: 0x0600448E RID: 17550 RVA: 0x00164F5C File Offset: 0x0016315C
	public int EffectiveStacks
	{
		get
		{
			return Math.Sign(this._stacks) * Math.Min(Math.Abs(this._stacks), this._maxStacks);
		}
	}

	// Token: 0x17000B2A RID: 2858
	// (get) Token: 0x0600448F RID: 17551 RVA: 0x00164F8C File Offset: 0x0016318C
	// (set) Token: 0x06004490 RID: 17552 RVA: 0x00164F94 File Offset: 0x00163194
	public GameObject VfxIcon
	{
		get
		{
			return this._vfxIcon;
		}
		private set
		{
			this._vfxIcon = value;
		}
	}

	// Token: 0x17000B2B RID: 2859
	// (get) Token: 0x06004492 RID: 17554 RVA: 0x00164FAC File Offset: 0x001631AC
	// (set) Token: 0x06004491 RID: 17553 RVA: 0x00164FA0 File Offset: 0x001631A0
	public float TimeBeforeLastStackExpires
	{
		get
		{
			return this.lastStackFallOffTime;
		}
		private set
		{
			this.lastStackFallOffTime = value;
		}
	}

	// Token: 0x06004493 RID: 17555 RVA: 0x00164FB4 File Offset: 0x001631B4
	public void StartBuff(EffectBuff buff)
	{
		this._buffs.Add(buff);
		if (this._isSuppressed)
		{
			this._suppressedStacks += buff.Stacks;
			return;
		}
		this._stacks += buff.Stacks;
		this.UpdateValues();
	}

	// Token: 0x06004494 RID: 17556 RVA: 0x00165008 File Offset: 0x00163208
	public void StopBuff(EffectBuff buff)
	{
		this._buffs.Remove(buff);
		if (this._isSuppressed)
		{
			this._suppressedStacks -= buff.Stacks;
			return;
		}
		this._stacks -= buff.Stacks;
		this.UpdateValues();
	}

	// Token: 0x06004495 RID: 17557 RVA: 0x0016505C File Offset: 0x0016325C
	public void Reset()
	{
		this._suppressedStacks = 0;
		this._stacks = 0;
		this._currentVFXStacks = 0;
		this._buffs.Clear();
		this.RemoveIcon();
	}

	// Token: 0x06004496 RID: 17558 RVA: 0x00165090 File Offset: 0x00163290
	public void SuppressBuff()
	{
		if (this._isSuppressed)
		{
			return;
		}
		this._isSuppressed = true;
		this._suppressedStacks = this._stacks;
		this._stacks = 0;
		this.UpdateValues();
	}

	// Token: 0x06004497 RID: 17559 RVA: 0x001650CC File Offset: 0x001632CC
	public void StopBuffSuppression()
	{
		this._isSuppressed = false;
		this._stacks = this._suppressedStacks;
		this._suppressedStacks = 0;
		this.UpdateValues();
	}

	// Token: 0x06004498 RID: 17560 RVA: 0x001650FC File Offset: 0x001632FC
	private void UpdateValues()
	{
		int effectiveStacks = this.EffectiveStacks;
		GlobalBuffDataElement buffData = GlobalBuffData.Instance.GetBuffData(this._type, effectiveStacks);
		foreach (BuffStatInfo buffStatInfo in buffData.BuffStatInfos)
		{
			if (buffStatInfo.stat == eStatType.DamageReduction)
			{
				this._modifiers[buffStatInfo.stat].BaseValue = (float)this.EffectiveStacks * buffStatInfo.amountPerStack;
			}
			else
			{
				this._modifiers[buffStatInfo.stat].BaseValue = (float)this.EffectiveStacks * buffStatInfo.amountPerStack / 100f;
			}
		}
		if (effectiveStacks != this._currentVFXStacks)
		{
			if (this._vfxEffect != null)
			{
				this._vfxEffect.Remove();
				this.RemoveIcon();
				this._vfxEffect = null;
			}
			EffectModel vfxmodelForBuff = GlobalBuffData.Instance.GetVFXModelForBuff(this._type, effectiveStacks);
			if (vfxmodelForBuff != null && this._parent != null && this._characterComponent != null && this._characterComponent.Model != null)
			{
				GameObject gameObject = this._parent.gameObject;
				EffectContext effectContext = EffectContext.Create();
				effectContext.Initialize(gameObject, gameObject, null);
				effectContext["CharacterRadius"] = new float?(this._characterComponent.Model.CharacterRadiusNormalized);
				this._vfxEffect = vfxmodelForBuff.CreateAndCast(gameObject, gameObject, effectContext);
				GameObject vfxiconForBuff = GlobalBuffData.Instance.GetVFXIconForBuff(this._type, effectiveStacks);
				if (vfxiconForBuff != null)
				{
					this.VfxIcon = (GameObject)ObjectManager.instance.GetNext(vfxiconForBuff, Vector3.zero, Quaternion.identity, string.Empty);
					this.VfxIcon.transform.parent = HUDContainer.instance.transform;
				}
			}
			this._currentVFXStacks = effectiveStacks;
		}
		this.UpdateStatusDuration();
	}

	// Token: 0x06004499 RID: 17561 RVA: 0x0016531C File Offset: 0x0016351C
	public void RemoveIcon()
	{
		if (this.VfxIcon != null)
		{
			this.VfxIcon.transform.parent = ObjectManager.instance.transform;
			ObjectManager.instance.DestroyManagedObject(this.VfxIcon, 0f, false);
		}
		this._vfxIcon = null;
	}

	// Token: 0x0600449A RID: 17562 RVA: 0x00165374 File Offset: 0x00163574
	private void UpdateStatusDuration()
	{
		float num = 0f;
		for (int i = 0; i < this._buffs.Count; i++)
		{
			if (num < this._buffs[i].TimeRemaining)
			{
				num = this._buffs[i].TimeRemaining;
			}
		}
		this.TimeBeforeLastStackExpires = Time.time + num;
	}

	// Token: 0x04004A2F RID: 18991
	private BuffCondition.eBuffType _type;

	// Token: 0x04004A30 RID: 18992
	private int _stacks;

	// Token: 0x04004A31 RID: 18993
	private Dictionary<eStatType, StatModifier> _modifiers;

	// Token: 0x04004A32 RID: 18994
	private Transform _parent;

	// Token: 0x04004A33 RID: 18995
	private int _maxStacks;

	// Token: 0x04004A34 RID: 18996
	private GlobalBuffDataElement _buffData;

	// Token: 0x04004A35 RID: 18997
	private Effect _vfxEffect;

	// Token: 0x04004A36 RID: 18998
	private int _currentVFXStacks;

	// Token: 0x04004A37 RID: 18999
	private CharacterComponent _characterComponent;

	// Token: 0x04004A38 RID: 19000
	private GameObject _vfxIcon;

	// Token: 0x04004A39 RID: 19001
	private List<EffectBuff> _buffs = new List<EffectBuff>();

	// Token: 0x04004A3A RID: 19002
	private bool _isSuppressed;

	// Token: 0x04004A3B RID: 19003
	private int _suppressedStacks;

	// Token: 0x04004A3C RID: 19004
	private float lastStackFallOffTime;

	// Token: 0x020008EA RID: 2282
	public enum eBuffType
	{
		// Token: 0x04004A3E RID: 19006
		Damage,
		// Token: 0x04004A3F RID: 19007
		Speed,
		// Token: 0x04004A40 RID: 19008
		Armor,
		// Token: 0x04004A41 RID: 19009
		Chilled,
		// Token: 0x04004A42 RID: 19010
		Dodge,
		// Token: 0x04004A43 RID: 19011
		Accuracy
	}
}
