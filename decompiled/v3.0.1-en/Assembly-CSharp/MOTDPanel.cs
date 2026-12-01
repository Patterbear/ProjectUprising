using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A0C RID: 2572
public class MOTDPanel : MonoBehaviour
{
	// Token: 0x17000CC6 RID: 3270
	// (get) Token: 0x06004E65 RID: 20069 RVA: 0x00192FEC File Offset: 0x001911EC
	// (set) Token: 0x06004E66 RID: 20070 RVA: 0x00192FF4 File Offset: 0x001911F4
	public bool IsDoneLoading { get; private set; }

	// Token: 0x06004E67 RID: 20071 RVA: 0x00193000 File Offset: 0x00191200
	private void Start()
	{
		if (this.alphaTweenOnDoneLoading)
		{
			this.InitializeAlphaFadeIn();
		}
		this._manager = Hub.Instance.GetManager<DynamicEventManager>();
		this._manager.AddEventsFetchCallback(new EB.Action<DynamicEventData>(this.OnEventsFetched));
		this._manager.FetchEvents();
	}

	// Token: 0x06004E68 RID: 20072 RVA: 0x00193050 File Offset: 0x00191250
	private void Update()
	{
		this.RefreshPaginationIndex();
	}

	// Token: 0x06004E69 RID: 20073 RVA: 0x00193058 File Offset: 0x00191258
	private void InitializeAlphaFadeIn()
	{
		UIRect component = base.GetComponent<UIRect>();
		if (component != null)
		{
			component.alpha = 0f;
		}
		else
		{
			UnityEngine.Debug.LogWarning("Could not find UIRect alpha object for MOTD Fade in");
			this.alphaTweenOnDoneLoading = false;
		}
	}

	// Token: 0x06004E6A RID: 20074 RVA: 0x0019309C File Offset: 0x0019129C
	private void StartAlphaFadeIn()
	{
		TweenAlpha tweenAlpha = UITweener.Begin<TweenAlpha>(base.gameObject, 0.2f);
		tweenAlpha.from = 0f;
		tweenAlpha.to = 1f;
	}

	// Token: 0x06004E6B RID: 20075 RVA: 0x001930D0 File Offset: 0x001912D0
	public void RefreshPaginationIndex()
	{
		int childCount = this.newsTable.transform.childCount;
		float num = Mathf.Abs(Mathf.Clamp(this.newsScrollViewPanel.transform.localPosition.x, -1f * this.newsTable.cellWidth * (float)(childCount - 1), 0f));
		int num2 = 0;
		for (int i = 0; i < childCount; i++)
		{
			if (((float)i - 0.5f) * this.newsTable.cellWidth < num && num <= ((float)i + 0.5f) * this.newsTable.cellWidth)
			{
				num2 = i;
				break;
			}
		}
		if (num2 != this._currentPageOpen)
		{
			this.UpdatePagination(num2);
		}
	}

	// Token: 0x06004E6C RID: 20076 RVA: 0x00193190 File Offset: 0x00191390
	private void OnEventsFetched(DynamicEventData data)
	{
		if (this == null)
		{
			return;
		}
		this._manager.RemoveEventsFetchCallback(new EB.Action<DynamicEventData>(this.OnEventsFetched));
		this.newsScrollViewPanel.widgetsAreStatic = false;
		if (data != null)
		{
			for (int i = 0; i < data.Count; i++)
			{
				DynamicEventEntryData dynamicEventEntryData = data.Entries[i];
				if (dynamicEventEntryData.IsInMotd)
				{
					this.AddNewsItem(dynamicEventEntryData);
				}
			}
			if (this._numberOfTemplatesToLoad == 0)
			{
				this.OnAllNewsFinishedLoading();
			}
			this._doneCreatingTemplates = true;
			if (this.newsTable.transform.childCount > 1)
			{
				GameObject gameObject = this.paginationGrid.transform.GetChild(0).gameObject;
				for (int j = 0; j < this.newsTable.transform.childCount - 1; j++)
				{
					GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
					this.paginationGrid.AddChild(gameObject2.transform);
					gameObject2.transform.parent = this.paginationGrid.transform;
					gameObject2.transform.localScale = Vector3.one;
				}
				this.paginationGrid.Reposition();
				this.paginationTween.transform.position = this.paginationGrid.transform.GetChild(0).position;
				this.newsTable.Reposition();
			}
			if (this.newsTable.transform.childCount > 0)
			{
				this.newsScrollViewPanel.transform.localPosition = Vector3.zero;
			}
			if (this.isStandalone && this.shrinkModalIfNoAds && !this._hasSmallAds && this.BG_ModalFrameSprite != null)
			{
				if (this.smallAdContainer1 && this.smallAdContainer1.gameObject.transform.parent != null)
				{
					this.smallAdContainer1.gameObject.transform.parent.gameObject.SetActive(false);
				}
				if (this.smallAdContainer2 && this.smallAdContainer2.gameObject.transform.parent != null)
				{
					this.smallAdContainer2.gameObject.transform.parent.gameObject.SetActive(false);
				}
				this.BG_ModalFrameSprite.width = this.shrinkWidth;
			}
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject);
		new UIModalModel
		{
			visualStyle = eModalVisualStyle.GeneralConfirmation,
			textTitle = "ID_UI_ERROR_SERVER",
			textBody = "ID_UI_ERROR_MOTD_LOAD"
		}.CreateAndShow();
	}

