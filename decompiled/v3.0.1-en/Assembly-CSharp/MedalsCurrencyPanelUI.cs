using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200095F RID: 2399
public class MedalsCurrencyPanelUI : MonoBehaviour
{
	// Token: 0x06004855 RID: 18517 RVA: 0x00174418 File Offset: 0x00172618
	public void SetFaction(eFaction faction)
	{
		this.titleLabel.text = faction.GetName();
		this.texture.GetComponent<FactionInfoController>().SetFactionTooltipData(faction);
		for (int i = 0; i < this.currencies.Count; i++)
		{
			UICurrency uicurrency = this.currencies[i];
			RedeemerItem redeemer = new RedeemerItem("charactershards", faction.GetMedalsShardString(i + 1), 0, null);
			uicurrency.SetCurrentAmount(redeemer, false);
			if (i == this.currencies.Count - 1)
			{
				this.texture.LoadMainTexture(uicurrency.iconTexture.loadingPath);
			}
		}
	}

	// Token: 0x04004D90 RID: 19856
	public UILabel titleLabel;

	// Token: 0x04004D91 RID: 19857
	public UITextureAsync texture;

	// Token: 0x04004D92 RID: 19858
	public List<UICurrency> currencies;
}
