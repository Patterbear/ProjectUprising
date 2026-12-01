using System;
using EB.Sparx;

// Token: 0x020007A5 RID: 1957
public class RedeemerPackageTooltipUIController : TooltipController, ITooltipController<FusionSectorBattleRedeemerPackage>, ITooltipController
{
	// Token: 0x060038E5 RID: 14565 RVA: 0x00140E90 File Offset: 0x0013F090
	public void SetTooltipData(FusionSectorBattleRedeemerPackage data)
	{
		this.packageNameLabel.LiteralText = data.PackageName;
		this.packageDescriptionLabel.LiteralText = data.PackageDesc;
		if (!string.IsNullOrEmpty(data.LargeIcon))
		{
			this.iconLarge.gameObject.SetActive(true);
			this.iconSmall.gameObject.SetActive(false);
			this.iconLarge.gearTexture.LoadMainTexture(data.LargeIcon);
		}
		else
		{
			this.iconSmall.gameObject.SetActive(true);
			this.iconLarge.gameObject.SetActive(false);
			this.iconSmall.gearTexture.LoadMainTexture(data.PackageIcon);
		}
	}

	// Token: 0x040041FC RID: 16892
	public UILabel packageNameLabel;

	// Token: 0x040041FD RID: 16893
	public UILabel packageDescriptionLabel;

	// Token: 0x040041FE RID: 16894
	public FusionIcon iconSmall;

	// Token: 0x040041FF RID: 16895
	public FusionIcon iconLarge;
}
