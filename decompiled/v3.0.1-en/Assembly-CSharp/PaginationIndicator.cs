using System;
using UnityEngine;

// Token: 0x02000A42 RID: 2626
public class PaginationIndicator : MonoBehaviour
{
	// Token: 0x17000CFA RID: 3322
	// (get) Token: 0x06005005 RID: 20485 RVA: 0x0019B22C File Offset: 0x0019942C
	private bool ShouldDisplayText
	{
		get
		{
			return this._numPages > 10 && this.pageXOfYLabel != null;
		}
	}

	// Token: 0x06005006 RID: 20486 RVA: 0x0019B24C File Offset: 0x0019944C
	private void Awake()
	{
		UIGrid uigrid = this.grid;
		uigrid.onReposition = (UIGrid.OnReposition)Delegate.Combine(uigrid.onReposition, new UIGrid.OnReposition(this.grid.transform.parent.GetComponentInChildren<UIRectContainer>().ForceRefreshBounds));
	}

	// Token: 0x06005007 RID: 20487 RVA: 0x0019B294 File Offset: 0x00199494
	public void SetNumPages(int numPages)
	{
		this._numPages = numPages;
		base.GetComponent<UIRect>().alpha = ((numPages <= 0) ? 0f : 1f);
		if (this.pageXOfYLabel != null)
		{
			NGUITools.SetActive(this.pageXOfYLabel.gameObject, this.ShouldDisplayText);
		}
		NGUITools.SetActive(this.grid.gameObject, !this.ShouldDisplayText);
		if (numPages <= 10 || this.pageXOfYLabel == null)
		{
			int num = Mathf.Max(numPages, this.grid.transform.childCount);
			UISprite component = this.pageSlot.transform.GetChild(0).GetComponent<UISprite>();
			float alpha = component.alpha;
			component.alpha = 0f;
			for (int i = 0; i < num; i++)
			{
				if (i < numPages)
				{
					if (i >= this.grid.transform.childCount)
					{
						NGUITools.AddChild(this.grid.gameObject, this.pageSlot);
					}
					else
					{
						this.grid.transform.GetChild(i).gameObject.SetActive(true);
					}
				}
				else if (i < this.grid.transform.childCount)
				{
					this.grid.transform.GetChild(i).gameObject.SetActive(false);
				}
			}
			component.alpha = alpha;
			this.grid.Reposition();
		}
		this.SetCurrentPage(Mathf.Min(this._currentPage, Mathf.Max(numPages - 1, 0)));
	}

	// Token: 0x06005008 RID: 20488 RVA: 0x0019B42C File Offset: 0x0019962C
	public void SetCurrentPage(int page)
	{
		if (page != this._currentPage)
		{
			if (!this.ShouldDisplayText)
			{
				if (this.grid.transform.childCount > this._currentPage)
				{
					TweenAlpha.Begin(this.grid.transform.GetChild(this._currentPage).GetChild(0).gameObject, 0.2f, 0f);
				}
				TweenAlpha.Begin(this.grid.transform.GetChild(page).GetChild(0).gameObject, 0.2f, 1f);
			}
			this._currentPage = page;
		}
		if (this.ShouldDisplayText)
		{
			this.pageXOfYLabel.LiteralText = string.Format(GlobalStringData.GetLocalizedString("ID_UIPREFAB_PAGEINDEX", true), page + 1, this._numPages);
		}
	}

	// Token: 0x0400549F RID: 21663
	private const int MaximumDotPages = 10;

	// Token: 0x040054A0 RID: 21664
	public UIGrid grid;

	// Token: 0x040054A1 RID: 21665
	public GameObject pageSlot;

	// Token: 0x040054A2 RID: 21666
	public UILabel pageXOfYLabel;

	// Token: 0x040054A3 RID: 21667
	private int _currentPage;

	// Token: 0x040054A4 RID: 21668
	private int _numPages = 1;
}
