using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200092D RID: 2349
public class UIListedArmory : PaginatedItem<int>
{
	// Token: 0x060046D2 RID: 18130 RVA: 0x0016D9DC File Offset: 0x0016BBDC
	private void Awake()
	{
		this.rarityStars = new List<UISprite>
		{
			this.rarityStar
		};
		this.rarityLabels = new List<UILabel>
		{
			this.rarityLabel
		};
	}

	// Token: 0x060046D3 RID: 18131 RVA: 0x0016DA1C File Offset: 0x0016BC1C
	private void Start()
	{
		this._parentArmory = base.GetComponentInParent<UIArmory>();
	}

	// Token: 0x060046D4 RID: 18132 RVA: 0x0016DA2C File Offset: 0x0016BC2C
	public void GoToDetails()
	{
		if (this._item.Type != ArmorySetModel.eArmorySetType.Ability && (this._parentArmory == null || this._parentArmory.DoneClaimingRewards))
		{
			UIArmoryDetails.OpenAtMetaSet(this._item.MetaSet);
		}
	}

	// Token: 0x060046D5 RID: 18133 RVA: 0x0016DA7C File Offset: 0x0016BC7C
	public override void SetData(int item)
	{
		this._item = (ModelLoader.Instance.GetDataModel<BaseDataModel>(item) as IDisplayableArmoryItem);
		if (this.nameLabel != null)
		{
			this.nameLabel.text = this._item.DisplayName;
		}
		bool flag = this._item.Type == ArmorySetModel.eArmorySetType.Armor;
		NGUITools.SetActive(this.rarityStar.transform.parent.parent.gameObject, flag);
		if (this.rarityStar != null)
		{
			NGUITools.SetActive(this.rarityStar.transform.parent.parent.gameObject, flag);
			if (flag)
			{
				List<int> rarities = this._item.Rarities;
				int num = (rarities != null) ? rarities.Count : 0;
				if (num > 0)
				{
					rarities.Sort();
				}
				UIGrid component = this.rarityStar.transform.parent.parent.GetComponent<UIGrid>();
				if (component != null)
				{
					Transform child = component.transform.GetChild(0);
					for (int i = 0; i < num; i++)
					{
						if (i != 0)
						{
							if (component.transform.childCount > i)
							{
								component.transform.GetChild(i).gameObject.SetActive(true);
							}
							else
							{
								Transform transform = UnityEngine.Object.Instantiate<GameObject>(child.gameObject).transform;
								transform.parent = component.transform;
								transform.localScale = child.localScale;
								this.rarityStars.Add(transform.GetComponentInChildren<UISprite>());
								this.rarityLabels.Add(transform.GetComponentInChildren<UILabel>());
							}
						}
						eItemRarity eItemRarity = (eItemRarity)rarities[i];
						if (this.rarityLabels[i] != null)
						{
							this.rarityLabels[i].LiteralText = ((int)(eItemRarity + 1)).ToString();
						}
						if (this.rarityStars[i] != null)
						{
							this.rarityStars[i].spriteName = eItemRarity.GetFullStarSpriteName();
							this.rarityStars[i].color = ((!eItemRarity.UseCustomSettings()) ? eItemRarity.GetColor() : Color.white);
							this.rarityStars[i].UpdateAnchors();
						}
					}
					for (int j = num; j < component.transform.childCount; j++)
					{
						component.transform.GetChild(j).gameObject.SetActive(false);
					}
					component.Reposition();
					component.GetComponent<UIWidget>().UpdateAnchors();
				}
			}
		}
		ArmoryUtils.PopulateGridWithInstances(this._item, this.grid, ref this.icons, 5, false);
		for (int k = 0; k < this.icons.Length; k++)
		{
			if (this.icons[k] != null)
			{
				this.icons[k].onClick -= this.OnIconClick;
				this.icons[k].onClick += this.OnIconClick;
			}
		}
		if (this.grid != null)
		{
			this.grid.hideInactive = !flag;
			this.grid.Reposition();
			float num2 = (!flag) ? 1f : this.scaleForGear;
			this.grid.transform.localScale = new Vector3(num2, num2, 1f);
		}
		if (this.container != null)
		{
			this.container.ForceRefreshBounds();
		}
		UIRectContainer component2 = base.GetComponent<UIRectContainer>();
		if (component2 != null)
		{
			component2.ForceRefreshBounds();
		}
	}

	// Token: 0x060046D6 RID: 18134 RVA: 0x0016DE40 File Offset: 0x0016C040
	public void OnIconClick(BaseItemIcon icon)
	{
		if (this == null)
		{
			return;
		}
		this.GoToDetails();
	}

	// Token: 0x04004C5F RID: 19551
	public UILabel nameLabel;

	// Token: 0x04004C60 RID: 19552
	public UISprite rarityStar;

	// Token: 0x04004C61 RID: 19553
	public UILabel rarityLabel;

	// Token: 0x04004C62 RID: 19554
	public UIGrid grid;

	// Token: 0x04004C63 RID: 19555
	public float scaleForGear = 0.8f;

	// Token: 0x04004C64 RID: 19556
	public UIRectContainer container;

	// Token: 0x04004C65 RID: 19557
	private BaseItemIcon[] icons;

	// Token: 0x04004C66 RID: 19558
	private IDisplayableArmoryItem _item;

	// Token: 0x04004C67 RID: 19559
	private List<UISprite> rarityStars;

	// Token: 0x04004C68 RID: 19560
	private List<UILabel> rarityLabels;

	// Token: 0x04004C69 RID: 19561
	private UIArmory _parentArmory;
}
