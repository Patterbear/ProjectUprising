using System;
using UnityEngine;

// Token: 0x020009F0 RID: 2544
public class UITierDisplay : MonoBehaviour
{
	// Token: 0x06004DA1 RID: 19873 RVA: 0x0018F21C File Offset: 0x0018D41C
	public void SetTier(int tier)
	{
		base.gameObject.SetActive(tier > 1);
		this.label.text = "ID_UI_ROMANNUMERAL_" + tier;
		this.bgSprite.color = GlobalUIData.Instance.GetTierColor(tier);
	}

	// Token: 0x040051F9 RID: 20985
	public UILabel label;

	// Token: 0x040051FA RID: 20986
	public UISprite bgSprite;
}
