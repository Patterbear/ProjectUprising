using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009AB RID: 2475
public class GuildPaginatedUI : MonoBehaviour
{
	// Token: 0x140000CC RID: 204
	// (add) Token: 0x06004B04 RID: 19204 RVA: 0x00182D00 File Offset: 0x00180F00
	// (remove) Token: 0x06004B05 RID: 19205 RVA: 0x00182D1C File Offset: 0x00180F1C
	public event System.Action onElementsUpdated;

	// Token: 0x17000C55 RID: 3157
	// (get) Token: 0x06004B06 RID: 19206 RVA: 0x00182D38 File Offset: 0x00180F38
	// (set) Token: 0x06004B07 RID: 19207 RVA: 0x00182D40 File Offset: 0x00180F40
	public Hashtable Parameters { get; set; }

	// Token: 0x06004B08 RID: 19208 RVA: 0x00182D4C File Offset: 0x00180F4C
	public void Awake()
	{
		this.Parameters = new Hashtable();
	}

	// Token: 0x06004B09 RID: 19209 RVA: 0x00182D5C File Offset: 0x00180F5C
	public void Start()
	{
		this.scrollView.disableDragIfFits = true;
		this.UpdatePageCounter();
	}

	// Token: 0x06004B0A RID: 19210 RVA: 0x00182D70 File Offset: 0x00180F70
	public void OnLeftArrow()
	{
		this.DisplayPage(this._currentPageIndex - 1, false);
	}

	// Token: 0x06004B0B RID: 19211 RVA: 0x00182D84 File Offset: 0x00180F84
	public void OnRightArrow()
	{
		this.DisplayPage(this._currentPageIndex + 1, false);
	}

	// Token: 0x06004B0C RID: 19212 RVA: 0x00182D98 File Offset: 0x00180F98
	public void SetDataSource(IGuildPaginatedDataSource source)
	{
		this.InitDataSource(source);
		this.DisplayPage(0, true);
	}

	// Token: 0x06004B0D RID: 19213 RVA: 0x00182DAC File Offset: 0x00180FAC
	public void StartWithData(IGuildPaginatedDataSource source, int start, List<object> data)
	{
		this.InitDataSource(source);
		this._currentPageIndex = (int)Mathf.Floor((float)(start / this.resultsPerPage));
		this.SetResults(data);
	}

	// Token: 0x06004B0E RID: 19214 RVA: 0x00182DD4 File Offset: 0x00180FD4
	public void Clear()
	{
		this._paginatedElements.Clear();
		Queue<GameObject> queue = new Queue<GameObject>();
		foreach (object obj in this.resultsGrid.transform)
		{
			Transform transform = (Transform)obj;
			queue.Enqueue(transform.gameObject);
		}
		while (queue.Count > 0)
		{
			UnityEngine.Object.Destroy(queue.Dequeue());
		}
		this.scrollView.ResetPosition();
	}

	// Token: 0x06004B0F RID: 19215 RVA: 0x00182E88 File Offset: 0x00181088
	public void Reposition()
	{
		this.resultsGrid.Reposition();
		if (this.onElementsUpdated != null)
		{
			this.onElementsUpdated();
		}
	}

	// Token: 0x06004B10 RID: 19216 RVA: 0x00182EAC File Offset: 0x001810AC
	public void DisplayPage(int pageIndex, bool force = false)
	{
		if (this._dataSource == null)
		{
			return;
		}
		pageIndex = Mathf.Clamp(pageIndex, 0, this._pageCount - 1);
		int start = pageIndex * this.resultsPerPage;
		if (this._currentPageIndex != pageIndex || force)
		{
			this._currentPageIndex = pageIndex;
			if (this._dataSource.Count != 0)
			{
				SparxAPI.ShowLoadingSpinner();
				this._dataSource.GetEntries(start, this.resultsPerPage, new System.Action<List<object>>(this.SetResults));
			}
			else
			{
				this.Clear();
			}
		}
	}

	// Token: 0x06004B11 RID: 19217 RVA: 0x00182F38 File Offset: 0x00181138
	public void CenterOnElement(int index)
	{
		UICenterOnChild uicenterOnChild = this._paginatedElements[index].gameObject.AddComponent<UICenterOnChild>();
		uicenterOnChild.springStrength = 9999f;
		uicenterOnChild.Recenter();
		base.StartCoroutine(this.FixScrollPosition());
		uicenterOnChild.enabled = false;
	}

	// Token: 0x06004B12 RID: 19218 RVA: 0x00182F84 File Offset: 0x00181184
	public IEnumerator FixScrollPosition()
	{
		yield return null;
		this.scrollView.RestrictWithinBounds(true);
		yield break;
	}

	// Token: 0x06004B13 RID: 19219 RVA: 0x00182FA0 File Offset: 0x001811A0
	private void InitDataSource(IGuildPaginatedDataSource source)
	{
		if (this._dataSource != null)
		{
			this._dataSource.onDataSourceChanged -= this.OnDataSourceChanged;
		}
		this._dataSource = source;
		this._dataSource.onDataSourceChanged += this.OnDataSourceChanged;
		this._paginatedElements.Clear();
		this._pageCount = UIUtils.CeilOfDivision(this._dataSource.Count, this.resultsPerPage);
	}

