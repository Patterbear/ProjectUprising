using System;

// Token: 0x02000577 RID: 1399
public abstract class GearInstance : ICompletableGear
{
	// Token: 0x1700063E RID: 1598
	// (get) Token: 0x06002D34 RID: 11572 RVA: 0x00106D40 File Offset: 0x00104F40
	public virtual bool Sellable
	{
		get
		{
			return this.GearModel.Sellable && !this.LockedFromSell;
		}
	}

	// Token: 0x1700063F RID: 1599
	// (get) Token: 0x06002D35 RID: 11573 RVA: 0x00106D6C File Offset: 0x00104F6C
	public virtual bool Salvageable
	{
		get
		{
			return this.GearModel.Salvageable && !this.LockedFromSell;
		}
	}

	// Token: 0x17000640 RID: 1600
	// (get) Token: 0x06002D36 RID: 11574
	public abstract int SellValue { get; }

	// Token: 0x17000641 RID: 1601
	// (get) Token: 0x06002D37 RID: 11575
	public abstract int RarityValue { get; }

	// Token: 0x17000642 RID: 1602
	// (get) Token: 0x06002D38 RID: 11576
	public abstract bool Equippable { get; }

	// Token: 0x17000643 RID: 1603
	// (get) Token: 0x06002D39 RID: 11577
	public abstract GearModel GearModel { get; }

	// Token: 0x17000644 RID: 1604
	// (get) Token: 0x06002D3A RID: 11578
	public abstract bool IsMaxLevel { get; }

	// Token: 0x17000645 RID: 1605
	// (get) Token: 0x06002D3B RID: 11579 RVA: 0x00106D98 File Offset: 0x00104F98
	public virtual int MissingUpgradeRequirements
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000646 RID: 1606
	// (get) Token: 0x06002D3C RID: 11580
	// (set) Token: 0x06002D3D RID: 11581
	public abstract int UID { get; set; }

	// Token: 0x17000647 RID: 1607
	// (get) Token: 0x06002D3E RID: 11582
	public abstract bool IsNew { get; }

	// Token: 0x06002D3F RID: 11583
	public abstract bool IsEqual(GearInstance other);

	// Token: 0x17000648 RID: 1608
	// (get) Token: 0x06002D40 RID: 11584 RVA: 0x00106D9C File Offset: 0x00104F9C
	public bool LockedFromSell
	{
		get
		{
			return GameUtils.GetCurrentRecord().CustomizationRecord.IsGearLocked(this);
		}
	}

	// Token: 0x17000649 RID: 1609
	// (get) Token: 0x06002D41 RID: 11585 RVA: 0x00106DB0 File Offset: 0x00104FB0
	public GearModel CompletableModel
	{
		get
		{
			return this.GearModel;
		}
	}

	// Token: 0x06002D42 RID: 11586 RVA: 0x00106DB8 File Offset: 0x00104FB8
	public virtual bool MatchesFilter(uint filter, bool evaluateModel = true)
	{
		return !(this.GearModel == null) && ((!evaluateModel || this.GearModel.MatchesFilter(filter)) && ((filter & 2147483648U) == 0U || this.Sellable) && ((filter & 1073741824U) == 0U || this.Salvageable)) && ((filter & 1048576U) == 0U || this.IsNew);
	}

	// Token: 0x06002D43 RID: 11587 RVA: 0x00106E38 File Offset: 0x00105038
	public void ToggleLock()
	{
		GameUtils.GetCurrentRecord().CustomizationRecord.ToggleLock(this);
	}

	// Token: 0x1700064A RID: 1610
	// (get) Token: 0x06002D44 RID: 11588 RVA: 0x00106E4C File Offset: 0x0010504C
	public int StarDisplayRarityValue
	{
		get
		{
			return (!(this is SpiritInstance)) ? this.RarityValue : (this.RarityValue - 1);
		}
	}
}
