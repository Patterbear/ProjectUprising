using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x020004E4 RID: 1252
[Serializable]
public abstract class EffectModel : ScriptableObject
{
	// Token: 0x170005D9 RID: 1497
	// (get) Token: 0x06002951 RID: 10577 RVA: 0x000F2C40 File Offset: 0x000F0E40
	// (set) Token: 0x06002952 RID: 10578 RVA: 0x000F2C60 File Offset: 0x000F0E60
	public EffectModel CurrentEditedEffect
	{
		get
		{
			if (this._currentEditedEffect == null)
			{
				return null;
			}
			return this._currentEditedEffect.Target as EffectModel;
		}
		set
		{
			this._currentEditedEffect = new WeakReference(value);
		}
	}

	// Token: 0x170005DA RID: 1498
	// (get) Token: 0x06002953 RID: 10579 RVA: 0x000F2C70 File Offset: 0x000F0E70
	// (set) Token: 0x06002954 RID: 10580 RVA: 0x000F2C78 File Offset: 0x000F0E78
	public int? ChangeToType
	{
		get
		{
			return this._changeToType;
		}
		set
		{
			this._changeToType = value;
		}
	}

	// Token: 0x170005DB RID: 1499
	// (get) Token: 0x06002955 RID: 10581 RVA: 0x000F2C84 File Offset: 0x000F0E84
	public float Duration
	{
		get
		{
			return this.duration;
		}
	}

	// Token: 0x170005DC RID: 1500
	// (get) Token: 0x06002956 RID: 10582 RVA: 0x000F2C8C File Offset: 0x000F0E8C
	public virtual bool UseDurationFormula
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170005DD RID: 1501
	// (get) Token: 0x06002957 RID: 10583 RVA: 0x000F2C90 File Offset: 0x000F0E90
	public bool HasBeenPreloaded
	{
		get
		{
			return this._hasBeenPreloaded;
		}
	}

	// Token: 0x06002958 RID: 10584 RVA: 0x000F2C98 File Offset: 0x000F0E98
	public static EffectModelAttribute GetEffectModelAttribute(Type t)
	{
		return (EffectModelAttribute)GameUtils.GetAttributeOfType(t.GetCustomAttributes(true), typeof(EffectModelAttribute));
	}

	// Token: 0x06002959 RID: 10585 RVA: 0x000F2CB8 File Offset: 0x000F0EB8
	public Type GetReceiverComponentType()
	{
		if (this._effectReceiverType == null)
		{
			EffectModelAttribute effectModelAttribute = (EffectModelAttribute)GameUtils.GetFirstElement(base.GetType().GetCustomAttributes(typeof(EffectModelAttribute), true));
			if (effectModelAttribute == null)
			{
				throw new InvalidOperationException("Cannot have an EffectModel without the EffectModelAttribute");
			}
			this._effectReceiverType = effectModelAttribute.ReceiverType;
		}
		return this._effectReceiverType;
	}

	// Token: 0x0600295A RID: 10586 RVA: 0x000F2D14 File Offset: 0x000F0F14
	public Type GetEffectType()
	{
		if (this._effectType == null)
		{
			EffectModelAttribute effectModelAttribute = (EffectModelAttribute)GameUtils.GetAttributeOfType(base.GetType().GetCustomAttributes(true), typeof(EffectModelAttribute));
			if (effectModelAttribute == null)
			{
				throw new InvalidOperationException("Cannot have an EffectModel without the EffectModelAttribute");
			}
			this._effectType = effectModelAttribute.EffectType;
		}
		return this._effectType;
	}

	// Token: 0x0600295B RID: 10587 RVA: 0x000F2D70 File Offset: 0x000F0F70
	public List<EffectModel> GetSubEffects()
	{
		List<EffectModel> list = new List<EffectModel>();
		foreach (FieldInfo fieldInfo in base.GetType().GetFields())
		{
			ParameterAttribute parameterAttribute = (ParameterAttribute)GameUtils.GetAttributeOfType(fieldInfo.GetCustomAttributes(true), typeof(ParameterAttribute));
			if (parameterAttribute != null)
			{
				if (fieldInfo.FieldType == typeof(EffectModel))
				{
					list.Add((EffectModel)fieldInfo.GetValue(this));
				}
				if (fieldInfo.FieldType == typeof(List<EffectModel>))
				{
					List<EffectModel> list2 = (List<EffectModel>)fieldInfo.GetValue(this);
					if (list2 != null)
					{
						foreach (EffectModel item in list2)
						{
							list.Add(item);
						}
					}
				}
			}
		}
		if (this.hasEndEffect && this.endEffect != null)
		{
			list.Add(this.endEffect);
		}
		if (this.hasSiblingEffect && this.siblingEffect != null)
		{
			list.Add(this.siblingEffect);
		}
		return list;
	}

	// Token: 0x0600295C RID: 10588 RVA: 0x000F2EC8 File Offset: 0x000F10C8
	public List<EffectModel> GetAllChildEffects()
	{
		List<EffectModel> list = new List<EffectModel>();
		this.RecursiveAddAllChildEffects(list);
		return list;
	}

	// Token: 0x0600295D RID: 10589 RVA: 0x000F2EE4 File Offset: 0x000F10E4
	public Effect CreateEffect(GameObject owner, EffectContext context)
	{
		Type effectType = this.GetEffectType();
		Effect effect = (Effect)CodeObjectManager.GetEffectManager(effectType).GetNext();
		effect.Initialize(owner, this, context);
		context.RetainReference();
		return effect;
	}

	// Token: 0x0600295E RID: 10590 RVA: 0x000F2F1C File Offset: 0x000F111C
	public void OnEnable()
	{
		if (this.targetType == null)
		{
			this.targetType = new EffectTargetType();
		}
		this.SetRequiredParameterValues();
	}

