using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002BD RID: 701
public class ConditionComponent : BaseComponent, IEffectReceiverComponent
{
	// Token: 0x14000027 RID: 39
	// (add) Token: 0x06001734 RID: 5940 RVA: 0x000A47C0 File Offset: 0x000A29C0
	// (remove) Token: 0x06001735 RID: 5941 RVA: 0x000A47DC File Offset: 0x000A29DC
	public event ConditionComponent.OnImmuneCondition onImmuneCondition;

	// Token: 0x14000028 RID: 40
	// (add) Token: 0x06001736 RID: 5942 RVA: 0x000A47F8 File Offset: 0x000A29F8
	// (remove) Token: 0x06001737 RID: 5943 RVA: 0x000A4814 File Offset: 0x000A2A14
	public event ConditionComponent.OnImmuneDoT onImmuneDoT;

	// Token: 0x14000029 RID: 41
	// (add) Token: 0x06001738 RID: 5944 RVA: 0x000A4830 File Offset: 0x000A2A30
	// (remove) Token: 0x06001739 RID: 5945 RVA: 0x000A484C File Offset: 0x000A2A4C
	public event ConditionComponent.OnImmuneBuff onImmuneBuff;

	// Token: 0x1400002A RID: 42
	// (add) Token: 0x0600173A RID: 5946 RVA: 0x000A4868 File Offset: 0x000A2A68
	// (remove) Token: 0x0600173B RID: 5947 RVA: 0x000A4884 File Offset: 0x000A2A84
	public event ConditionComponent.OnImmuneShove onImmuneShove;

	// Token: 0x1400002B RID: 43
	// (add) Token: 0x0600173C RID: 5948 RVA: 0x000A48A0 File Offset: 0x000A2AA0
	// (remove) Token: 0x0600173D RID: 5949 RVA: 0x000A48BC File Offset: 0x000A2ABC
	public event ConditionComponent.OnImmunePull onImmunePull;

	// Token: 0x1400002C RID: 44
	// (add) Token: 0x0600173E RID: 5950 RVA: 0x000A48D8 File Offset: 0x000A2AD8
	// (remove) Token: 0x0600173F RID: 5951 RVA: 0x000A48F4 File Offset: 0x000A2AF4
	public event ConditionComponent.OnConditionApplied onConditionApplied;

	// Token: 0x1400002D RID: 45
	// (add) Token: 0x06001740 RID: 5952 RVA: 0x000A4910 File Offset: 0x000A2B10
	// (remove) Token: 0x06001741 RID: 5953 RVA: 0x000A492C File Offset: 0x000A2B2C
	public event ConditionComponent.OnConditionRemoved onConditionRemoved;

	// Token: 0x17000339 RID: 825
	// (get) Token: 0x06001742 RID: 5954 RVA: 0x000A4948 File Offset: 0x000A2B48
	public bool CanUseCombat
	{
		get
		{
			return this._canUseCombat;
		}
	}

	// Token: 0x1700033A RID: 826
	// (get) Token: 0x06001743 RID: 5955 RVA: 0x000A4950 File Offset: 0x000A2B50
	public bool CanUseAbilities
	{
		get
		{
			return this._canUseAbilities;
		}
	}

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x06001744 RID: 5956 RVA: 0x000A4958 File Offset: 0x000A2B58
	public bool CanMove
	{
		get
		{
			return this._canMove;
		}
	}

	// Token: 0x1700033C RID: 828
	// (get) Token: 0x06001745 RID: 5957 RVA: 0x000A4960 File Offset: 0x000A2B60
	public bool IsStunned
	{
		get
		{
			return this._isStunned;
		}
	}

	// Token: 0x1700033D RID: 829
	// (get) Token: 0x06001746 RID: 5958 RVA: 0x000A4968 File Offset: 0x000A2B68
	public bool IsRooted
	{
		get
		{
			return this._isRooted;
		}
	}

	// Token: 0x1700033E RID: 830
	// (get) Token: 0x06001747 RID: 5959 RVA: 0x000A4970 File Offset: 0x000A2B70
	public bool IsAfraid
	{
		get
		{
			return this._isAfraid;
		}
	}

	// Token: 0x1700033F RID: 831
	// (get) Token: 0x06001748 RID: 5960 RVA: 0x000A4978 File Offset: 0x000A2B78
	public bool IsSilenced
	{
		get
		{
			return this._isSilenced;
		}
	}

