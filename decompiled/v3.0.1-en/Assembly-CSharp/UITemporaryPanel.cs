using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B20 RID: 2848
public class UITemporaryPanel : UIPanel
{
	// Token: 0x0600570B RID: 22283 RVA: 0x001C0758 File Offset: 0x001BE958
	public List<UIPanel> GetPanels()
	{
		List<UIPanel> list = new List<UIPanel>();
		foreach (UITemporaryPanel.ElementInfo elementInfo in this._elementToInfo.Values)
		{
			list.Add(elementInfo.panel);
		}
		return list;
	}

	// Token: 0x0600570C RID: 22284 RVA: 0x001C07D0 File Offset: 0x001BE9D0
	public static UITemporaryPanel CreateTemporaryPanel()
	{
		UITemporaryPanel uitemporaryPanel = NGUITools.AddChild<UITemporaryPanel>(UIHierarchyHelper.Instance.hudStaticContainer);
		UIHierarchyHelper.Instance.Place(uitemporaryPanel.gameObject, UIHierarchyHelper.eUIType.NewPanel, null);
		uitemporaryPanel.depth = uitemporaryPanel.currentDepth;
		return uitemporaryPanel;
	}

	// Token: 0x0600570D RID: 22285 RVA: 0x001C0814 File Offset: 0x001BEA14
	public void AddChild(GameObject child)
	{
		if (child != null)
		{
			UITemporaryPanel.ElementInfo elementInfo = new UITemporaryPanel.ElementInfo();
			elementInfo.panel = child.GetComponent<UIPanel>();
			UIPanel uipanel = null;
			if (elementInfo.panel == null)
			{
				elementInfo.wasAdded = true;
				uipanel = NGUITools.FindInParents<UIPanel>(child);
				elementInfo.panel = child.AddComponent<UIPanel>();
			}
			else
			{
				elementInfo.previousDepth = elementInfo.panel.depth;
			}
			elementInfo.panel.depth = ++this.currentDepth;
			this._elementToInfo[child] = elementInfo;
			this.CheckParentInChildren(child);
			if (uipanel)
			{
				uipanel.RebuildAllDrawCalls();
			}
			else
			{
				elementInfo.panel.RebuildAllDrawCalls();
			}
		}
	}

	// Token: 0x0600570E RID: 22286 RVA: 0x001C08D4 File Offset: 0x001BEAD4
	public void RemoveChild(GameObject child)
	{
		if (child != null && this._elementToInfo.ContainsKey(child))
		{
			if (this._elementToInfo[child].wasAdded)
			{
				UnityEngine.Object.Destroy(this._elementToInfo[child].panel);
			}
			else
			{
				this._elementToInfo[child].panel.depth = this._elementToInfo[child].previousDepth;
			}
			this.CheckParentInChildren(child);
			this._elementToInfo.Remove(child);
		}
	}

	// Token: 0x0600570F RID: 22287 RVA: 0x001C096C File Offset: 0x001BEB6C
	public void Dispose()
	{
		if (!this._isDestroyed)
		{
			this._isDestroyed = true;
			foreach (GameObject gameObject in this._elementToInfo.Keys)
			{
				if (!(gameObject == null))
				{
					if (this._elementToInfo[gameObject].wasAdded)
					{
						UnityEngine.Object.Destroy(this._elementToInfo[gameObject].panel);
					}
					else
					{
						this._elementToInfo[gameObject].panel.depth = this._elementToInfo[gameObject].previousDepth;
					}
				}
			}
			base.StartCoroutine(this.Cleanup());
		}
	}

	// Token: 0x06005710 RID: 22288 RVA: 0x001C0A58 File Offset: 0x001BEC58
	private void OnDestroy()
	{
	}

	// Token: 0x06005711 RID: 22289 RVA: 0x001C0A5C File Offset: 0x001BEC5C
	private IEnumerator Cleanup()
	{
		yield return new WaitForEndOfFrame();
		foreach (GameObject go in this._elementToInfo.Keys)
		{
			if (go != null)
			{
				this.CheckParentInChildren(go);
			}
		}
		UIPanel.list.Sort(new Comparison<UIPanel>(UIPanel.CompareFunc));
		Array.Sort<UIWidget>(NGUITools.FindActive<UIWidget>(), new Comparison<UIWidget>(UIWidget.FullCompareFunc));
		for (int i = 0; i < UIPanel.list.Count; i++)
		{
			UIPanel.list[i].RebuildAllDrawCalls();
		}
		this._elementToInfo.Clear();
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x06005712 RID: 22290 RVA: 0x001C0A78 File Offset: 0x001BEC78
	private void CheckParentInChildren(GameObject go)
	{
		foreach (UIWidget uiwidget in go.GetComponentsInChildren<UIWidget>())
		{
			uiwidget.ParentHasChanged();
		}
	}

	// Token: 0x06005713 RID: 22291 RVA: 0x001C0AAC File Offset: 0x001BECAC
	public void InvalidateAll()
	{
		foreach (UITemporaryPanel.ElementInfo elementInfo in this._elementToInfo.Values)
		{
			if (elementInfo.panel != null)
			{
				elementInfo.panel.Invalidate(true);
			}
		}
	}

	// Token: 0x04005BC1 RID: 23489
	private Dictionary<GameObject, UITemporaryPanel.ElementInfo> _elementToInfo = new Dictionary<GameObject, UITemporaryPanel.ElementInfo>();

	// Token: 0x04005BC2 RID: 23490
	private int currentDepth = 100;

	// Token: 0x04005BC3 RID: 23491
	private bool _isDestroyed;

	// Token: 0x02000B21 RID: 2849
	private class ElementInfo
	{
		// Token: 0x04005BC4 RID: 23492
		public bool wasAdded;

		// Token: 0x04005BC5 RID: 23493
		public UIPanel panel;

		// Token: 0x04005BC6 RID: 23494
		public int previousDepth;
	}
}