	// Token: 0x0600295F RID: 10591 RVA: 0x000F2F3C File Offset: 0x000F113C
	public Effect CreateAndCast(GameObject owner, GameObject target, EffectContext context)
	{
		if (this.targetType.IsValidTarget(owner, target))
		{
			Effect effect = this.CreateEffect(owner, context);
			if (effect != null)
			{
				effect.Cast(target);
			}
			return effect;
		}
		return null;
	}

	// Token: 0x06002960 RID: 10592 RVA: 0x000F2F74 File Offset: 0x000F1174
	public Effect CreateAndCast(GameObject owner, Vector3 targetPosition, EffectContext context)
	{
		Effect effect = this.CreateEffect(owner, context);
		effect.Cast(targetPosition);
		return effect;
	}

	// Token: 0x06002961 RID: 10593 RVA: 0x000F2F94 File Offset: 0x000F1194
	public virtual string[] GetIgnoredParameters()
	{
		return new string[0];
	}

	// Token: 0x06002962 RID: 10594 RVA: 0x000F2F9C File Offset: 0x000F119C
	public virtual void SetRequiredParameterValues()
	{
	}

	// Token: 0x06002963 RID: 10595 RVA: 0x000F2FA0 File Offset: 0x000F11A0
	public virtual void Preload()
	{
		this.SetRequiredParameterValues();
		IEnumerable<EffectModel> subEffects = this.GetSubEffects();
		foreach (EffectModel effectModel in subEffects)
		{
			if (!(effectModel == null))
			{
				effectModel.Preload();
			}
		}
		this._hasBeenPreloaded = true;
	}

	// Token: 0x06002964 RID: 10596 RVA: 0x000F3024 File Offset: 0x000F1224
	public EffectModel DeepCopy()
	{
		EffectModel effectModel = (EffectModel)ScriptableObject.CreateInstance(base.GetType());
		foreach (FieldInfo fieldInfo in base.GetType().GetFields())
		{
			if (fieldInfo.FieldType == typeof(EffectModel))
			{
				EffectModel effectModel2 = fieldInfo.GetValue(this) as EffectModel;
				if (!(effectModel2 == null))
				{
					fieldInfo.SetValue(effectModel, effectModel2.DeepCopy());
				}
			}
			else if (fieldInfo.FieldType == typeof(List<EffectModel>))
			{
				List<EffectModel> list = new List<EffectModel>();
				List<EffectModel> list2 = fieldInfo.GetValue(this) as List<EffectModel>;
				foreach (EffectModel effectModel3 in list2)
				{
					if (!(effectModel3 == null))
					{
						list.Add(effectModel3.DeepCopy());
					}
				}
				fieldInfo.SetValue(effectModel, list);
			}
			else if (fieldInfo.FieldType == typeof(LinkedEffectValueModel))
			{
				LinkedEffectValueModel linkedEffectValueModel = fieldInfo.GetValue(this) as LinkedEffectValueModel;
				fieldInfo.SetValue(effectModel, new LinkedEffectValueModel((linkedEffectValueModel == null) ? string.Empty : linkedEffectValueModel.Formula));
			}
			else if (fieldInfo.FieldType == typeof(StatModifierModel))
			{
				fieldInfo.SetValue(effectModel, (fieldInfo.GetValue(this) as StatModifierModel).DeepCopy());
			}
			else
			{
				fieldInfo.SetValue(effectModel, fieldInfo.GetValue(this));
			}
		}
		return effectModel;
	}

	// Token: 0x06002965 RID: 10597 RVA: 0x000F31E4 File Offset: 0x000F13E4
	private void RecursiveAddAllChildEffects(List<EffectModel> list)
	{
		foreach (EffectModel effectModel in this.GetSubEffects())
		{
			if (!(effectModel == null))
			{
				list.Add(effectModel);
				effectModel.RecursiveAddAllChildEffects(list);
			}
		}
	}

	// Token: 0x040032E7 RID: 13031
	public EffectTargetType targetType;

	// Token: 0x040032E8 RID: 13032
	public float duration;

	// Token: 0x040032E9 RID: 13033
	public LinkedEffectValueModel durationFormula;

	// Token: 0x040032EA RID: 13034
	public eEffectEvent endEvents;

	// Token: 0x040032EB RID: 13035
	public int endEventAnimIndex;

	// Token: 0x040032EC RID: 13036
	public EffectModel.eOwner owner;

	// Token: 0x040032ED RID: 13037
	public bool isExpanded = true;

	// Token: 0x040032EE RID: 13038
	public bool isUnique;

	// Token: 0x040032EF RID: 13039
	public string uniqueName;

	// Token: 0x040032F0 RID: 13040
	public string comment = "Comment";

	// Token: 0x040032F1 RID: 13041
	private Type _effectType;

	// Token: 0x040032F2 RID: 13042
	private Type _effectReceiverType;

	// Token: 0x040032F3 RID: 13043
	private WeakReference _currentEditedEffect;

	// Token: 0x040032F4 RID: 13044
	private int? _changeToType;

	// Token: 0x040032F5 RID: 13045
	private bool _hasBeenPreloaded;

	// Token: 0x040032F6 RID: 13046
	public bool hasEndEffect;

	// Token: 0x040032F7 RID: 13047
	public EffectModel endEffect;

	// Token: 0x040032F8 RID: 13048
	public bool hasSiblingEffect;

	// Token: 0x040032F9 RID: 13049
	public EffectModel siblingEffect;

	// Token: 0x020004E5 RID: 1253
	public enum eOwner
	{
		// Token: 0x040032FB RID: 13051
		Target,
		// Token: 0x040032FC RID: 13052
		Source,
		// Token: 0x040032FD RID: 13053
		Global
	}
}
