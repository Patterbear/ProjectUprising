using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000907 RID: 2311
public class Stat : IReferencedValue<float>
{
	// Token: 0x060045D1 RID: 17873 RVA: 0x001684F0 File Offset: 0x001666F0
	public Stat(string label = "")
	{
		this._modifiers = new List<StatModifier>();
		this.Label = label;
	}

	// Token: 0x060045D2 RID: 17874 RVA: 0x0016850C File Offset: 0x0016670C
	public Stat(float baseValue, string label = "")
	{
		this.BaseValue = baseValue;
		this.Label = label;
		this._modifiers = new List<StatModifier>();
	}

	// Token: 0x060045D3 RID: 17875 RVA: 0x00168530 File Offset: 0x00166730
	public Stat(float baseValue, eStatType statType, string label = "") : this(baseValue, string.Empty)
	{
		this.StatType = statType;
		this.Label = label;
	}

	// Token: 0x140000BA RID: 186
	// (add) Token: 0x060045D4 RID: 17876 RVA: 0x0016854C File Offset: 0x0016674C
	// (remove) Token: 0x060045D5 RID: 17877 RVA: 0x00168568 File Offset: 0x00166768
	public event Action onStatModified;

	// Token: 0x17000B9F RID: 2975
	// (get) Token: 0x060045D6 RID: 17878 RVA: 0x00168584 File Offset: 0x00166784
	public float Value
	{
		get
		{
			return this.CalculateValue();
		}
	}

	// Token: 0x17000BA0 RID: 2976
	// (get) Token: 0x060045D7 RID: 17879 RVA: 0x0016858C File Offset: 0x0016678C
	// (set) Token: 0x060045D8 RID: 17880 RVA: 0x00168594 File Offset: 0x00166794
	public float BaseValue
	{
		get
		{
			return this.GetBaseValue();
		}
		set
		{
			this.SetBaseValue(value);
		}
	}

	// Token: 0x17000BA1 RID: 2977
	// (get) Token: 0x060045D9 RID: 17881 RVA: 0x001685A0 File Offset: 0x001667A0
	public IEnumerable<StatModifier> Modifiers
	{
		get
		{
			return this._modifiers;
		}
	}

	// Token: 0x17000BA2 RID: 2978
	// (get) Token: 0x060045DA RID: 17882 RVA: 0x001685A8 File Offset: 0x001667A8
	// (set) Token: 0x060045DB RID: 17883 RVA: 0x001685B0 File Offset: 0x001667B0
	public bool IsRating { get; set; }

	// Token: 0x17000BA3 RID: 2979
	// (get) Token: 0x060045DC RID: 17884 RVA: 0x001685BC File Offset: 0x001667BC
	// (set) Token: 0x060045DD RID: 17885 RVA: 0x001685C4 File Offset: 0x001667C4
	public float RatingConstant { get; set; }

	// Token: 0x17000BA4 RID: 2980
	// (get) Token: 0x060045DE RID: 17886 RVA: 0x001685D0 File Offset: 0x001667D0
	// (set) Token: 0x060045DF RID: 17887 RVA: 0x001685D8 File Offset: 0x001667D8
	public float RatingMultiplier { get; set; }

	// Token: 0x17000BA5 RID: 2981
	// (get) Token: 0x060045E0 RID: 17888 RVA: 0x001685E4 File Offset: 0x001667E4
	// (set) Token: 0x060045E1 RID: 17889 RVA: 0x001685EC File Offset: 0x001667EC
	public int CharacterLevel { get; set; }

	// Token: 0x17000BA6 RID: 2982
	// (get) Token: 0x060045E2 RID: 17890 RVA: 0x001685F8 File Offset: 0x001667F8
	// (set) Token: 0x060045E3 RID: 17891 RVA: 0x00168600 File Offset: 0x00166800
	public string Label { get; set; }

	// Token: 0x17000BA7 RID: 2983
	// (get) Token: 0x060045E4 RID: 17892 RVA: 0x0016860C File Offset: 0x0016680C
	// (set) Token: 0x060045E5 RID: 17893 RVA: 0x00168614 File Offset: 0x00166814
	public object MetaStatParameter { get; set; }

	// Token: 0x17000BA8 RID: 2984
	// (get) Token: 0x060045E6 RID: 17894 RVA: 0x00168620 File Offset: 0x00166820
	// (set) Token: 0x060045E7 RID: 17895 RVA: 0x00168628 File Offset: 0x00166828
	public eStatType StatType
	{
		get
		{
			return this._statType;
		}
		set
		{
			this._statType = value;
			this.IsRating = GlobalBalanceData.Instance.IsStatRating(this._statType);
			this.RatingConstant = GlobalBalanceData.Instance.GetStatRatingConstant(this._statType);
			this.RatingMultiplier = GlobalBalanceData.Instance.GetStatRatingMultiplier(this._statType);
		}
	}

	// Token: 0x060045E8 RID: 17896 RVA: 0x00168680 File Offset: 0x00166880
	public void AddModifier(StatModifier modifier)
	{
		this._modifiers.Add(modifier);
		this.PerformCallback();
	}

