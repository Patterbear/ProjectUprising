using System;

// Token: 0x0200073A RID: 1850
public class AbilityGearController : GearController<AbilityInstance>, ITooltippable<AbilityModel>, ITooltippable
{
	// Token: 0x1700074C RID: 1868
	// (get) Token: 0x06003623 RID: 13859 RVA: 0x00131470 File Offset: 0x0012F670
	AbilityModel ITooltippable<AbilityModel>.TooltipData
	{
		get
		{
			return this.Model as AbilityModel;
		}
	}

	// Token: 0x1700074D RID: 1869
	// (get) Token: 0x06003624 RID: 13860 RVA: 0x00131480 File Offset: 0x0012F680
	public override bool IsDraggable
	{
		get
		{
			return this.IsEquipped;
		}
	}

	// Token: 0x1700074E RID: 1870
	// (get) Token: 0x06003625 RID: 13861 RVA: 0x00131488 File Offset: 0x0012F688
	public override bool IsEquipped
	{
		get
		{
			return base.GearInstance != null;
		}
	}

	// Token: 0x1700074F RID: 1871
	// (get) Token: 0x06003626 RID: 13862 RVA: 0x00131498 File Offset: 0x0012F698
	public override bool IsGreyedOut
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000750 RID: 1872
	// (get) Token: 0x06003627 RID: 13863 RVA: 0x0013149C File Offset: 0x0012F69C
	public override bool IsHighlighted
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000751 RID: 1873
	// (get) Token: 0x06003628 RID: 13864 RVA: 0x001314A0 File Offset: 0x0012F6A0
	public override bool IsBlocked
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000752 RID: 1874
	// (get) Token: 0x06003629 RID: 13865 RVA: 0x001314A4 File Offset: 0x0012F6A4
	protected override GearModel Model
	{
		get
		{
			return (base.GearInstance != null) ? base.GearInstance.Model : null;
		}
	}

	// Token: 0x0600362A RID: 13866 RVA: 0x001314C4 File Offset: 0x0012F6C4
	protected override void UpdateGearInstance()
	{
		if (base.GearInstance != null)
		{
			this.abilityName.text = base.GearInstance.Model.displayName;
		}
		else
		{
			this.abilityName.SetLiteralText(string.Empty);
		}
		base.UpdateIconStatus();
	}

	// Token: 0x0600362B RID: 13867 RVA: 0x00131514 File Offset: 0x0012F714
	public void Enable()
	{
		this.gearIcon.gameObject.SetActive(true);
		this.abilityName.gameObject.SetActive(true);
	}

	// Token: 0x0600362C RID: 13868 RVA: 0x00131544 File Offset: 0x0012F744
	public void Disable()
	{
		this.gearIcon.gameObject.SetActive(false);
		this.abilityName.gameObject.SetActive(false);
	}

	// Token: 0x04003EC8 RID: 16072
	public UILabel abilityName;

	// Token: 0x04003EC9 RID: 16073
	public eSlotNumber slot;
}