	// Token: 0x17000340 RID: 832
	// (get) Token: 0x06001749 RID: 5961 RVA: 0x000A4980 File Offset: 0x000A2B80
	public bool IsImmune
	{
		get
		{
			return this._isImmune;
		}
	}

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x0600174A RID: 5962 RVA: 0x000A4988 File Offset: 0x000A2B88
	public bool IsInterrupted
	{
		get
		{
			return this._isInterrupted;
		}
	}

	// Token: 0x17000342 RID: 834
	// (get) Token: 0x0600174B RID: 5963 RVA: 0x000A4990 File Offset: 0x000A2B90
	public bool IsFrozen
	{
		get
		{
			return this._isFrozen;
		}
	}

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x0600174C RID: 5964 RVA: 0x000A4998 File Offset: 0x000A2B98
	public bool IsStealthy
	{
		get
		{
			return this._isStealthy;
		}
	}

	// Token: 0x17000344 RID: 836
	// (get) Token: 0x0600174D RID: 5965 RVA: 0x000A49A0 File Offset: 0x000A2BA0
	public bool IsTaunted
	{
		get
		{
			return this._isTaunted;
		}
	}

	// Token: 0x17000345 RID: 837
	// (get) Token: 0x0600174E RID: 5966 RVA: 0x000A49A8 File Offset: 0x000A2BA8
	public GameObject TauntingGameObject
	{
		get
		{
			return this._tauntingGameObject;
		}
	}

	// Token: 0x0600174F RID: 5967 RVA: 0x000A49B0 File Offset: 0x000A2BB0
	private void Awake()
	{
		this._characterComponent = base.GetComponent<CharacterComponent>();
		this._statsComponent = base.GetComponent<StatsComponent>();
		this._effectReceiver = new EffectReceiver(base.gameObject);
		this._controller = base.GetComponent<Controller>();
	}

	// Token: 0x06001750 RID: 5968 RVA: 0x000A49F4 File Offset: 0x000A2BF4
	private void OnDestroy()
	{
		this.Clear();
	}

	// Token: 0x06001751 RID: 5969 RVA: 0x000A49FC File Offset: 0x000A2BFC
	private void OnEnable()
	{
		CharacterComponent component = base.GetComponent<CharacterComponent>();
		if (this._statsComponent != null)
		{
			this._buffs = new Dictionary<BuffCondition.eBuffType, BuffCondition>();
			foreach (object obj in Enum.GetValues(typeof(BuffCondition.eBuffType)))
			{
				BuffCondition.eBuffType eBuffType = (BuffCondition.eBuffType)((int)obj);
				this._buffs.Add(eBuffType, new BuffCondition(base.transform, eBuffType, this._statsComponent, component));
			}
			this._dots = new Dictionary<EffectDoT.eType, DoTCondition>();
			foreach (object obj2 in Enum.GetValues(typeof(EffectDoT.eType)))
			{
				EffectDoT.eType eType = (EffectDoT.eType)((int)obj2);
				this._dots.Add(eType, new DoTCondition(base.transform, eType, component));
			}
		}
	}

	// Token: 0x06001752 RID: 5970 RVA: 0x000A4B40 File Offset: 0x000A2D40
	public void ApplyCondition(EffectCondition condition)
	{
		this.UpdateFlags();
		if (this.onConditionApplied != null)
		{
			this.onConditionApplied(condition.Condition);
		}
	}

	// Token: 0x06001753 RID: 5971 RVA: 0x000A4B70 File Offset: 0x000A2D70
	public void RemoveCondition(EffectCondition condition)
	{
		this.UpdateFlags();
		if (this.onConditionRemoved != null)
		{
			this.onConditionRemoved(condition.Condition);
		}
	}

