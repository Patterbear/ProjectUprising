using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000AE6 RID: 2790
public class UICarousel : MonoBehaviour
{
	// Token: 0x17000DA5 RID: 3493
	// (get) Token: 0x0600555F RID: 21855 RVA: 0x001B7C10 File Offset: 0x001B5E10
	public List<CarouselPanel> Panels
	{
		get
		{
			return this.addedPanels;
		}
	}

	// Token: 0x17000DA6 RID: 3494
	// (get) Token: 0x06005560 RID: 21856 RVA: 0x001B7C18 File Offset: 0x001B5E18
	public int PanelCount
	{
		get
		{
			return this.addedPanels.Count;
		}
	}

	// Token: 0x06005561 RID: 21857 RVA: 0x001B7C28 File Offset: 0x001B5E28
	public void CenterOnItem(int index)
	{
		if (this.PanelCount <= 0)
		{
			return;
		}
		this._centerOn = (index % this.PanelCount + this.PanelCount) % this.PanelCount;
		this.scrollView.transform.localPosition = new Vector3(((float)(this.PanelCount - 1) / 2f - (float)this._centerOn) * this.grid.cellWidth, 0f, 0f);
	}

	// Token: 0x06005562 RID: 21858 RVA: 0x001B7CA0 File Offset: 0x001B5EA0
	private void Awake()
	{
		this.addedPanels.AddRange(this.grid.GetComponentsInChildren<CarouselPanel>());
	}

	// Token: 0x06005563 RID: 21859 RVA: 0x001B7CB8 File Offset: 0x001B5EB8
	private void Start()
	{
		if (this.isCenterOnChild)
		{
			UIScrollView uiscrollView = this.scrollView;
			uiscrollView.onDragFinished = (UIScrollView.OnDragNotification)Delegate.Combine(uiscrollView.onDragFinished, new UIScrollView.OnDragNotification(this.centerOnChild.Recenter));
			this.centerOnChild.onFinished = new SpringPanel.OnFinished(this.OnCenterOnChild);
		}
		else
		{
			this.ResetPosition();
		}
	}

	// Token: 0x06005564 RID: 21860 RVA: 0x001B7D20 File Offset: 0x001B5F20
	private void OnCenterOnChild()
	{
		if (this.onCenter != null)
		{
			CarouselPanel component = this.centerOnChild.centeredObject.GetComponent<CarouselPanel>();
			if (component != null)
			{
				this.onCenter(component);
			}
		}
	}

	// Token: 0x06005565 RID: 21861 RVA: 0x001B7D64 File Offset: 0x001B5F64
	public CarouselPanel GetCurrentPanel()
	{
		if (this.addedPanels.Count > 0)
		{
			int currentPanelIndex = this.GetCurrentPanelIndex();
			return this.addedPanels[currentPanelIndex];
		}
		return null;
	}

	// Token: 0x06005566 RID: 21862 RVA: 0x001B7D98 File Offset: 0x001B5F98
	public void ResetPosition()
	{
		this.scrollView.ResetPosition();
		this.grid.Reposition();
		if (this._centerOn >= 0)
		{
			this.scrollView.transform.localPosition = new Vector3(((float)(this.PanelCount - 1) / 2f - (float)this._centerOn) * this.grid.cellWidth, 0f, 0f);
			this._centerOn = -1;
		}
		else if ((float)this.grid.GetChildList().Count * this.grid.cellWidth > this.scrollView.panel.width)
		{
			float x = (float)this.grid.GetChildList().Count * this.grid.cellWidth / 2f - this.scrollView.panel.width / 2f;
			this.scrollView.GetComponent<SpringPanel>().target = new Vector3(x, 0f, 0f);
			this.scrollView.GetComponent<SpringPanel>().enabled = true;
		}
	}

	// Token: 0x06005567 RID: 21863 RVA: 0x001B7EB4 File Offset: 0x001B60B4
	public int GetCurrentPanelIndex()
	{
		int result = -1;
		if (this.addedPanels.Count > 0)
		{
			float cellWidth = this.grid.cellWidth;
			result = Mathf.Clamp(Mathf.RoundToInt(-this.scrollView.transform.localPosition.x / cellWidth), 0, this.addedPanels.Count - 1);
		}
		return result;
	}

