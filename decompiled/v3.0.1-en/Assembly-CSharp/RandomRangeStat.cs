using System;
using UnityEngine;

// Token: 0x02000904 RID: 2308
public class RandomRangeStat : Stat
{
	// Token: 0x06004533 RID: 17715 RVA: 0x00167A60 File Offset: 0x00165C60
	public RandomRangeStat(Stat min, Stat max) : base(string.Empty)
	{
		this.MinStat = min;
		this.MaxStat = max;
	}

	// Token: 0x17000B53 RID: 2899
	// (get) Token: 0x06004534 RID: 17716 RVA: 0x00167A7C File Offset: 0x00165C7C
	// (set) Token: 0x06004535 RID: 17717 RVA: 0x00167A84 File Offset: 0x00165C84
	public Stat MinStat { get; set; }

	// Token: 0x17000B54 RID: 2900
	// (get) Token: 0x06004536 RID: 17718 RVA: 0x00167A90 File Offset: 0x00165C90
	// (set) Token: 0x06004537 RID: 17719 RVA: 0x00167A98 File Offset: 0x00165C98
	public Stat MaxStat { get; set; }

	// Token: 0x06004538 RID: 17720 RVA: 0x00167AA4 File Offset: 0x00165CA4
	protected override float GetBaseValue()
	{
		return UnityEngine.Random.Range(this.MinStat.Value, this.MaxStat.Value);
	}

	// Token: 0x06004539 RID: 17721 RVA: 0x00167ACC File Offset: 0x00165CCC
	public float GetModifiedMaxValue()
	{
		return base.CalculateValueFromBase(this.MaxStat.Value);
	}
}
