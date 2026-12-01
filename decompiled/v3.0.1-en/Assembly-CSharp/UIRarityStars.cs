using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009EF RID: 2543
public class UIRarityStars : MonoBehaviour
{
	// Token: 0x06004D96 RID: 19862 RVA: 0x0018EDE8 File Offset: 0x0018CFE8
	private void Awake()
	{
		this._startStarsLength = this.stars.Length;
		UIGrid component = base.GetComponent<UIGrid>();
		if (component != null)
		{
			this._cellWidth = component.cellWidth;
		}
	}

	// Token: 0x06004D97 RID: 19863 RVA: 0x0018EE24 File Offset: 0x0018D024
	private void SetStars(int num, int maxStars, Color color)
	{
		string fullStarSpriteName = ((eItemRarity)num).GetFullStarSpriteName();
		this.TryAddStars(maxStars);
		for (int i = 0; i < this.stars.Length; i++)
		{
			this.stars[i].cachedGameObject.SetActive(i <= maxStars);
			this.stars[i].spriteName = ((i > num) ? "SWK_Icon_RarityStar_Empty" : fullStarSpriteName);
		}
		this.SetColor(color);
		this.Reposition(maxStars);
	}

	// Token: 0x06004D98 RID: 19864 RVA: 0x0018EEA0 File Offset: 0x0018D0A0
	public void Reposition(int maxStars)
	{
		UIGrid component = base.GetComponent<UIGrid>();
		if (component != null)
		{
			component.cellWidth = this._cellWidth * ((maxStars < this._startStarsLength) ? 1f : ((float)(this._startStarsLength - 1) / (float)maxStars));
			component.Reposition();
		}
	}

	// Token: 0x06004D99 RID: 19865 RVA: 0x0018EEF8 File Offset: 0x0018D0F8
	public void TryAddStars(int maxStars)
	{
		UIGrid component = base.GetComponent<UIGrid>();
		int num = this.stars.Length;
		if (component != null && num > 0 && num <= maxStars)
		{
			UISprite[] array = new UISprite[maxStars + 1];
			int depth = this.stars[num - 1].depth;
			for (int i = 0; i <= maxStars; i++)
			{
				if (i < num)
				{
					array[i] = this.stars[i];
				}
				else
				{
					GameObject gameObject = NGUITools.AddChild(base.gameObject, this.stars[0].gameObject);
					gameObject.transform.localScale = this.stars[0].transform.localScale;
					array[i] = gameObject.GetComponent<UISprite>();
					string name = gameObject.name;
					int num2 = name.IndexOfAny("0123456789".ToCharArray());
					if (num2 >= 0)
					{
						int num3 = Convert.ToInt32(name.Substring(num2, 1));
						gameObject.name = name.Substring(0, num2) + (num3 + i).ToString() + name.Substring(num2 + 1);
					}
				}
				UISprite[] componentsInChildren = array[i].GetComponentsInChildren<UISprite>();
				if (componentsInChildren.Length > 0)
				{
					List<UISprite> list = new List<UISprite>(componentsInChildren);
					list.Add(array[i]);
					list.Sort((UISprite x, UISprite y) => x.depth.CompareTo(y.depth));
					int j = 0;
					int count = list.Count;
					while (j < count)
					{
						list[j].depth = depth + (maxStars - i) * count + j;
						j++;
					}
				}
				else
				{
					array[i].depth = depth + (maxStars - i);
				}
			}
			this.stars = array;
		}
	}

	// Token: 0x06004D9A RID: 19866 RVA: 0x0018F0C4 File Offset: 0x0018D2C4
	public void SetStars(int num, int maxStars)
	{
		this.SetStars(num, maxStars, ((eItemRarity)num).GetColor());
	}

	// Token: 0x06004D9B RID: 19867 RVA: 0x0018F0D4 File Offset: 0x0018D2D4
	public void SetStars(int num)
	{
		this.SetStars(num, Mathf.Max(num, this.stars.Length - 1));
	}

	// Token: 0x06004D9C RID: 19868 RVA: 0x0018F0F0 File Offset: 0x0018D2F0
	private void SetColor(Color color)
	{
		foreach (UISprite uisprite in this.stars)
		{
			uisprite.color = color;
		}
	}

	// Token: 0x06004D9D RID: 19869 RVA: 0x0018F124 File Offset: 0x0018D324
	public void SetSpirit(SpiritInstance spirit)
	{
		this.SetStars(spirit.Model.rarity - 1, spirit.Model.MaxEvoRarity - 1, spirit.Model.RarityColor);
	}

	// Token: 0x06004D9E RID: 19870 RVA: 0x0018F15C File Offset: 0x0018D35C
	public static void SetupRarityForItem(ItemModel item, UIRarityStars rarityStars, UIRarityLabel rarityLabel, bool showMax)
	{
		bool flag = item.isVanity && rarityLabel != null;
		if (rarityStars != null)
		{
			rarityStars.gameObject.SetActive(!flag);
			if (!flag)
			{
				rarityStars.SetStars((int)item.rarity, (int)((!showMax) ? item.rarity : ((eItemRarity)item.MaxEvoRarity)));
			}
		}
		if (rarityLabel != null)
		{
			rarityLabel.gameObject.SetActive(flag);
			if (flag)
			{
				rarityLabel.SetupLabel(item.rarity);
			}
		}
	}

	// Token: 0x040051F5 RID: 20981
	public UISprite[] stars;

	// Token: 0x040051F6 RID: 20982
	private float _cellWidth;

	// Token: 0x040051F7 RID: 20983
	private int _startStarsLength;
}
