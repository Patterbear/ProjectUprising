using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A3E RID: 2622
public abstract class PaginatedDisplay<T> : MonoBehaviour
{
	// Token: 0x17000CF2 RID: 3314
	// (get) Token: 0x06004FD9 RID: 20441 RVA: 0x0019AB08 File Offset: 0x00198D08
	// (set) Token: 0x06004FDA RID: 20442 RVA: 0x0019AB10 File Offset: 0x00198D10
	public int CurrentPage { get; private set; }

	// Token: 0x17000CF3 RID: 3315
	// (get) Token: 0x06004FDB RID: 20443 RVA: 0x0019AB1C File Offset: 0x00198D1C
	// (set) Token: 0x06004FDC RID: 20444 RVA: 0x0019AB24 File Offset: 0x00198D24
	private protected int MaxPage { protected get; private set; }

	// Token: 0x17000CF4 RID: 3316
	// (get) Token: 0x06004FDD RID: 20445 RVA: 0x0019AB30 File Offset: 0x00198D30
	// (set) Token: 0x06004FDE RID: 20446 RVA: 0x0019AB38 File Offset: 0x00198D38
	private protected int TotalItems { protected get; private set; }

	// Token: 0x17000CF5 RID: 3317
	// (get) Token: 0x06004FDF RID: 20447 RVA: 0x0019AB44 File Offset: 0x00198D44
	// (set) Token: 0x06004FE0 RID: 20448 RVA: 0x0019AB4C File Offset: 0x00198D4C
	private protected int ItemsPerPage { protected get; private set; }

	// Token: 0x17000CF6 RID: 3318
	// (get) Token: 0x06004FE1 RID: 20449 RVA: 0x0019AB58 File Offset: 0x00198D58
	public virtual bool ShouldUseLoadingSpinner
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CF7 RID: 3319
	// (get) Token: 0x06004FE2 RID: 20450
	protected abstract string ItemPrefabName { get; }

	// Token: 0x06004FE3 RID: 20451 RVA: 0x0019AB5C File Offset: 0x00198D5C
	public int GetPageForIndex(int index)
	{
		return index / this.ItemsPerPage;
	}

	// Token: 0x06004FE4 RID: 20452 RVA: 0x0019AB68 File Offset: 0x00198D68
	public void GoToPreviousPage()
	{
		this.SetCurrentPage(this.CurrentPage - 1, false);
	}

	// Token: 0x06004FE5 RID: 20453 RVA: 0x0019AB7C File Offset: 0x00198D7C
	public void GoToNextPage()
	{
		this.SetCurrentPage(this.CurrentPage + 1, false);
	}

	// Token: 0x06004FE6 RID: 20454 RVA: 0x0019AB90 File Offset: 0x00198D90
	public void GoToTop()
	{
		this.SetCurrentPage(0, false);
	}

	// Token: 0x06004FE7 RID: 20455 RVA: 0x0019AB9C File Offset: 0x00198D9C
	public void SetItemsInPageFormat(string format)
	{
		this._itemsInPageFormat = format;
		this.UpdateLabels();
	}

	// Token: 0x06004FE8 RID: 20456 RVA: 0x0019ABAC File Offset: 0x00198DAC
	public void SetPageXOfYFormat(string format)
	{
		this._pagesFormat = format;
		this.UpdateLabels();
	}

	// Token: 0x06004FE9 RID: 20457 RVA: 0x0019ABBC File Offset: 0x00198DBC
	public void SetCurrentPage(int page, bool force = false)
	{
		if (page == 0 || (page > 0 && page <= this.MaxPage))
		{
			this.CurrentPage = page;
			this._currentRequest = new PaginatedDisplay<T>.Request();
			this.SetLoadingSpinner(true);
			PaginatedDisplay<T>.Request currentRequest = this._currentRequest;
			currentRequest.onRequestReturned = (System.Action<PaginatedDisplay<T>.Request>)Delegate.Combine(currentRequest.onRequestReturned, new System.Action<PaginatedDisplay<T>.Request>(this.OnRequestReturned));
			this.RequestPage(page, new System.Action<List<T>>(this._currentRequest.OnResponse));
		}
	}

	// Token: 0x06004FEA RID: 20458
	protected abstract void RequestPage(int page, System.Action<List<T>> onResponse);

