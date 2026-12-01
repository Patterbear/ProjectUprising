using System;
using UnityEngine;

// Token: 0x02000920 RID: 2336
public class AbilityItemController : MonoBehaviour, ITooltippable<AbilityModel>, ITooltippable<AutoAttackSetModel>, ITooltippable<eSpiritEquipSlotType>, ITooltippable
{
	// Token: 0x17000BC0 RID: 3008
	// (get) Token: 0x06004671 RID: 18033 RVA: 0x0016AD60 File Offset: 0x00168F60
	AutoAttackSetModel ITooltippable<AutoAttackSetModel>.TooltipData
	{
		get
		{
			return this._autoAttack;
		}
	}

	// Token: 0x17000BC1 RID: 3009
	// (get) Token: 0x06004672 RID: 18034 RVA: 0x0016AD68 File Offset: 0x00168F68
	AbilityModel ITooltippable<AbilityModel>.TooltipData
	{
		get
		{
			return this._ability;
		}
	}

	// Token: 0x17000BC2 RID: 3010
	// (get) Token: 0x06004673 RID: 18035 RVA: 0x0016AD70 File Offset: 0x00168F70
	eSpiritEquipSlotType ITooltippable<eSpiritEquipSlotType>.TooltipData
	{
		get
		{
			return (eSpiritEquipSlotType)this.slot;
		}
	}

	// Token: 0x06004674 RID: 18036 RVA: 0x0016AD78 File Offset: 0x00168F78
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x06004675 RID: 18037 RVA: 0x0016AD7C File Offset: 0x00168F7C
	public void SetAbility(AbilityModel ability)
	{
		this._ability = ability;
		this.ShowIcon();
		if (this._tooltipHandler != null)
		{
			this._tooltipHandler._tooltipType = ((!(ability == null)) ? TooltipHandler.eTooltipType.Ability : TooltipHandler.eTooltipType.Gesture);
		}
	}

	// Token: 0x06004676 RID: 18038 RVA: 0x0016ADC8 File Offset: 0x00168FC8
	public void SetAutoAttack(AutoAttackSetModel autoAttack)
	{
		this._autoAttack = autoAttack;
		this.ShowIcon();
		if (this._tooltipHandler != null)
		{
			this._tooltipHandler._tooltipType = ((!(autoAttack == null)) ? TooltipHandler.eTooltipType.AutoAttack : TooltipHandler.eTooltipType.Gesture);
		}
	}

	// Token: 0x06004677 RID: 18039 RVA: 0x0016AE14 File Offset: 0x00169014
	public void ShowIcon()
	{
		UITextureAsync component = base.GetComponent<UITextureAsync>();
		if (component == null || this.gestureIconSprite == null)
		{
			return;
		}
		if (this.slot != eSlotNumber.None)
		{
			if (this._ability != null)
			{
				component.LoadMainTexture(this._ability.BackgroundIconPath);
				switch (this.slot)
				{
				case eSlotNumber.Mobility:
					if (this._ability.element >= eElement.Explosive && this._ability.element <= eElement.Toxic)
					{
						this.gestureIconSprite.spriteName = "Icon_GestureDoubleTap_" + this._ability.element.ToString();
					}
					else
					{
						this.gestureIconSprite.spriteName = "Icon_GestureDoubleTap_Default";
					}
					break;
				case eSlotNumber.Charge:
					this.gestureIconSprite.spriteName = "Icon_GestureDragHero_" + this._ability.element.ToString();
					break;
				case eSlotNumber.AOE:
					this.gestureIconSprite.spriteName = "Icon_GestureTapHero_" + this._ability.element.ToString();
					break;
				case eSlotNumber.Ultimate:
					this.gestureIconSprite.spriteName = "Icon_GestureUltimate_" + this._ability.element.ToString();
					break;
				}
			}
			else
			{
				component.mainTexture = null;
				switch (this.slot)
				{
				case eSlotNumber.Mobility:
					this.gestureIconSprite.spriteName = "Icon_GestureEmpty_DoubleTap";
					break;
				case eSlotNumber.Charge:
					this.gestureIconSprite.spriteName = "Icon_GestureEmpty_DragHero";
					break;
				case eSlotNumber.AOE:
					this.gestureIconSprite.spriteName = "Icon_GestureEmpty_TapHero";
					break;
				case eSlotNumber.Ultimate:
					this.gestureIconSprite.spriteName = "Icon_GestureEmpty_Ultimate";
					break;
				}
			}
		}
		else if (this._autoAttack != null)
		{
			component.LoadMainTexture(this._autoAttack.IconPath);
			if (this._autoAttack.element >= eElement.Explosive && this._autoAttack.element <= eElement.Toxic)
			{
				this.gestureIconSprite.spriteName = "Icon_GestureTap_" + this._autoAttack.element;
			}
			else
			{
				this.gestureIconSprite.spriteName = "Icon_GestureTap_Default";
			}
		}
		else
		{
			component.mainTexture = null;
			this.gestureIconSprite.spriteName = "Icon_GestureEmpty_Tap";
		}
	}

	// Token: 0x06004678 RID: 18040 RVA: 0x0016B0B0 File Offset: 0x001692B0
	private void Awake()
	{
		this._tooltipHandler = base.GetComponent<TooltipHandler>();
		if (this._tooltipHandler != null)
		{
			this._tooltipHandler._tooltipType = TooltipHandler.eTooltipType.Gesture;
		}
	}

	// Token: 0x04004BEA RID: 19434
	public UISprite gestureIconSprite;

	// Token: 0x04004BEB RID: 19435
	public eSlotNumber slot;

	// Token: 0x04004BEC RID: 19436
	public bool noTooltipIfEmpty;

	// Token: 0x04004BED RID: 19437
	public SpiritSlotUIController slotController;

	// Token: 0x04004BEE RID: 19438
	private AbilityModel _ability;

	// Token: 0x04004BEF RID: 19439
	private AutoAttackSetModel _autoAttack;

	// Token: 0x04004BF0 RID: 19440
	private TooltipHandler _tooltipHandler;
}