	// Token: 0x06004B14 RID: 19220 RVA: 0x00183014 File Offset: 0x00181214
	private void SetResults(List<object> data)
	{
		SparxAPI.HideLoadingSpinner();
		if (this == null)
		{
			return;
		}
		GameObject gameObject = Assets.Load<GameObject>(this._dataSource.PrefabName);
		for (int i = 0; i < data.Count; i++)
		{
			ListedGuildPaginatedElement listedGuildPaginatedElement = (this._paginatedElements.Count <= i) ? null : this._paginatedElements[i];
			if (listedGuildPaginatedElement == null)
			{
				GameObject gameObject2 = NGUITools.AddChild(this.resultsGrid.gameObject, gameObject);
				listedGuildPaginatedElement = gameObject2.GetComponent<ListedGuildPaginatedElement>();
				this._paginatedElements.Add(listedGuildPaginatedElement);
			}
			NGUITools.SetActive(listedGuildPaginatedElement.gameObject, true);
			listedGuildPaginatedElement.AnchorToScrollView(this.scrollView);
			listedGuildPaginatedElement.paginator = this;
			listedGuildPaginatedElement.SetData(data[i]);
			this.resultsGrid.cellHeight = (float)(listedGuildPaginatedElement.anchorWidget.height + 5);
		}
		if (data.Count < this._paginatedElements.Count)
		{
			for (int j = data.Count; j < this._paginatedElements.Count; j++)
			{
				NGUITools.SetActive(this._paginatedElements[j].gameObject, false);
			}
		}
		Assets.Unload(gameObject);
		this.resultsGrid.Reposition();
		this.scrollView.ResetPosition();
		if (GuildUIController.Instance != null)
		{
			GuildUIController.Instance.UpdateExtraPanels();
		}
		this.UpdatePageCounter();
	}

	// Token: 0x06004B15 RID: 19221 RVA: 0x00183188 File Offset: 0x00181388
	private void OnDataSourceChanged()
	{
		this.DisplayPage(this._currentPageIndex, true);
	}

	// Token: 0x06004B16 RID: 19222 RVA: 0x00183198 File Offset: 0x00181398
	private void UpdatePageCounter()
	{
		int num = 0;
		if (this._dataSource != null)
		{
			num = this._dataSource.Count;
		}
		if (this.gridPageDisplay != null && this.leftArrow != null && this.rightArrow != null)
		{
			if (num > 0)
			{
				this._pageCount = UIUtils.CeilOfDivision(this._dataSource.Count, this.resultsPerPage);
				int num2 = this._currentPageIndex * this.resultsPerPage;
				int num3 = Mathf.Min(this.resultsPerPage, num - this._currentPageIndex * this.resultsPerPage);
				if (this.hideResultCount)
				{
					this.gridPageDisplay.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Results_Page_MultipleNoCount", true), num2 + 1, num2 + num3);
				}
				else
				{
					this.gridPageDisplay.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Results_Page_Multiple", true), num2 + 1, num2 + num3, num);
				}
				if (this._currentPageIndex == 0)
				{
					this.leftArrow.isEnabled = false;
				}
				else
				{
					this.leftArrow.isEnabled = true;
				}
				if (this._currentPageIndex >= this._pageCount - 1)
				{
					this.rightArrow.isEnabled = false;
				}
				else
				{
					this.rightArrow.isEnabled = true;
				}
			}
			else
			{
				this.gridPageDisplay.text = "ID_UI_NORESULTS";
				this.leftArrow.isEnabled = false;
				this.rightArrow.isEnabled = false;
			}
		}
	}

	// Token: 0x04004FF7 RID: 20471
	public UIScrollView scrollView;

	// Token: 0x04004FF8 RID: 20472
	public UIGrid resultsGrid;

	// Token: 0x04004FF9 RID: 20473
	public UILabel gridPageDisplay;

	// Token: 0x04004FFA RID: 20474
	public int yPadding = 20;

	// Token: 0x04004FFB RID: 20475
	public UIButton leftArrow;

	// Token: 0x04004FFC RID: 20476
	public UIButton rightArrow;

	// Token: 0x04004FFD RID: 20477
	public int resultsPerPage = 10;

	// Token: 0x04004FFE RID: 20478
	public bool hideResultCount;

	// Token: 0x04004FFF RID: 20479
	private GuildManager _guildManager;

	// Token: 0x04005000 RID: 20480
	private int _currentPageIndex;

	// Token: 0x04005001 RID: 20481
	private int _pageCount;

	// Token: 0x04005002 RID: 20482
	private IGuildPaginatedDataSource _dataSource;

	// Token: 0x04005003 RID: 20483
	private List<ListedGuildPaginatedElement> _paginatedElements = new List<ListedGuildPaginatedElement>();
}
