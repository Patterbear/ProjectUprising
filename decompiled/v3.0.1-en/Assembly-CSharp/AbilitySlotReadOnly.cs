using System;
using UnityEngine;

// Token: 0x0200073F RID: 1855
public class AbilitySlotReadOnly : MonoBehaviour, ITooltippable<AbilityModel>, ITooltippable
{
	// Token: 0x1700075B RID: 1883
	// (get) Token: 0x06003655 RID: 13909 RVA: 0x00131EEC File Offset: 0x001300EC
	AbilityModel ITooltippable<AbilityModel>.TooltipData
	{
		get
		{
			AbilityInstance equippedAbilityFromSlot = this._abilityComponent.GetEquippedAbilityFromSlot(this.slotType);
			return (equippedAbilityFromSlot != null) ? equippedAbilityFromSlot.Model : null;
		}
	}

	// Token: 0x06003656 RID: 13910 RVA: 0x00131F20 File Offset: 0x00130120
	public virtual void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x06003657 RID: 13911 RVA: 0x00131F24 File Offset: 0x00130124
	private void Start()
	{
		try
		{
			this._abilityComponent = PlayerManager.LocalPlayerController().AbilityComponent;
			this._abilityComponent.AbilitiesChangedEvent += this.OnAbilitiesChanged;
			this.OnAbilitiesChanged();
		}
		catch (Exception ex)
		{
			Debug.LogError("Could not load texture for " + this.slotType.ToString() + "   " + ex.Message);
		}
	}

	// Token: 0x06003658 RID: 13912 RVA: 0x00131FB0 File Offset: 0x001301B0
	private void OnDestroy()
	{
		if (this._abilityComponent != null)
		{
			this._abilityComponent.AbilitiesChangedEvent -= this.OnAbilitiesChanged;
		}
	}

	// Token: 0x06003659 RID: 13913 RVA: 0x00131FE8 File Offset: 0x001301E8
	public void SlotPressed()
	{
		if (this._abilityComponent.GetEquippedAbilityFromSlot(this.slotType) != null)
		{
			FusionAudio.PostEvent(this.pressedSoundEvent, true);
		}
	}

	// Token: 0x0600365A RID: 13914 RVA: 0x00132010 File Offset: 0x00130210
	private void OnAbilitiesChanged()
	{
		AbilityInstance equippedAbilityFromSlot = this._abilityComponent.GetEquippedAbilityFromSlot(this.slotType);
		if (equippedAbilityFromSlot != null)
		{
			AbilityModel model = equippedAbilityFromSlot.Model;
			if (model != null)
			{
				if (model.TexturePath != null)
				{
					this.abilityIcon.SetTexture(model.TexturePath, string.Empty);
				}
				if (this.stringTooltip != null)
				{
					this.stringTooltip.tooltipString = model.DisplayName;
				}
			}
		}
		else
		{
			this.abilityIcon.SetTexture(string.Empty, string.Empty);
			if (this.stringTooltip != null)
			{
				this.stringTooltip.tooltipString = this.slotType.GetLocalizedLabelForSlot();
			}
		}
	}

	// Token: 0x04003EE6 RID: 16102
	public eSlotNumber slotType;

	// Token: 0x04003EE7 RID: 16103
	public FusionIcon abilityIcon;

	// Token: 0x04003EE8 RID: 16104
	public StringTooltippable stringTooltip;

	// Token: 0x04003EE9 RID: 16105
	[HideInInspector]
	public FusionAudio.eEvent pressedSoundEvent;

	// Token: 0x04003EEA RID: 16106
	private AbilityComponent _abilityComponent;
}
