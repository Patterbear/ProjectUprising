using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009EB RID: 2539
public class SpiritStatsUIView : MonoBehaviour
{
	// Token: 0x06004D88 RID: 19848 RVA: 0x0018E6D8 File Offset: 0x0018C8D8
	public void SetSpirit(SpiritInstance spirit)
	{
		StatModifier statModifier = null;
		StatModifier statModifier2 = null;
		this.powerLabel.SetFormattedText("ID_TOKEN_FORCESET", new object[]
		{
			spirit.GetAbilityPowerRating()
		});
		this.recoveryLabel.SetFormattedText("ID_TOKEN_FORCESET", new object[]
		{
			0
		});
		this.vitalityLabel.SetFormattedText("ID_TOKEN_FORCESET", new object[]
		{
			0
		});
		StatModifier statModifier3 = null;
		List<StatModifier> modifiers = spirit.GetModifiers();
		foreach (StatModifier statModifier4 in modifiers)
		{
			if (statModifier4.AffectedStat == eStatType.VitalityRating)
			{
				statModifier = statModifier4;
				this.vitalityLabel.SetFormattedText("ID_TOKEN_FORCESET", new object[]
				{
					statModifier4.Value
				});
			}
			else if (statModifier4.AffectedStat == eStatType.RecoveryRating)
			{
				statModifier2 = statModifier4;
				this.recoveryLabel.SetFormattedText("ID_TOKEN_FORCESET", new object[]
				{
					statModifier4.Value
				});
			}
			else if (statModifier3 == null && statModifier4.AffectedStat != eStatType.AbilityPowerRating)
			{
				statModifier3 = statModifier4;
			}
		}
		if (statModifier3 != null && this.secondaryStatTitleLabel != null && this.secondaryStatLabel != null)
		{
			float num = 1f;
			string id = "ID_TOKEN_ADD";
			if (statModifier3.CombinationType == StatModifier.eCombinationType.PlusPercent || statModifier3.AffectedStat.AlwaysDisplayAsPercent())
			{
				num = 100f;
				id = "ID_TOKEN_PLUSPERCENT";
			}
			float num2 = statModifier3.Value * num;
			this.secondaryStatTitleLabel.SetFormattedText(statModifier3.AffectedStat.GetName(), new object[]
			{
				statModifier3.ParameterToString()
			});
			this.secondaryStatLabel.SetFormattedText(id, new object[]
			{
				num2.ToString(UIUtils.CultureInfo)
			});
			this.secondaryStatTitleLabel.ResetAnchors();
			this.secondaryStatTitleLabel.UpdateAnchors();
			this.secondaryStatLabel.ResetAnchors();
			this.secondaryStatLabel.UpdateAnchors();
		}
		if (this.showComparison)
		{
			this.vitalityComparisonLabel.LiteralText = string.Empty;
			this.powerComparisonLabel.LiteralText = string.Empty;
			this.recoveryComparisonLabel.LiteralText = string.Empty;
			SpiritInstance spiritInstance = this.FindComparisonSpirit(spirit);
			if (spiritInstance != null && spiritInstance != spirit)
			{
				StatModifier statModifier5 = null;
				StatModifier statModifier6 = null;
				List<StatModifier> modifiers2 = spiritInstance.GetModifiers();
				foreach (StatModifier statModifier7 in modifiers2)
				{
					if (statModifier7.AffectedStat == eStatType.VitalityRating)
					{
						statModifier5 = statModifier7;
					}
					else if (statModifier7.AffectedStat == eStatType.RecoveryRating)
					{
						statModifier6 = statModifier7;
					}
				}
				this.SetComparisonLabel(this.powerComparisonLabel, spirit.GetAbilityPowerRating() - spiritInstance.GetAbilityPowerRating());
				if (statModifier5 != null && statModifier != null)
				{
					this.SetComparisonLabel(this.vitalityComparisonLabel, statModifier.Value - statModifier5.Value);
				}
				if (statModifier6 != null && statModifier2 != null)
				{
					this.SetComparisonLabel(this.recoveryComparisonLabel, statModifier2.Value - statModifier6.Value);
				}
			}
		}
	}

	// Token: 0x06004D89 RID: 19849 RVA: 0x0018EA50 File Offset: 0x0018CC50
	private SpiritInstance FindComparisonSpirit(SpiritInstance spirit)
	{
		int desiredSlot = spirit.Model.GetDesiredSlot();
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject == null)
		{
			return null;
		}
		SpiritInventoryComponent component = gameObject.GetComponent<SpiritInventoryComponent>();
		if (component == null)
		{
			return null;
		}
		return component.GetSpirit(desiredSlot, -1);
	}

	// Token: 0x06004D8A RID: 19850 RVA: 0x0018EA9C File Offset: 0x0018CC9C
	private void SetComparisonLabel(UILabel label, float val)
	{
		if (val > 0f)
		{
			label.color = GlobalUIData.Instance.genericGreen;
			label.SetFormattedText("ID_TOKEN_POSITIVECHANGE", new object[]
			{
				val
			});
		}
		if (val < 0f)
		{
			label.color = GlobalUIData.Instance.genericRed;
			label.SetFormattedText("ID_TOKEN_NEGATIVECHANGE", new object[]
			{
				val
			});
		}
	}

	// Token: 0x040051DC RID: 20956
	private const string ComparisonPositiveKey = "ID_TOKEN_POSITIVECHANGE";

	// Token: 0x040051DD RID: 20957
	private const string ComparisonNegativeKey = "ID_TOKEN_NEGATIVECHANGE";

	// Token: 0x040051DE RID: 20958
	public UILabel vitalityLabel;

	// Token: 0x040051DF RID: 20959
	public UILabel powerLabel;

	// Token: 0x040051E0 RID: 20960
	public UILabel recoveryLabel;

	// Token: 0x040051E1 RID: 20961
	public UILabel secondaryStatTitleLabel;

	// Token: 0x040051E2 RID: 20962
	public UILabel secondaryStatLabel;

	// Token: 0x040051E3 RID: 20963
	public bool showComparison;

	// Token: 0x040051E4 RID: 20964
	public UILabel vitalityComparisonLabel;

	// Token: 0x040051E5 RID: 20965
	public UILabel powerComparisonLabel;

	// Token: 0x040051E6 RID: 20966
	public UILabel recoveryComparisonLabel;
}
