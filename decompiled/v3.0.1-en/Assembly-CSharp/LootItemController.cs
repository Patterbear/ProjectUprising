using System;
using UnityEngine;

// Token: 0x020009DD RID: 2525
public class LootItemController : MonoBehaviour
{
	// Token: 0x06004CFD RID: 19709 RVA: 0x0018BFC4 File Offset: 0x0018A1C4
	public void SetupController(eItemRarity rarity, LootItemController.eLootType lootType, int num)
	{
		this.count.LiteralText = num.ToString();
		this.rarityFrame.color = rarity.GetColor();
		this.rarityFrame.spriteName = rarity.GetItemFrameSpriteName();
		this.rarityNum.LiteralText = ((int)(rarity + 1)).ToString();
		this.rarityIcon.color = rarity.GetColor();
		this.rarityIcon.spriteName = rarity.GetFullStarSpriteName();
		string text = string.Format("Bundles/UI/UI_Containers/Icon_Crate_{0}_0{1}.png", lootType.ToString(), Mathf.Clamp((int)(rarity + 1), 1, 5).ToString());
		if (string.IsNullOrEmpty(this.crateTexture.loadingPath) && !string.IsNullOrEmpty(this.crateTexture.toLoadOnAwake))
		{
			this.crateTexture.toLoadOnAwake = text;
		}
		else
		{
			this.crateTexture.LoadMainTexture(text);
		}
	}

	// Token: 0x04005186 RID: 20870
	public UILabel count;

	// Token: 0x04005187 RID: 20871
	public UISprite rarityFrame;

	// Token: 0x04005188 RID: 20872
	public UILabel rarityNum;

	// Token: 0x04005189 RID: 20873
	public UISprite rarityIcon;

	// Token: 0x0400518A RID: 20874
	public UITextureAsync crateTexture;

	// Token: 0x020009DE RID: 2526
	public enum eLootType
	{
		// Token: 0x0400518C RID: 20876
		Gear,
		// Token: 0x0400518D RID: 20877
		Weapons,
		// Token: 0x0400518E RID: 20878
		Component
	}
}
