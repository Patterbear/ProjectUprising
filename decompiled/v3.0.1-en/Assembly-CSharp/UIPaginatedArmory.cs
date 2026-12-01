using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200092E RID: 2350
public class UIPaginatedArmory : PaginatedDisplay<int>
{
	// Token: 0x140000BC RID: 188
	// (add) Token: 0x060046D8 RID: 18136 RVA: 0x0016DE60 File Offset: 0x0016C060
	// (remove) Token: 0x060046D9 RID: 18137 RVA: 0x0016DE7C File Offset: 0x0016C07C
	public event Action onPageUpdated;

	// Token: 0x17000BCA RID: 3018
	// (get) Token: 0x060046DA RID: 18138 RVA: 0x0016DE98 File Offset: 0x0016C098
	public int CurrentItemID
	{
		get
		{
			return this._items[base.CurrentPage];
		}
	}

	// Token: 0x060046DB RID: 18139 RVA: 0x0016DEAC File Offset: 0x0016C0AC
	public void SetItems(List<int> items, bool resetPage = true, bool useAbilityOrdering = false)
	{
		this._items = items;
		this._useAbilityOrdering = useAbilityOrdering;
		base.SetTotalNumItems(this._items.Count);
		base.SetItemsPerPage((!useAbilityOrdering) ? 6 : 1);
		if (resetPage)
		{
			base.SetCurrentPage(0, false);
		}
	}

	// Token: 0x17000BCB RID: 3019
	// (get) Token: 0x060046DC RID: 18140 RVA: 0x0016DEFC File Offset: 0x0016C0FC
	protected override string ItemPrefabName
	{
		get
		{
			return "UIPrefabs/Armory/Listed_GearSet_Container";
		}
	}

	// Token: 0x060046DD RID: 18141 RVA: 0x0016DF04 File Offset: 0x0016C104
	protected override void RequestPage(int page, Action<List<int>> onResponse)
	{
		page = Mathf.Min(page, base.MaxPage);
		if (this._useAbilityOrdering)
		{
			ArmoryMetaSetModel model = ArmoryMetaSetCatalog.Instance.GetModel(this._items[page]);
			onResponse(model.sets.ConvertAll<int>((ArmorySetModel m) => m.GetId()));
		}
		else
		{
			onResponse(this._items.GetRange(page * base.ItemsPerPage, Mathf.Min(base.ItemsPerPage, this._items.Count - page * base.ItemsPerPage)));
		}
	}

	// Token: 0x060046DE RID: 18142 RVA: 0x0016DFAC File Offset: 0x0016C1AC
	protected override void OnPageUpdated()
	{
		base.OnPageUpdated();
		UIRect[] componentsInChildren = this.grid.GetComponentsInChildren<UIRect>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].UpdateAnchors();
		}
		base.GetComponent<UIPanel>().IgnoreStatic(1);
		base.GetComponent<UIPanel>().Invalidate(true);
		if (this.onPageUpdated != null)
		{
			this.onPageUpdated();
		}
	}

	// Token: 0x04004C6A RID: 19562
	private List<int> _items;

	// Token: 0x04004C6B RID: 19563
	private bool _useAbilityOrdering;
}