	// Token: 0x06005568 RID: 21864 RVA: 0x001B7F18 File Offset: 0x001B6118
	public CarouselPanel AddPanel(CarouselPanelModel data)
	{
		return this.AddPanelAtIndex(data, this.addedPanels.Count);
	}

	// Token: 0x06005569 RID: 21865 RVA: 0x001B7F2C File Offset: 0x001B612C
	public CarouselPanel AddPanelAtBeginning(CarouselPanelModel data)
	{
		return this.AddPanelAtIndex(data, 0);
	}

	// Token: 0x0600556A RID: 21866 RVA: 0x001B7F38 File Offset: 0x001B6138
	public CarouselPanel AddPanelAtIndex(CarouselPanelModel model, int index)
	{
		index = Mathf.Clamp(index, 0, this.addedPanels.Count);
		model.Index = index;
		GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, Assets.Load<GameObject>(model.GetPrefabPath()));
		CarouselPanel component = gameObject.GetComponent<CarouselPanel>();
		component.SetData(this, model);
		this.addedPanels.Insert(index, component);
		gameObject.transform.SetSiblingIndex(index);
		this.grid.Reposition();
		return component;
	}

	// Token: 0x0600556B RID: 21867 RVA: 0x001B7FB0 File Offset: 0x001B61B0
	public void RemovePanelAtIndex(int index)
	{
		if (index >= this.addedPanels.Count)
		{
			return;
		}
		this.addedPanels.RemoveAt(index);
		Transform child = this.grid.transform.GetChild(index);
		child.transform.parent = null;
		UnityEngine.Object.Destroy(child.gameObject);
		this.grid.Reposition();
	}

	// Token: 0x0600556C RID: 21868 RVA: 0x001B8010 File Offset: 0x001B6210
	public void ClearAllPanels()
	{
		while (this.grid.transform.childCount > 0)
		{
			GameObject gameObject = this.grid.transform.GetChild(0).gameObject;
			gameObject.transform.parent = null;
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	// Token: 0x0600556D RID: 21869 RVA: 0x001B8064 File Offset: 0x001B6264
	public void OnInteract(CarouselPanelModel model)
	{
		if (this.onInteract != null)
		{
			this.onInteract(model);
		}
	}

	// Token: 0x0600556E RID: 21870 RVA: 0x001B8080 File Offset: 0x001B6280
	private void Update()
	{
		if (!this.isPressing && this.noncurrentPanelsScale != 1f)
		{
			float cellWidth = this.grid.cellWidth;
			for (int i = 0; i < this.addedPanels.Count; i++)
			{
				Transform transform = this.addedPanels[i].transform;
				float num = Mathf.Abs(transform.localPosition.x + this.scrollView.transform.localPosition.x);
				float num2 = Mathf.Clamp(1f + (this.noncurrentPanelsScale - 1f) * num / cellWidth, this.noncurrentPanelsScale, 1f);
				transform.localScale = new Vector3(num2, num2, transform.localScale.z);
			}
		}
	}

	// Token: 0x04005A48 RID: 23112
	public UIScrollView scrollView;

	// Token: 0x04005A49 RID: 23113
	public UICenterOnChild centerOnChild;

	// Token: 0x04005A4A RID: 23114
	public UIGrid grid;

	// Token: 0x04005A4B RID: 23115
	public bool isCenterOnChild = true;

	// Token: 0x04005A4C RID: 23116
	public bool isPressing;

	// Token: 0x04005A4D RID: 23117
	public System.Action<CarouselPanel> onCenter;

	// Token: 0x04005A4E RID: 23118
	public System.Action<CarouselPanelModel> onInteract;

	// Token: 0x04005A4F RID: 23119
	[Range(0f, 1f)]
	public float noncurrentPanelsScale;

	// Token: 0x04005A50 RID: 23120
	private int _centerOn = -1;

	// Token: 0x04005A51 RID: 23121
	private List<CarouselPanel> addedPanels = new List<CarouselPanel>();
}