	// Token: 0x06001754 RID: 5972 RVA: 0x000A4BA0 File Offset: 0x000A2DA0
	public bool IsAlreadyEffectedByCondition(EffectCondition condition)
	{
		List<Effect> effects = this._effectReceiver.Effects;
		for (int i = 0; i < effects.Count; i++)
		{
			EffectCondition effectCondition = effects[i] as EffectCondition;
			if (effectCondition != null && !effectCondition.IsFinished && effectCondition != condition && effectCondition.Condition == condition.Condition)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001755 RID: 5973 RVA: 0x000A4C0C File Offset: 0x000A2E0C
	public List<ConditionComponent.eCondition> GetConditionImmunities()
	{
		if (this._characterModel != null)
		{
			List<ConditionComponent.eCondition> list = new List<ConditionComponent.eCondition>(this._characterModel.conditionImmunities);
			list.AddRange(this._tempConditionImmunities);
			return list;
		}
		return null;
	}

	// Token: 0x06001756 RID: 5974 RVA: 0x000A4C4C File Offset: 0x000A2E4C
	public void AddTempConditionSuppression(ConditionComponent.eCondition suppression)
	{
		this._tempConditionSuppression.Add(suppression);
	}

	// Token: 0x06001757 RID: 5975 RVA: 0x000A4C5C File Offset: 0x000A2E5C
	public void RemoveTempConditionSuppression(ConditionComponent.eCondition suppression)
	{
		this._tempConditionSuppression.Remove(suppression);
	}

	// Token: 0x06001758 RID: 5976 RVA: 0x000A4C6C File Offset: 0x000A2E6C
	public bool IsSuppressed(ConditionComponent.eCondition suppression)
	{
		return this._tempConditionSuppression.IndexOf(suppression) != -1;
	}

	// Token: 0x06001759 RID: 5977 RVA: 0x000A4C80 File Offset: 0x000A2E80
	public void AddTempConditionImmunity(ConditionComponent.eCondition immunity)
	{
		this._tempConditionImmunities.Add(immunity);
		List<Effect> effects = this._effectReceiver.Effects;
		for (int i = effects.Count - 1; i >= 0; i--)
		{
			Effect effect = effects[i];
			if (effect is EffectCondition && !effect.IsFinished)
			{
				EffectCondition effectCondition = effect as EffectCondition;
				if (effectCondition.Condition == immunity)
				{
					effect.Remove();
				}
			}
		}
	}

	// Token: 0x0600175A RID: 5978 RVA: 0x000A4CF8 File Offset: 0x000A2EF8
	public void RemoveTempConditionImmunity(ConditionComponent.eCondition immunity)
	{
		this._tempConditionImmunities.Remove(immunity);
	}

	// Token: 0x0600175B RID: 5979 RVA: 0x000A4D08 File Offset: 0x000A2F08
	public void AddTempDoTSuppression(EffectDoT.eType suppression)
	{
		if (!this.IsSuppressed(suppression) && this._dots.ContainsKey(suppression))
		{
			this._dots[suppression].SuppressDoT();
		}
		this._tempDoTSuppression.Add(suppression);
		EffectDoT effectDoT = this.FindDot(base.gameObject, suppression, null);
		if (effectDoT != null)
		{
			effectDoT.SuppressDoT();
		}
	}

	// Token: 0x0600175C RID: 5980 RVA: 0x000A4D6C File Offset: 0x000A2F6C
	public void RemoveTempDoTSuppression(EffectDoT.eType suppression)
	{
		this._tempDoTSuppression.Remove(suppression);
		if (!this.IsSuppressed(suppression))
		{
			EffectDoT effectDoT = this.FindDot(base.gameObject, suppression, null);
			if (effectDoT != null)
			{
				effectDoT.StopDoTSuppression();
			}
			if (this._dots.ContainsKey(suppression))
			{
				this._dots[suppression].StopSuppression();
			}
		}
	}

	// Token: 0x0600175D RID: 5981 RVA: 0x000A4DD0 File Offset: 0x000A2FD0
	public bool IsSuppressed(EffectDoT.eType suppression)
	{
		return this._tempDoTSuppression.IndexOf(suppression) != -1;
	}

	// Token: 0x0600175E RID: 5982 RVA: 0x000A4DE4 File Offset: 0x000A2FE4
	public void AddTempDoTImmunity(EffectDoT.eType immunity)
	{
		this._tempDoTImmunities.Add(immunity);
		List<Effect> effects = this._effectReceiver.Effects;
		for (int i = effects.Count - 1; i >= 0; i--)
		{
			Effect effect = effects[i];
			if (effect is EffectDoT && !effect.IsFinished)
			{
				EffectDoT effectDoT = effect as EffectDoT;
				if (effectDoT.Type == immunity)
				{
					effect.Remove();
				}
			}
		}
	}

	// Token: 0x0600175F RID: 5983 RVA: 0x000A4E5C File Offset: 0x000A305C
	public void RemoveTempDoTImmunity(EffectDoT.eType immunity)
	{
		this._tempDoTImmunities.Remove(immunity);
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x000A4E6C File Offset: 0x000A306C
	public List<EffectDoT.eType> GetDoTImmunities()
	{
		if (this._characterModel != null)
		{
			List<EffectDoT.eType> list = new List<EffectDoT.eType>(this._characterModel.dotImmunities);
			list.AddRange(this._tempDoTImmunities);
			return list;
		}
		return null;
	}

	// Token: 0x06001761 RID: 5985 RVA: 0x000A4EAC File Offset: 0x000A30AC
	public void AddTempBuffSuppression(EffectBuff.eEditorBuffType suppression)
	{
		if (!this.IsSuppressed(suppression))
		{
			int num = 0;
			BuffCondition.eBuffType key = EffectBuff.ToConditionBuffType(suppression, ref num);
			if (this._buffs.ContainsKey(key))
			{
				this._buffs[key].SuppressBuff();
			}
		}
		this._tempBuffSuppression.Add(suppression);
		this.UpdateBuffsList();
	}

	// Token: 0x06001762 RID: 5986 RVA: 0x000A4F04 File Offset: 0x000A3104
	public void RemoveTempBuffSuppression(EffectBuff.eEditorBuffType suppression)
	{
		this._tempBuffSuppression.Remove(suppression);
		if (!this.IsSuppressed(suppression))
		{
			int num = 0;
			BuffCondition.eBuffType key = EffectBuff.ToConditionBuffType(suppression, ref num);
			if (this._buffs.ContainsKey(key))
			{
				this._buffs[key].StopBuffSuppression();
			}
		}
		this.UpdateBuffsList();
	}

	// Token: 0x06001763 RID: 5987 RVA: 0x000A4F60 File Offset: 0x000A3160
	public bool IsSuppressed(EffectBuff.eEditorBuffType suppression)
	{
		return this._tempBuffSuppression.IndexOf(suppression) != -1;
	}

	// Token: 0x06001764 RID: 5988 RVA: 0x000A4F74 File Offset: 0x000A3174
	public void AddTempBuffImmunity(EffectBuff.eEditorBuffType immunity)
	{
		this._tempBuffImmunities.Add(immunity);
		List<Effect> effects = this._effectReceiver.Effects;
		for (int i = effects.Count - 1; i >= 0; i--)
		{
			Effect effect = effects[i];
			if (effect is EffectBuff && !effect.IsFinished)
			{
				EffectBuff effectBuff = effect as EffectBuff;
				if (effectBuff.editorBuffType == immunity)
				{
					effect.Remove();
				}
			}
		}
	}

	// Token: 0x06001765 RID: 5989 RVA: 0x000A4FEC File Offset: 0x000A31EC
	public void RemoveTempBuffImmunity(EffectBuff.eEditorBuffType immunity)
	{
		this._tempBuffImmunities.Remove(immunity);
	}

	// Token: 0x06001766 RID: 5990 RVA: 0x000A4FFC File Offset: 0x000A31FC
	public List<EffectBuff.eEditorBuffType> GetBuffImmunities()
	{
		return this._tempBuffImmunities;
	}

	// Token: 0x06001767 RID: 5991 RVA: 0x000A5004 File Offset: 0x000A3204
	public void Initialize(CharacterModel model, Animator a)
	{
		this._characterModel = model;
		this._animator = a;
		this._rootLayerIndex = -1;
		if (null != this._animator)
		{
			for (int i = 0; i < this._animator.layerCount; i++)
			{
				if (ConditionComponent.sRootLayerName.Equals(this._animator.GetLayerName(i)))
				{
					this._rootLayerIndex = i;
					break;
				}
			}
		}
	}

	// Token: 0x06001768 RID: 5992 RVA: 0x000A507C File Offset: 0x000A327C
	private void Update()
	{
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Update();
		}
		this.UpdateBuffsDisplay();
	}

	// Token: 0x06001769 RID: 5993 RVA: 0x000A509C File Offset: 0x000A329C
	private void LateUpdate()
	{
		this.UpdateFlags();
		this.UpdateVFX();
	}

	// Token: 0x0600176A RID: 5994 RVA: 0x000A50AC File Offset: 0x000A32AC
	private void UpdateFlags()
	{
		this._canMove = true;
		this._canUseAbilities = true;
		this._canUseCombat = true;
		bool isFrozen = this._isFrozen;
		this._isStunned = false;
		this._isRooted = false;
		this._isAfraid = false;
		this._isSilenced = false;
		this._isImmune = false;
		this._isInterrupted = false;
		this._isFrozen = false;
		this._isStealthy = false;
		this._isTaunted = false;
		this._tauntingGameObject = null;
		List<Effect> effects = this._effectReceiver.Effects;
		for (int i = 0; i < effects.Count; i++)
		{
			Effect effect = effects[i];
			if (effect is EffectCondition && !effect.IsFinished)
			{
				EffectCondition effectCondition = effect as EffectCondition;
				if (!this.IsSuppressed(effectCondition.Condition))
				{
					switch (effectCondition.Condition)
					{
					case ConditionComponent.eCondition.Stun:
						this._canMove = false;
						this._canUseCombat = false;
						this._canUseAbilities = false;
						this._isStunned = true;
						break;
					case ConditionComponent.eCondition.Root:
						this._canMove = false;
						this._isRooted = true;
						break;
					case ConditionComponent.eCondition.Fear:
						this._canUseCombat = false;
						this._canUseAbilities = false;
						this._isAfraid = true;
						break;
					case ConditionComponent.eCondition.Silence:
						this._canUseAbilities = false;
						this._isSilenced = true;
						break;
					case ConditionComponent.eCondition.Immune:
						this._isImmune = true;
						break;
					case ConditionComponent.eCondition.Interrupt:
						this._isInterrupted = true;
						this._canUseCombat = false;
						this._canUseAbilities = false;
						break;
					case ConditionComponent.eCondition.Frozen:
						this._isFrozen = true;
						this._canMove = false;
						this._canUseCombat = false;
						this._canUseAbilities = false;
						break;
					case ConditionComponent.eCondition.Stealthy:
						this._isStealthy = true;
						break;
					case ConditionComponent.eCondition.Taunted:
						this._isTaunted = true;
						this._tauntingGameObject = effectCondition.Context.Source;
						break;
					}
				}
			}
		}
		if (this._animator != null)
		{
			if (isFrozen && !this._isFrozen)
			{
				this._animator.enabled = true;
			}
			else if (!isFrozen && this._isFrozen)
			{
				this._animator.enabled = false;
			}
		}
	}

	// Token: 0x0600176B RID: 5995 RVA: 0x000A52D8 File Offset: 0x000A34D8
	private void UpdateVFX()
	{
		if (this.IsAfraid)
		{
			if (this._conditionVFX == null || this._currentVFXCondition != ConditionComponent.eCondition.Fear)
			{
				this.SwitchVFX(ConditionComponent.eCondition.Fear);
			}
		}
		else if (this.IsStunned)
		{
			if (this._conditionVFX == null || this._currentVFXCondition != ConditionComponent.eCondition.Stun)
			{
				this.SwitchVFX(ConditionComponent.eCondition.Stun);
			}
		}
		else if (this.IsRooted)
		{
			if (this._conditionVFX == null || this._currentVFXCondition != ConditionComponent.eCondition.Root)
			{
				this.SwitchVFX(ConditionComponent.eCondition.Root);
			}
		}
		else if (this.IsSilenced)
		{
			if (this._conditionVFX == null || this._currentVFXCondition != ConditionComponent.eCondition.Silence)
			{
				this.SwitchVFX(ConditionComponent.eCondition.Silence);
			}
		}
		else if (this.IsFrozen)
		{
			if (this._conditionVFX == null || this._currentVFXCondition != ConditionComponent.eCondition.Frozen)
			{
				this.SwitchVFX(ConditionComponent.eCondition.Frozen);
			}
		}
		else
		{
			this.RemoveVFX();
		}
		if (null != this._animator && this._rootLayerIndex != -1)
		{
			if (this._canMove && !this.IsStunned)
			{
				this._animator.SetLayerWeight(this._rootLayerIndex, 0f);
			}
			else
			{
				this._animator.SetLayerWeight(this._rootLayerIndex, 1f);
			}
		}
	}

	// Token: 0x0600176C RID: 5996 RVA: 0x000A5434 File Offset: 0x000A3634
	private void SwitchVFX(ConditionComponent.eCondition condition)
	{
		this._currentVFXCondition = condition;
		this.RemoveVFX();
		EffectModel vfxmodelForCondition = GlobalBuffData.Instance.GetVFXModelForCondition(condition);
		if (vfxmodelForCondition != null)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(base.gameObject, base.gameObject, null);
			this._conditionVFX = vfxmodelForCondition.CreateAndCast(base.gameObject, base.gameObject, effectContext);
		}
	}

	// Token: 0x0600176D RID: 5997 RVA: 0x000A5498 File Offset: 0x000A3698
	private void RemoveVFX()
	{
		if (this._conditionVFX != null)
		{
			this._conditionVFX.Remove();
			this._conditionVFX = null;
		}
	}

	// Token: 0x0600176E RID: 5998 RVA: 0x000A54B8 File Offset: 0x000A36B8
	public EffectReceiver GetEffectReceiver()
	{
		return this._effectReceiver;
	}

	// Token: 0x0600176F RID: 5999 RVA: 0x000A54C0 File Offset: 0x000A36C0
	public void Clear()
	{
		if (this._buffs != null)
		{
			foreach (KeyValuePair<BuffCondition.eBuffType, BuffCondition> keyValuePair in this._buffs)
			{
				keyValuePair.Value.Reset();
			}
			this._buffs.Clear();
		}
		if (this._effectReceiver != null)
		{
			this._effectReceiver.Clear();
			this.UpdateFlags();
		}
	}

	// Token: 0x06001770 RID: 6000 RVA: 0x000A5560 File Offset: 0x000A3760
	public bool HasBuffs()
	{
		return this._buffs != null && this._buffs.Count > 0;
	}

	// Token: 0x06001771 RID: 6001 RVA: 0x000A5580 File Offset: 0x000A3780
	public void StartBuff(EffectBuff buff)
	{
		if (this._characterComponent != null && this._characterComponent.State == eCharacterState.Death)
		{
			return;
		}
		this._buffs[buff.BuffType].StartBuff(buff);
		this.UpdateBuffsList();
	}

	// Token: 0x06001772 RID: 6002 RVA: 0x000A55D0 File Offset: 0x000A37D0
	public void StopBuff(EffectBuff buff)
	{
		if (this._buffs.ContainsKey(buff.BuffType))
		{
			this._buffs[buff.BuffType].StopBuff(buff);
		}
		this.UpdateBuffsList();
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x000A5610 File Offset: 0x000A3810
	public int GetStacksOfBuff(BuffCondition.eBuffType type)
	{
		return this._buffs[type].EffectiveStacks;
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x000A5624 File Offset: 0x000A3824
	public void UpdateDoTStacks(EffectDoT.eType type)
	{
		this._dots[type].SetStacks(this.GetDoTStacksOfType(type));
	}

	// Token: 0x06001775 RID: 6005 RVA: 0x000A5640 File Offset: 0x000A3840
	public EffectDoT FindDot(GameObject owner, EffectDoT.eType type, EffectDoT ignore = null)
	{
		foreach (Effect effect in this._effectReceiver.Effects)
		{
			if (effect != ignore)
			{
				if (effect is EffectDoT && effect.Owner == owner)
				{
					EffectDoT effectDoT = effect as EffectDoT;
					if (effectDoT.Type == type)
					{
						return effectDoT;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x000A56EC File Offset: 0x000A38EC
	public int GetDoTStacksOfType(EffectDoT.eType type)
	{
		int num = 0;
		foreach (Effect effect in this._effectReceiver.Effects)
		{
			if (effect is EffectDoT)
			{
				EffectDoT effectDoT = effect as EffectDoT;
				if (effectDoT.Type == type && effectDoT.IsDoTActive)
				{
					num = Math.Max(num, effectDoT.Stacks);
				}
			}
		}
		return num;
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x000A578C File Offset: 0x000A398C
	public void ShowImmunityText(EffectBuff.eEditorBuffType buffType)
	{
		if (this.onImmuneBuff != null)
		{
			this.onImmuneBuff(new EffectBuff.eEditorBuffType?(buffType));
		}
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x000A57AC File Offset: 0x000A39AC
	public void ShowImmunityText(ConditionComponent.eCondition? conditon)
	{
		if (this.onImmuneCondition != null)
		{
			this.onImmuneCondition(conditon);
		}
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x000A57C8 File Offset: 0x000A39C8
	public void ShowImmunityText(EffectDoT.eType? dotType)
	{
		if (this.onImmuneDoT != null)
		{
			this.onImmuneDoT(dotType);
		}
	}

	// Token: 0x0600177A RID: 6010 RVA: 0x000A57E4 File Offset: 0x000A39E4
	public void ShowShoveImmunityText()
	{
		if (this.onImmuneShove != null)
		{
			this.onImmuneShove();
		}
	}

	// Token: 0x0600177B RID: 6011 RVA: 0x000A57FC File Offset: 0x000A39FC
	public void ShowPullImmunityText()
	{
		if (this.onImmunePull != null)
		{
			this.onImmunePull();
		}
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x000A5814 File Offset: 0x000A3A14
	public bool HasBuffOfType(EffectBuff.eEditorBuffType type)
	{
		bool result = false;
		switch (type)
		{
		case EffectBuff.eEditorBuffType.Strengthen:
			result = (this.GetStacksOfBuff(BuffCondition.eBuffType.Damage) > 0);
			break;
		case EffectBuff.eEditorBuffType.Weaken:
			result = (this.GetStacksOfBuff(BuffCondition.eBuffType.Damage) < 0);
			break;
		case EffectBuff.eEditorBuffType.Haste:
			result = (this.GetStacksOfBuff(BuffCondition.eBuffType.Speed) > 0);
			break;
		case EffectBuff.eEditorBuffType.Slow:
			result = (this.GetStacksOfBuff(BuffCondition.eBuffType.Speed) < 0);
			break;
		case EffectBuff.eEditorBuffType.Armor:
			result = (this.GetStacksOfBuff(BuffCondition.eBuffType.Armor) > 0);
			break;
		case EffectBuff.eEditorBuffType.Imperil:
			result = (this.GetStacksOfBuff(BuffCondition.eBuffType.Armor) < 0);
			break;
		case EffectBuff.eEditorBuffType.Chilled:
			result = (this.GetStacksOfBuff(BuffCondition.eBuffType.Chilled) < 0);
			break;
		case EffectBuff.eEditorBuffType.Obscured:
			result = (this.GetStacksOfBuff(BuffCondition.eBuffType.Dodge) > 0);
			break;
		case EffectBuff.eEditorBuffType.Marked:
			result = (this.GetStacksOfBuff(BuffCondition.eBuffType.Dodge) < 0);
			break;
		}
		return result;
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x000A58E8 File Offset: 0x000A3AE8
	public bool HasConditionOfType(ConditionComponent.eCondition type)
	{
		bool result = false;
		switch (type)
		{
		case ConditionComponent.eCondition.Stun:
			result = this.IsStunned;
			break;
		case ConditionComponent.eCondition.Root:
			result = this.IsRooted;
			break;
		case ConditionComponent.eCondition.Fear:
			result = this.IsAfraid;
			break;
		case ConditionComponent.eCondition.Silence:
			result = this.IsSilenced;
			break;
		case ConditionComponent.eCondition.Immune:
			result = this.IsImmune;
			break;
		case ConditionComponent.eCondition.Interrupt:
			result = this.IsInterrupted;
			break;
		case ConditionComponent.eCondition.Frozen:
			result = this.IsFrozen;
			break;
		case ConditionComponent.eCondition.Stealthy:
			result = this.IsStealthy;
			break;
		case ConditionComponent.eCondition.Taunted:
			result = this.IsTaunted;
			break;
		}
		return result;
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x000A5998 File Offset: 0x000A3B98
	public bool HasDoTOfType(EffectDoT.eType type)
	{
		return this.GetDoTStacksOfType(type) > 0;
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x000A59A4 File Offset: 0x000A3BA4
	private void UpdateBuffsList()
	{
		this._activeBuffIcons = new List<KeyValuePair<GameObject, float>>();
		foreach (KeyValuePair<BuffCondition.eBuffType, BuffCondition> keyValuePair in this._buffs)
		{
			if (keyValuePair.Value.VfxIcon != null)
			{
				this._activeBuffIcons.Add(new KeyValuePair<GameObject, float>(keyValuePair.Value.VfxIcon, keyValuePair.Value.TimeBeforeLastStackExpires));
			}
		}
		this._activeBuffIcons.Sort((KeyValuePair<GameObject, float> a, KeyValuePair<GameObject, float> b) => a.Value.CompareTo(b.Value));
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x000A5A78 File Offset: 0x000A3C78
	private void UpdateBuffsDisplay()
	{
		if (Camera.main == null)
		{
			return;
		}
		Transform hudanchor = this._controller.GetHUDAnchor();
		float num = (float)((this._activeBuffIcons.Count - 1) * GlobalBuffData._instance.buffDisplaySpacing);
		for (int i = 0; i < this._activeBuffIcons.Count; i++)
		{
			if (!(this._activeBuffIcons[i].Key == null))
			{
				Vector3 b = new Vector3((float)(GlobalBuffData._instance.buffDisplaySpacing * i) - num / 2f, (float)GlobalBuffData._instance.buffDisplayHeightOffset, 0f);
				Vector3 position = Camera.main.WorldToScreenPoint(hudanchor.position) + b;
				Vector3 position2 = UICamera.mainCamera.ScreenToWorldPoint(position);
				position2.z = 0f;
				this._activeBuffIcons[i].Key.transform.position = position2;
			}
		}
	}

	// Token: 0x040012D7 RID: 4823
	private EffectReceiver _effectReceiver;

	// Token: 0x040012D8 RID: 4824
	private bool _canMove;

	// Token: 0x040012D9 RID: 4825
	private bool _canUseCombat;

	// Token: 0x040012DA RID: 4826
	private bool _canUseAbilities;

	// Token: 0x040012DB RID: 4827
	private bool _isStunned;

	// Token: 0x040012DC RID: 4828
	private bool _isRooted;

	// Token: 0x040012DD RID: 4829
	private bool _isAfraid;

	// Token: 0x040012DE RID: 4830
	private bool _isSilenced;

	// Token: 0x040012DF RID: 4831
	private bool _isImmune;

	// Token: 0x040012E0 RID: 4832
	private bool _isInterrupted;

	// Token: 0x040012E1 RID: 4833
	private bool _isFrozen;

	// Token: 0x040012E2 RID: 4834
	private bool _isStealthy;

	// Token: 0x040012E3 RID: 4835
	private bool _isTaunted;

	// Token: 0x040012E4 RID: 4836
	private Dictionary<BuffCondition.eBuffType, BuffCondition> _buffs;

	// Token: 0x040012E5 RID: 4837
	private List<KeyValuePair<GameObject, float>> _activeBuffIcons = new List<KeyValuePair<GameObject, float>>();

	// Token: 0x040012E6 RID: 4838
	private Dictionary<EffectDoT.eType, DoTCondition> _dots;

	// Token: 0x040012E7 RID: 4839
	private Effect _conditionVFX;

	// Token: 0x040012E8 RID: 4840
	private ConditionComponent.eCondition _currentVFXCondition;

	// Token: 0x040012E9 RID: 4841
	private Animator _animator;

	// Token: 0x040012EA RID: 4842
	private int _rootLayerIndex;

	// Token: 0x040012EB RID: 4843
	private static string sRootLayerName = "Root";

	// Token: 0x040012EC RID: 4844
	private CharacterModel _characterModel;

	// Token: 0x040012ED RID: 4845
	private CharacterComponent _characterComponent;

	// Token: 0x040012EE RID: 4846
	private StatsComponent _statsComponent;

	// Token: 0x040012EF RID: 4847
	private Controller _controller;

	// Token: 0x040012F0 RID: 4848
	private GameObject _tauntingGameObject;

	// Token: 0x040012F1 RID: 4849
	private List<ConditionComponent.eCondition> _tempConditionImmunities = new List<ConditionComponent.eCondition>();

	// Token: 0x040012F2 RID: 4850
	private List<EffectDoT.eType> _tempDoTImmunities = new List<EffectDoT.eType>();

	// Token: 0x040012F3 RID: 4851
	private List<EffectBuff.eEditorBuffType> _tempBuffImmunities = new List<EffectBuff.eEditorBuffType>();

	// Token: 0x040012F4 RID: 4852
	private List<ConditionComponent.eCondition> _tempConditionSuppression = new List<ConditionComponent.eCondition>();

	// Token: 0x040012F5 RID: 4853
	private List<EffectDoT.eType> _tempDoTSuppression = new List<EffectDoT.eType>();

	// Token: 0x040012F6 RID: 4854
	private List<EffectBuff.eEditorBuffType> _tempBuffSuppression = new List<EffectBuff.eEditorBuffType>();

	// Token: 0x020002BE RID: 702
	public enum eCondition
	{
		// Token: 0x04001300 RID: 4864
		Stun,
		// Token: 0x04001301 RID: 4865
		Root,
		// Token: 0x04001302 RID: 4866
		Fear,
		// Token: 0x04001303 RID: 4867
		Silence,
		// Token: 0x04001304 RID: 4868
		Immune,
		// Token: 0x04001305 RID: 4869
		Interrupt,
		// Token: 0x04001306 RID: 4870
		Frozen,
		// Token: 0x04001307 RID: 4871
		Stealthy,
		// Token: 0x04001308 RID: 4872
		Taunted
	}

	// Token: 0x02000B5B RID: 2907
	// (Invoke) Token: 0x060058A8 RID: 22696
	public delegate void OnImmuneCondition(ConditionComponent.eCondition? condition);

	// Token: 0x02000B5C RID: 2908
	// (Invoke) Token: 0x060058AC RID: 22700
	public delegate void OnImmuneDoT(EffectDoT.eType? dotType);

	// Token: 0x02000B5D RID: 2909
	// (Invoke) Token: 0x060058B0 RID: 22704
	public delegate void OnImmuneBuff(EffectBuff.eEditorBuffType? buff);

	// Token: 0x02000B5E RID: 2910
	// (Invoke) Token: 0x060058B4 RID: 22708
	public delegate void OnImmuneShove();

	// Token: 0x02000B5F RID: 2911
	// (Invoke) Token: 0x060058B8 RID: 22712
	public delegate void OnImmunePull();

	// Token: 0x02000B60 RID: 2912
	// (Invoke) Token: 0x060058BC RID: 22716
	public delegate void OnConditionApplied(ConditionComponent.eCondition condition);

	// Token: 0x02000B61 RID: 2913
	// (Invoke) Token: 0x060058C0 RID: 22720
	public delegate void OnConditionRemoved(ConditionComponent.eCondition condition);
}
