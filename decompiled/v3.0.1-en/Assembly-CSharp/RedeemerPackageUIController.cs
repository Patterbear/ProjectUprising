using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007A6 RID: 1958
public class RedeemerPackageUIController : MonoBehaviour, ITooltippable<FusionSectorBattleRedeemerPackage>, ITooltippable
{
	// Token: 0x1700079A RID: 1946
	// (get) Token: 0x060038E7 RID: 14567 RVA: 0x00140F4C File Offset: 0x0013F14C
	public FusionSectorBattleRedeemerPackage TooltipData
	{
		get
		{
			return this._package;
		}
	}

	// Token: 0x060038E8 RID: 14568 RVA: 0x00140F54 File Offset: 0x0013F154
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x060038E9 RID: 14569 RVA: 0x00140F58 File Offset: 0x0013F158
	public void SetRedeemerPackage(FusionSectorBattleRedeemerPackage package)
	{
		this._package = package;
		this.rewardIcon.icon.SetTexture(package.PackageIcon, string.Empty);
	}

	// Token: 0x04004200 RID: 16896
	public RewardIcon rewardIcon;

	// Token: 0x04004201 RID: 16897
	private FusionSectorBattleRedeemerPackage _package;
}