	// Token: 0x060045E9 RID: 17897 RVA: 0x00168694 File Offset: 0x00166894
	public void RemoveModifier(StatModifier modifier)
	{
		if (!GameUtils.FastRemove<StatModifier>(this._modifiers, modifier))
		{
			Debug.LogError(string.Concat(new object[]
			{
				"Failed to remove modifier: ",
				modifier,
				" from stat: ",
				modifier.AffectedStat
			}));
		}
		else
		{
			this.PerformCallback();
		}
	}

	// Token: 0x060045EA RID: 17898 RVA: 0x001686F0 File Offset: 0x001668F0
	public void ClearModifiers()
	{
		this._modifiers.Clear();
		this.PerformCallback();
	}

	// Token: 0x060045EB RID: 17899 RVA: 0x00168704 File Offset: 0x00166904
	public float GetRatingValue(int level)
	{
		if (!this.IsRating)
		{
			return 0f;
		}
		return Stat.CalculateRatingValue(this.Value, this.RatingConstant, this.RatingMultiplier, level);
	}

	// Token: 0x060045EC RID: 17900 RVA: 0x0016873C File Offset: 0x0016693C
	public static float CalculateRatingValue(float value, float constant, float multiplier, int level)
	{
		return value / (value + constant * (float)level) * multiplier;
	}

	// Token: 0x060045ED RID: 17901 RVA: 0x00168748 File Offset: 0x00166948
	protected virtual float GetBaseValue()
	{
		return this._baseValue;
	}

	// Token: 0x060045EE RID: 17902 RVA: 0x00168750 File Offset: 0x00166950
	protected virtual void SetBaseValue(float value)
	{
		this._baseValue = value;
	}

	// Token: 0x060045EF RID: 17903 RVA: 0x0016875C File Offset: 0x0016695C
	private float CalculateValue()
	{
		return this.CalculateValueFromBase(this.BaseValue);
	}

	// Token: 0x060045F0 RID: 17904 RVA: 0x0016876C File Offset: 0x0016696C
	protected float CalculateValueFromBase(float baseVal)
	{
		float num = baseVal;
		float num2 = 1f;
		float? num3 = null;
		for (int i = 0; i < this._modifiers.Count; i++)
		{
			switch (this._modifiers[i].CombinationType)
			{
			case StatModifier.eCombinationType.Add:
				num += this._modifiers[i].Value;
				break;
			case StatModifier.eCombinationType.PlusPercent:
				num2 += this._modifiers[i].Value;
				break;
			case StatModifier.eCombinationType.ForceSet:
				num3 = new float?(this._modifiers[i].Value);
				break;
			case StatModifier.eCombinationType.Rating:
				num2 += this._modifiers[i].GetRatingValue(this.CharacterLevel);
				break;
			}
		}
		if (num3 == null)
		{
			num2 = Mathf.Max(0f, num2);
			return num * num2;
		}
		return num3.Value;
	}

	// Token: 0x060045F1 RID: 17905 RVA: 0x0016886C File Offset: 0x00166A6C
	protected void PerformCallback()
	{
		if (this.onStatModified != null)
		{
			this.onStatModified();
		}
	}

	// Token: 0x060045F2 RID: 17906 RVA: 0x00168884 File Offset: 0x00166A84
	public virtual string ParameterToString()
	{
		return this.ParameterToString(this.StatType);
	}

	// Token: 0x060045F3 RID: 17907 RVA: 0x00168894 File Offset: 0x00166A94
	public string ParameterToString(eStatType statType)
	{
		StatAttribute statAttribute = StatsComponent.GetStatAttribute(statType);
		if (this.MetaStatParameter == null)
		{
			return string.Empty;
		}
		if (statAttribute.ParameterType == typeof(AbilityModel))
		{
			AbilityModel model = AbilityCatalog.Instance.GetModel((int)this.MetaStatParameter);
			if (model != null)
			{
				return GlobalStringData.GetLocalizedString(model.displayName, true);
			}
		}
		else
		{
			if (statAttribute.ParameterType == typeof(eElement))
			{
				return ((eElement)((int)this.MetaStatParameter)).GetLocalizedStringForElement();
			}
			if (statAttribute.ParameterType == typeof(SpiritModel.eType))
			{
				return GlobalStringData.GetLocalizedString(SpiritModel.GetSpiritTypeString((SpiritModel.eType)((int)this.MetaStatParameter)), true);
			}
			if (statAttribute.ParameterType == typeof(eFaction))
			{
				return ((eFaction)((int)this.MetaStatParameter)).ToServerString();
			}
			if (statAttribute.ParameterType == typeof(SpiritModel.eBackground))
			{
				return ((SpiritModel.eBackground)((int)this.MetaStatParameter)).ToString();
			}
		}
		return string.Empty;
	}

	// Token: 0x060045F4 RID: 17908 RVA: 0x001689AC File Offset: 0x00166BAC
	public bool HasNonZeroModifiers()
	{
		foreach (StatModifier statModifier in this.Modifiers)
		{
			if (statModifier.Value > 0f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04004B0E RID: 19214
	private List<StatModifier> _modifiers;

	// Token: 0x04004B0F RID: 19215
	private float _baseValue;

	// Token: 0x04004B10 RID: 19216
	private eStatType _statType;
}
