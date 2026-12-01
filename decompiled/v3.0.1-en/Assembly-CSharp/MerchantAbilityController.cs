using System;
using UnityEngine;

// Token: 0x02000778 RID: 1912
public class MerchantAbilityController : MerchantItemController, ITooltippable<AbilityModel>, ITooltippable
{
	// Token: 0x17000780 RID: 1920
	// (get) Token: 0x060037F6 RID: 14326 RVA: 0x0013C224 File Offset: 0x0013A424
	public AbilityModel TooltipData
	{
		get
		{
			return this.Ability;
		}
	}

	// Token: 0x17000781 RID: 1921
	// (get) Token: 0x060037F7 RID: 14327 RVA: 0x0013C22C File Offset: 0x0013A42C
	public AbilityModel Ability
	{
		get
		{
			return base.Item.Item as AbilityModel;
		}
	}

	// Token: 0x060037F8 RID: 14328 RVA: 0x0013C240 File Offset: 0x0013A440
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x060037F9 RID: 14329 RVA: 0x0013C244 File Offset: 0x0013A444
	protected override void RenderItemDetails()
	{
		base.RenderItemDetails();
		this.gestureIcon.spriteName = this.Ability.GetGestureIcon();
		this.activeFrame.SetActive(this.Ability.IsActive);
		this.activeSelectionFrame.SetActive(this.Ability.IsActive);
		this.passiveFrame.SetActive(this.Ability.IsPassive);
		this.passiveSelectionFrame.SetActive(this.Ability.IsPassive);
		this.icon.SetTexture(base.Item.Image, string.Empty);
	}

	// Token: 0x040040E5 RID: 16613
	public FusionIcon icon;

	// Token: 0x040040E6 RID: 16614
	public GameObject passiveFrame;

	// Token: 0x040040E7 RID: 16615
	public GameObject passiveSelectionFrame;

	// Token: 0x040040E8 RID: 16616
	public GameObject activeFrame;

	// Token: 0x040040E9 RID: 16617
	public GameObject activeSelectionFrame;

	// Token: 0x040040EA RID: 16618
	public UISprite gestureIcon;
}