	// Token: 0x06004E6D RID: 20077 RVA: 0x0019343C File Offset: 0x0019163C
	private void AddNewsItem(DynamicEventEntryData entryData)
	{
		Transform transform = null;
		if (entryData.Type == DynamicEventData.eEventType.NewsSmallAd)
		{
			if (this.smallAdContainer1 != null && this.smallAdContainer1.transform.childCount == 0)
			{
				transform = this.smallAdContainer1.transform;
				this._hasSmallAds = true;
			}
			else if (this.smallAdContainer2 != null && this.smallAdContainer2.transform.childCount == 0)
			{
				transform = this.smallAdContainer2.transform;
				this._hasSmallAds = true;
			}
		}
		else
		{
			transform = this.newsTable.transform;
		}
		if (transform == null)
		{
			return;
		}
		bool flag = entryData.Type == DynamicEventData.eEventType.NewsSmallAd || transform.childCount == 0;
		if (flag)
		{
			this._numberOfTemplatesToLoad++;
		}
		UINewsTemplate uinewsTemplate = UINewsTemplate.Create(entryData, (!flag) ? null : new System.Action(this.OnNewsTemplateDoneLoading));
		uinewsTemplate.transform.parent = transform;
		uinewsTemplate.transform.localScale = Vector3.one;
		uinewsTemplate.transform.localPosition = Vector3.zero;
		if (entryData.Type != DynamicEventData.eEventType.NewsSmallAd)
		{
			this.newsTable.Reposition();
		}
	}

	// Token: 0x06004E6E RID: 20078 RVA: 0x0019357C File Offset: 0x0019177C
	private void OnNewsTemplateDoneLoading()
	{
		if (this == null)
		{
			return;
		}
		this._numberOfTemplatesToLoad--;
		if (this._numberOfTemplatesToLoad == 0 && this._doneCreatingTemplates)
		{
			this.OnAllNewsFinishedLoading();
		}
	}

	// Token: 0x06004E6F RID: 20079 RVA: 0x001935B8 File Offset: 0x001917B8
	private void OnAllNewsFinishedLoading()
	{
		base.StartCoroutine(this.WaitForTopOfHud());
	}

	// Token: 0x06004E70 RID: 20080 RVA: 0x001935C8 File Offset: 0x001917C8
	private IEnumerator WaitForTopOfHud()
	{
		while (this.waitForNoWindows && !UIWindowingSystem.Instance.HudOnTop())
		{
			yield return null;
		}
		this.IsDoneLoading = true;
		if (this.DoneLoading != null)
		{
			this.DoneLoading();
		}
		this.RepositionChildren();
		if (this.alphaTweenOnDoneLoading)
		{
			this.StartAlphaFadeIn();
		}
		yield break;
	}

	// Token: 0x06004E71 RID: 20081 RVA: 0x001935E4 File Offset: 0x001917E4
	private void RepositionChildren()
	{
		this.newsScrollViewPanel.UpdateAnchors();
		TweenAlpha.Begin(this.newsScrollViewPanel.gameObject, 0.5f, 1f);
		this.newsScrollViewPanel.widgetsAreStatic = true;
		this.newsTable.GetComponent<UICenterOnChild>().enabled = true;
	}

	// Token: 0x06004E72 RID: 20082 RVA: 0x00193634 File Offset: 0x00191834
	private void UpdatePagination(int paginationIndex)
	{
		if (paginationIndex != this._currentPageOpen)
		{
			this._currentPageOpen = paginationIndex;
			base.StartCoroutine(this.RepositionSprite());
		}
	}

	// Token: 0x06004E73 RID: 20083 RVA: 0x00193664 File Offset: 0x00191864
	private IEnumerator RepositionSprite()
	{
		this.paginationTween.PlayForward();
		while (this.paginationTween.tweenFactor < 1f)
		{
			yield return null;
		}
		this.paginationTween.transform.position = this.paginationGrid.transform.GetChild(this._currentPageOpen).position;
		this.paginationTween.PlayReverse();
		yield break;
	}

	// Token: 0x040052B2 RID: 21170
	public bool waitForNoWindows = true;

	// Token: 0x040052B3 RID: 21171
	public GameObject smallAdContainer1;

	// Token: 0x040052B4 RID: 21172
	public GameObject smallAdContainer2;

	// Token: 0x040052B5 RID: 21173
	public UIGrid paginationGrid;

	// Token: 0x040052B6 RID: 21174
	public UITweener paginationTween;

	// Token: 0x040052B7 RID: 21175
	public UIPanel newsScrollViewPanel;

	// Token: 0x040052B8 RID: 21176
	public UIGrid newsTable;

	// Token: 0x040052B9 RID: 21177
	public bool alphaTweenOnDoneLoading;

	// Token: 0x040052BA RID: 21178
	public bool isStandalone;

	// Token: 0x040052BB RID: 21179
	public bool shrinkModalIfNoAds;

	// Token: 0x040052BC RID: 21180
	public int shrinkWidth = 979;

	// Token: 0x040052BD RID: 21181
	public UISprite BG_ModalFrameSprite;

	// Token: 0x040052BE RID: 21182
	public System.Action DoneLoading;

	// Token: 0x040052BF RID: 21183
	private int _numberOfTemplatesToLoad;

	// Token: 0x040052C0 RID: 21184
	private bool _doneCreatingTemplates;

	// Token: 0x040052C1 RID: 21185
	private bool _hasSmallAds;

	// Token: 0x040052C2 RID: 21186
	private int _currentPageOpen;

	// Token: 0x040052C3 RID: 21187
	private DynamicEventManager _manager;
}
