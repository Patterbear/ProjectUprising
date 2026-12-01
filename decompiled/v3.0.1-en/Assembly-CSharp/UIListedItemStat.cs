using System;
using UnityEngine;

// Token: 0x02000773 RID: 1907
public class UIListedItemStat : MonoBehaviour
{
	// Token: 0x060037E1 RID: 14305 RVA: 0x0013BC00 File Offset: 0x00139E00
	public void SetStat(StatModifier modifier)
	{
		this._modifier = modifier;
		this.nameLabel.SetFormattedText(modifier.AffectedStat.GetName(), new object[]
		{
			this._modifier.ParameterToString()
		});
		if (this._modifier.CombinationType == StatModifier.eCombinationType.PlusPercent || this._modifier.AffectedStat.AlwaysDisplayAsPercent())
		{
			this.amountLabel.SetFormattedText("ID_TOKEN_PLUSPERCENT", new object[]
			{
				(this._modifier.Value * 100f).ToString(UIUtils.CultureInfo)
			});
		}
		else
		{
			this.amountLabel.SetFormattedText("ID_TOKEN_ADD", new object[]
			{
				this._modifier.Value
			});
		}
		eStatCategory statCategory = GlobalBalanceData.Instance.GetStatCategory(modifier.AffectedStat);
		if (this.colorizeLabels)
		{
			this.nameLabel.color = GlobalUIData.Instance.StatCategoryToAlternativeColor(statCategory);
			this.amountLabel.color = GlobalUIData.Instance.StatCategoryToAlternativeColor(statCategory);
		}
		if (this.colorizeBG)
		{
			this.bg.color = GlobalUIData.Instance.StatCategoryToPrimaryColor(statCategory);
		}
	}

	// Token: 0x040040C8 RID: 16584
	public UISprite bg;

	// Token: 0x040040C9 RID: 16585
	public UILabel nameLabel;

	// Token: 0x040040CA RID: 16586
	public UILabel amountLabel;

	// Token: 0x040040CB RID: 16587
	[NonSerialized]
	public StatModifier _modifier;

	// Token: 0x040040CC RID: 16588
	public bool colorizeLabels;

	// Token: 0x040040CD RID: 16589
	public bool colorizeBG;
}
