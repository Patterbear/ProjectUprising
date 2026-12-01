using System;
using UnityEngine;

// Token: 0x020009D1 RID: 2513
public class HeroStatLabel : MonoBehaviour
{
	// Token: 0x06004CA5 RID: 19621 RVA: 0x0018A080 File Offset: 0x00188280
	public void SetStat(IBasicPlayerStats stats, Stat stat, Color statColor)
	{
		this._stat = stat;
		this.statType = this._stat.StatType;
		this._level = stats.Level;
		this._isRating = stat.IsRating;
		this.nameLabel.SetFormattedText(stat.StatType.GetName(), new object[]
		{
			stat.ParameterToString(stat.StatType)
		});
		this.nameLabel.color = statColor;
		this.amountLabel.color = statColor;
		this.ShowFlatValue();
	}

	// Token: 0x06004CA6 RID: 19622 RVA: 0x0018A108 File Offset: 0x00188308
	public void ShowPercentage()
	{
		if (this._isRating)
		{
			float num = this.PreProcessBaseRatingValue(this._stat.GetRatingValue(this._level));
			this.amountLabel.SetFormattedText("ID_TOKEN_PLUSPERCENT", new object[]
			{
				(num * 100f).ToString("#0.00", UIUtils.CultureInfo)
			});
		}
	}

	// Token: 0x06004CA7 RID: 19623 RVA: 0x0018A16C File Offset: 0x0018836C
	public void ShowFlatValue()
	{
		float num = this.PreProcessBaseRatingValue(this._stat.Value);
		if (this._stat.StatType.AlwaysDisplayAsPercent())
		{
			this.amountLabel.SetFormattedText("ID_TOKEN_PLUSPERCENT", new object[]
			{
				(num * 100f).ToString("#0.00", UIUtils.CultureInfo)
			});
		}
		else
		{
			this.amountLabel.LiteralText = Mathf.Floor(num).ToString();
		}
	}

	// Token: 0x06004CA8 RID: 19624 RVA: 0x0018A1F0 File Offset: 0x001883F0
	private float PreProcessBaseRatingValue(float startingValue)
	{
		if (this._stat.StatType.IsBaseRatingOne())
		{
			return startingValue - 1f;
		}
		if (this._stat.StatType == eStatType.MovementSpeed)
		{
			return this._stat.Value / this._stat.BaseValue - 1f;
		}
		return startingValue;
	}

	// Token: 0x0400514D RID: 20813
	public UILabel nameLabel;

	// Token: 0x0400514E RID: 20814
	public UILabel amountLabel;

	// Token: 0x0400514F RID: 20815
	public eStatType statType;

	// Token: 0x04005150 RID: 20816
	private Stat _stat;

	// Token: 0x04005151 RID: 20817
	private int _level;

	// Token: 0x04005152 RID: 20818
	private bool _isRating;
}