	// Token: 0x06004FEB RID: 20459 RVA: 0x0019AC3C File Offset: 0x00198E3C
	protected void SetTotalNumItems(int totalItems)
	{
		this.TotalItems = totalItems;
		this.InternalUpdateValues();
	}

	// Token: 0x06004FEC RID: 20460 RVA: 0x0019AC4C File Offset: 0x00198E4C
	protected void SetItemsPerPage(int itemsPerPage)
	{
		this.ItemsPerPage = itemsPerPage;
		this.InternalUpdateValues();
	}

	// Token: 0x06004FED RID: 20461 RVA: 0x0019AC5C File Offset: 0x00198E5C
	protected virtual void UpdateValues()
	{
	}

	// Token: 0x06004FEE RID: 20462 RVA: 0x0019AC60 File Offset: 0x00198E60
	protected virtual string GetLocalizedErrorString()
	{
		return null;
	}

	// Token: 0x06004FEF RID: 20463 RVA: 0x0019AC64 File Offset: 0x00198E64
	private void InternalUpdateValues()
	{
		if (this.ItemsPerPage == 0)
		{
			this.MaxPage = 0;
		}
		else
		{
			this.MaxPage = this.TotalItems / this.ItemsPerPage + ((this.TotalItems % this.ItemsPerPage != 0) ? 0 : -1);
		}
		this._hasCompletedFirstLoad = true;
		this.UpdateValues();
	}

	// Token: 0x06004FF0 RID: 20464 RVA: 0x0019ACC4 File Offset: 0x00198EC4
	private void OnRequestReturned(PaginatedDisplay<T>.Request request)
	{
		if (this != null)
		{
			if (request == this._currentRequest)
			{
				this.SetEntries(request.Entries);
			}
			else
			{
				this.SetLoadingSpinner(false);
			}
		}
	}

