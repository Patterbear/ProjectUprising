using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009DC RID: 2524
public class ItemTagTooltipController : TooltipController, ITooltipController<ItemInstance>, ITooltipController
{
	// Token: 0x06004CFB RID: 19707 RVA: 0x0018BF1C File Offset: 0x0018A11C
	public void SetTooltipData(ItemInstance item)
	{
		GameObject prefab = this.rowPrefab.Value as GameObject;
		List<ItemTagModel> allItemTags = item.Model.GetAllItemTags();
		for (int i = 0; i < allItemTags.Count; i++)
		{
			ItemTagIcon component = NGUITools.AddChild(this.grid.gameObject, prefab).GetComponent<ItemTagIcon>();
			component.SetItemTag(allItemTags[i]);
			if (i % 2 == 0 && component.background != null)
			{
				component.background.SetActive(false);
			}
		}
		this.grid.Reposition();
		this.container.ForceRefreshBounds();
	}

	// Token: 0x04005183 RID: 20867
	public UIGrid grid;

	// Token: 0x04005184 RID: 20868
	public UIRectContainer container;

	// Token: 0x04005185 RID: 20869
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference rowPrefab;
}
