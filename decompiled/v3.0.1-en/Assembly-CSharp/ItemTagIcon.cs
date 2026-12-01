using System;
using UnityEngine;

// Token: 0x020009DB RID: 2523
public class ItemTagIcon : MonoBehaviour
{
	// Token: 0x06004CF9 RID: 19705 RVA: 0x0018BE7C File Offset: 0x0018A07C
	public void SetItemTag(ItemTagModel itemTag)
	{
		this.sprite.spriteName = itemTag.icon.NameWithoutPathAndExtension;
		if (this.descriptionLabel != null)
		{
			string text = NGUIText.EncodeColor(GlobalUIData.Instance.levelTextColor);
			string text2 = NGUIText.EncodeColor(GlobalUIData.Instance.genericGrey);
			this.descriptionLabel.LiteralText = string.Format("[{0}]{1}: [-][{2}]{3}[-]", new object[]
			{
				text,
				GlobalStringData.GetLocalizedString(itemTag.displayName, true),
				text2,
				GlobalStringData.GetLocalizedString(itemTag.description, true)
			});
		}
	}

	// Token: 0x04005180 RID: 20864
	public UISprite sprite;

	// Token: 0x04005181 RID: 20865
	public UILabel descriptionLabel;

	// Token: 0x04005182 RID: 20866
	public GameObject background;
}