	// Token: 0x06004FF1 RID: 20465 RVA: 0x0019AD04 File Offset: 0x00198F04
	private void SetEntries(List<T> entries)
	{
		this.numItemsInPageCurrent = ((entries != null) ? entries.Count : 0);
		if (this.numItemsInPageCurrent > 0)
		{
			entries.RemoveAll((T t) => t == null);
		}
		this.SetLoadingSpinner(false);
		if (this.numItemsInPageCurrent == 0 && this.leaderboardsUnavailableLabel != null)
		{
			this.leaderboardsUnavailableLabel.gameObject.SetActive(true);
			this.leaderboardsUnavailableLabel.LiteralText = this.GetLocalizedErrorString();
		}
		for (int i = 0; i < this.numItemsInPageCurrent; i++)
		{
			if (this._items.Count == i)
			{
				GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this._itemPrefab);
				this._items.Add(gameObject.GetComponent<PaginatedItem<T>>());
				this.grid.AddChild(gameObject.transform);
				UIWidget component = gameObject.GetComponent<UIWidget>();
				if (component != null && this.scrollView != null)
				{
					component.width = Mathf.RoundToInt(this.scrollView.panel.width);
				}
			}
			this._items[i].gameObject.SetActive(true);
			this._items[i].SetData(entries[i]);
		}
		if (this._items.Count > this.numItemsInPageCurrent)
		{
			for (int j = this.numItemsInPageCurrent; j < this._items.Count; j++)
			{
				if (this._items[j] != null)
				{
					this._items[j].gameObject.SetActive(false);
				}
			}
		}
		this.previousPageButton.isEnabled = (this.CurrentPage > 0);
		this.nextPageButton.isEnabled = (this.CurrentPage < this.MaxPage);
		if (this.topButton != null)
		{
			this.topButton.isEnabled = (this.CurrentPage > 0);
		}
		this.UpdateLabels();
		if (this.scrollView != null)
		{
			this.scrollView.ResetPosition();
		}
		this.OnPageUpdated();
	}

	// Token: 0x06004FF2 RID: 20466 RVA: 0x0019AF4C File Offset: 0x0019914C
	protected virtual void OnPageUpdated()
	{
	}

	// Token: 0x06004FF3 RID: 20467 RVA: 0x0019AF50 File Offset: 0x00199150
	private void Awake()
	{
		this.MaxPage = int.MaxValue;
		this._itemPrefab = Assets.Load<GameObject>(this.ItemPrefabName);
		this.SetItemsInPageFormat(GlobalStringData.GetLocalizedString("ID_UIPREFAB_NUMBERRANGE", true));
		this.SetPageXOfYFormat(GlobalStringData.GetLocalizedString("ID_UIPREFAB_PAGEINDEX", true));
	}

	// Token: 0x06004FF4 RID: 20468 RVA: 0x0019AF9C File Offset: 0x0019919C
	private void OnDestroy()
	{
		this._currentRequest = null;
		Assets.Unload(this._itemPrefab);
	}

	// Token: 0x06004FF5 RID: 20469 RVA: 0x0019AFB4 File Offset: 0x001991B4
	public void SetLoadingSpinner(bool show)
	{
		if (!this.ShouldUseLoadingSpinner)
		{
			return;
		}
		if (show)
		{
			SparxAPI.ShowLoadingSpinner();
		}
		else
		{
			SparxAPI.HideLoadingSpinner();
		}
		if (this.grid != null)
		{
			this.grid.gameObject.SetActive(!show);
		}
		if (this.leaderboardsUnavailableLabel != null && show)
		{
			this.leaderboardsUnavailableLabel.gameObject.SetActive(false);
		}
	}

	// Token: 0x06004FF6 RID: 20470 RVA: 0x0019B030 File Offset: 0x00199230
	private void UpdateLabels()
	{
		if (!string.IsNullOrEmpty(this._itemsInPageFormat) && this._hasCompletedFirstLoad)
		{
			this.itemsInPageLabel.LiteralText = string.Format(this._itemsInPageFormat, this.CurrentPage * this.ItemsPerPage + 1, this.CurrentPage * this.ItemsPerPage + this.numItemsInPageCurrent);
		}
		else
		{
			this.itemsInPageLabel.LiteralText = string.Empty;
		}
		if (!string.IsNullOrEmpty(this._pagesFormat) && this._hasCompletedFirstLoad)
		{
			this.pageNumberLabel.LiteralText = string.Format(this._pagesFormat, this.CurrentPage + 1, this.MaxPage + 1);
		}
		else
		{
			this.pageNumberLabel.LiteralText = string.Empty;
		}
	}

	// Token: 0x04005487 RID: 21639
	public UIButton previousPageButton;

	// Token: 0x04005488 RID: 21640
	public UIButton nextPageButton;

	// Token: 0x04005489 RID: 21641
	public UIButton topButton;

	// Token: 0x0400548A RID: 21642
	public UIGrid grid;

	// Token: 0x0400548B RID: 21643
	public UIScrollView scrollView;

	// Token: 0x0400548C RID: 21644
	public UILabel leaderboardsUnavailableLabel;

	// Token: 0x0400548D RID: 21645
	public UILabel itemsInPageLabel;

	// Token: 0x0400548E RID: 21646
	public UILabel pageNumberLabel;

	// Token: 0x0400548F RID: 21647
	private int numItemsInPageCurrent;

	// Token: 0x04005490 RID: 21648
	private string _itemsInPageFormat = string.Empty;

	// Token: 0x04005491 RID: 21649
	private string _pagesFormat = string.Empty;

	// Token: 0x04005492 RID: 21650
	private bool _hasCompletedFirstLoad;

	// Token: 0x04005493 RID: 21651
	private GameObject _itemPrefab;

	// Token: 0x04005494 RID: 21652
	private List<PaginatedItem<T>> _items = new List<PaginatedItem<T>>();

	// Token: 0x04005495 RID: 21653
	private PaginatedDisplay<T>.Request _currentRequest;

	// Token: 0x02000A3F RID: 2623
	private class Request
	{
		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06004FF9 RID: 20473 RVA: 0x0019B124 File Offset: 0x00199324
		// (set) Token: 0x06004FFA RID: 20474 RVA: 0x0019B12C File Offset: 0x0019932C
		public List<T> Entries { get; private set; }

		// Token: 0x06004FFB RID: 20475 RVA: 0x0019B138 File Offset: 0x00199338
		public void OnResponse(List<T> entries)
		{
			this.Entries = entries;
			if (this.onRequestReturned != null)
			{
				this.onRequestReturned(this);
			}
		}

		// Token: 0x0400549B RID: 21659
		public System.Action<PaginatedDisplay<T>.Request> onRequestReturned;
	}
}
