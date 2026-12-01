using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009E7 RID: 2535
public class SpiritItemStars : MonoBehaviour
{
	// Token: 0x06004D65 RID: 19813 RVA: 0x0018DDC4 File Offset: 0x0018BFC4
	public void SetSpirit(SpiritModel spirit)
	{
		int maxEvoRarity = spirit.MaxEvoRarity;
		if (this._stars == null)
		{
			this._stars = new List<UISprite>();
			foreach (object obj in this.starGrid.transform)
			{
				Transform transform = (Transform)obj;
				UISprite component = transform.GetComponent<UISprite>();
				if (component != null)
				{
					this._stars.Add(component);
				}
			}
		}
		while (this._stars.Count < maxEvoRarity)
		{
			UISprite component2 = NGUITools.AddChild(this.starGrid.gameObject, this.starSprite.gameObject).GetComponent<UISprite>();
			component2.transform.localScale = this.starSprite.transform.localScale;
			this._stars.Add(component2);
		}
		for (int i = 0; i < this._stars.Count; i++)
		{
			this._stars[i].gameObject.SetActive(i < maxEvoRarity);
			this._stars[i].color = ((i < spirit.rarity) ? GlobalUIData.Instance.rarityStarOn : GlobalUIData.Instance.rarityStarOff);
		}
		this.starGrid.Reposition();
	}

	// Token: 0x040051D1 RID: 20945
	public UIGrid starGrid;

	// Token: 0x040051D2 RID: 20946
	public UISprite starSprite;

	// Token: 0x040051D3 RID: 20947
	private List<UISprite> _stars;
}
