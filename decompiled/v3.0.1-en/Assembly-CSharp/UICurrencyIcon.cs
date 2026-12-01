using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000965 RID: 2405
public class UICurrencyIcon : MonoBehaviour
{
	// Token: 0x06004871 RID: 18545 RVA: 0x001751FC File Offset: 0x001733FC
	public void SetRedeemer(RedeemerItem redeemer)
	{
		bool flag = StoreHelper.ItemUsesTexture(redeemer);
		if (this.iconTexture != null && this.iconSprite != null)
		{
			this.iconTexture.gameObject.SetActive(flag);
			this.iconSprite.gameObject.SetActive(!flag);
			string text = StoreHelper.CurrencyToIcon(redeemer);
			if (flag)
			{
				this.iconTexture.LoadMainTexture(text);
			}
			else
			{
				this.iconSprite.spriteName = text;
			}
		}
	}

	// Token: 0x04004DBA RID: 19898
	public UISprite iconSprite;

	// Token: 0x04004DBB RID: 19899
	public UITextureAsync iconTexture;
}
