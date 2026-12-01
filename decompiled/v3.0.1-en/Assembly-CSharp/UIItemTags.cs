using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020009EC RID: 2540
public class UIItemTags : MonoBehaviour, ITooltippable<ItemInstance>, ITooltippable
{
	// Token: 0x17000CAA RID: 3242
	// (get) Token: 0x06004D8C RID: 19852 RVA: 0x0018EB28 File Offset: 0x0018CD28
	ItemInstance ITooltippable<ItemInstance>.TooltipData
	{
		get
		{
			return this._item;
		}
	}

	// Token: 0x06004D8D RID: 19853 RVA: 0x0018EB30 File Offset: 0x0018CD30
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x06004D8E RID: 19854 RVA: 0x0018EB34 File Offset: 0x0018CD34
	public void SetItem(ItemInstance item)
	{
		this._item = item;
		this.Cleanup();
		this.Setup(item.Model);
	}

	// Token: 0x06004D8F RID: 19855 RVA: 0x0018EB50 File Offset: 0x0018CD50
	private void Cleanup()
	{
		while (this._tagIcons.Count > 0)
		{
			GameObject gameObject = this._tagIcons[0];
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			this._tagIcons.RemoveAt(0);
		}
	}

	// Token: 0x06004D90 RID: 19856 RVA: 0x0018EBA0 File Offset: 0x0018CDA0
	private void Setup(ItemModel model)
	{
		List<ItemTagModel> allItemTags = model.GetAllItemTags();
		bool flag = allItemTags.Count > 0 && !model.IsMaterial;
		base.gameObject.SetActive(flag);
		if (flag)
		{
			if (this.header != null)
			{
				if (model.IsGem)
				{
					this.header.text = "ID_UI_TYPE:";
				}
				else
				{
					this.header.text = "ID_UI_SALVAGE:";
				}
			}
			foreach (ItemTagModel itemTag in allItemTags)
			{
				GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this._salvageTypeResource);
				ItemTagIcon component = gameObject.GetComponent<ItemTagIcon>();
				if (component != null)
				{
					component.SetItemTag(itemTag);
				}
				this._tagIcons.Add(gameObject);
			}
			this.grid.Reposition();
			if (this.widgetContainer != null)
			{
				this.widgetContainer.Center();
			}
		}
	}

	// Token: 0x06004D91 RID: 19857 RVA: 0x0018ECD8 File Offset: 0x0018CED8
	private void Awake()
	{
		string path = (this.iconSize != UIItemTags.eTagIconSize.Small) ? "UIPrefabs/General/Icon_SalvageType_Big" : "UIPrefabs/General/Icon_SalvageType";
		this._salvageTypeResource = Assets.Load<GameObject>(path);
	}

	// Token: 0x06004D92 RID: 19858 RVA: 0x0018ED0C File Offset: 0x0018CF0C
	private void OnDestroy()
	{
		Assets.Unload(this._salvageTypeResource);
	}

	// Token: 0x040051E7 RID: 20967
	public UILabel header;

	// Token: 0x040051E8 RID: 20968
	public UIGrid grid;

	// Token: 0x040051E9 RID: 20969
	public UIFusionWidgetContainer widgetContainer;

	// Token: 0x040051EA RID: 20970
	public UIItemTags.eTagIconSize iconSize;

	// Token: 0x040051EB RID: 20971
	private List<GameObject> _tagIcons = new List<GameObject>();

	// Token: 0x040051EC RID: 20972
	private GameObject _salvageTypeResource;

	// Token: 0x040051ED RID: 20973
	private ItemInstance _item;

	// Token: 0x020009ED RID: 2541
	public enum eTagIconSize
	{
		// Token: 0x040051EF RID: 20975
		Small,
		// Token: 0x040051F0 RID: 20976
		Large
	}
}
