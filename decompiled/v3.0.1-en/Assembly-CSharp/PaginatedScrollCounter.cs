using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000A3D RID: 2621
public class PaginatedScrollCounter : MonoBehaviour
{
	// Token: 0x140000DB RID: 219
	// (add) Token: 0x06004FCF RID: 20431 RVA: 0x0019A810 File Offset: 0x00198A10
	// (remove) Token: 0x06004FD0 RID: 20432 RVA: 0x0019A82C File Offset: 0x00198A2C
	public event Action<int> OnPageChanged;

	// Token: 0x17000CF1 RID: 3313
	// (get) Token: 0x06004FD1 RID: 20433 RVA: 0x0019A848 File Offset: 0x00198A48
	// (set) Token: 0x06004FD2 RID: 20434 RVA: 0x0019A850 File Offset: 0x00198A50
	public int NumPages { get; private set; }

	// Token: 0x06004FD3 RID: 20435 RVA: 0x0019A85C File Offset: 0x00198A5C
	private void Start()
	{
		int num = 0;
		foreach (object obj in this.pagesGrid.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.activeSelf)
			{
				num++;
			}
		}
		if (num > 1)
		{
			GameObject gameObject = this.dotsGrid.transform.GetChild(0).gameObject;
			for (int i = 0; i < num - 1; i++)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
				this.dotsGrid.AddChild(gameObject2.transform);
				gameObject2.transform.parent = this.dotsGrid.transform;
				gameObject2.transform.localScale = Vector3.one;
			}
			this.dotsGrid.Reposition();
			this.RefreshPaginationIndex();
			this.UpdatePagination(0);
		}
	}

	// Token: 0x06004FD4 RID: 20436 RVA: 0x0019A974 File Offset: 0x00198B74
	private void Update()
	{
		this.RefreshPaginationIndex();
	}

	// Token: 0x06004FD5 RID: 20437 RVA: 0x0019A97C File Offset: 0x00198B7C
	public void RefreshPaginationIndex()
	{
		int childCount = this.pagesGrid.transform.childCount;
		float num = Mathf.Abs(Mathf.Clamp(this.scrollViewPanel.transform.localPosition.x, -1f * this.pagesGrid.cellWidth * (float)(childCount - 1), 0f));
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < childCount; i++)
		{
			if (this.pagesGrid.transform.GetChild(i).gameObject.activeInHierarchy)
			{
				num3++;
				if (((float)num3 - 0.5f) * this.pagesGrid.cellWidth < num)
				{
					num2 = num3;
				}
			}
		}
		if (num2 != this._currentPageOpen || num3 != this.NumPages)
		{
			this.NumPages = num3;
			this.UpdatePagination(num2);
		}
	}

	// Token: 0x06004FD6 RID: 20438 RVA: 0x0019AA5C File Offset: 0x00198C5C
	private void UpdatePagination(int paginationIndex)
	{
		paginationIndex = Mathf.Clamp(paginationIndex, 0, this.dotsGrid.transform.childCount - 1);
		if (paginationIndex != this._currentPageOpen)
		{
			this._currentPageOpen = paginationIndex;
			if (this.OnPageChanged != null)
			{
				this.OnPageChanged(this._currentPageOpen);
			}
			base.StartCoroutine(this.RepositionSprite());
		}
	}

	// Token: 0x06004FD7 RID: 20439 RVA: 0x0019AAC0 File Offset: 0x00198CC0
	private IEnumerator RepositionSprite()
	{
		this.paginationTween.PlayForward();
		while (this.paginationTween.tweenFactor < 1f)
		{
			yield return null;
		}
		this.paginationTween.transform.position = this.dotsGrid.transform.GetChild(this._currentPageOpen).position;
		this.paginationTween.PlayReverse();
		yield break;
	}

	// Token: 0x04005480 RID: 21632
	public UIGrid dotsGrid;

	// Token: 0x04005481 RID: 21633
	public UIGrid pagesGrid;

	// Token: 0x04005482 RID: 21634
	public UITweener paginationTween;

	// Token: 0x04005483 RID: 21635
	public UIPanel scrollViewPanel;

	// Token: 0x04005484 RID: 21636
	private int _currentPageOpen = -1;
}
