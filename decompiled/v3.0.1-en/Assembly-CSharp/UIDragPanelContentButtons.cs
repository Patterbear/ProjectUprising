using System;
using UnityEngine;

// Token: 0x02000AED RID: 2797
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Panel Contents (Button)")]
public class UIDragPanelContentButtons : MonoBehaviour
{
	// Token: 0x0600558C RID: 21900 RVA: 0x001B8B2C File Offset: 0x001B6D2C
	private void Awake()
	{
		if (this.panel != null)
		{
			if (this.draggablePanel == null)
			{
				this.draggablePanel = this.panel.GetComponent<UIScrollView>();
				if (this.draggablePanel == null)
				{
					this.draggablePanel = this.panel.gameObject.AddComponent<UIScrollView>();
				}
			}
			this.panel = null;
		}
	}

	// Token: 0x0600558D RID: 21901 RVA: 0x001B8B9C File Offset: 0x001B6D9C
	private void Start()
	{
		if (this.draggablePanel == null)
		{
			this.draggablePanel = NGUITools.FindInParents<UIScrollView>(base.gameObject);
		}
	}

	// Token: 0x0600558E RID: 21902 RVA: 0x001B8BCC File Offset: 0x001B6DCC
	private void OnPress(bool pressed)
	{
		if (pressed)
		{
			this._hasBeenDragged = false;
		}
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Press(pressed);
			if (!pressed && !this._hasBeenDragged && this.messageTarget != null)
			{
				this.messageTarget.SendMessage(this.onSelectedMessage, base.gameObject, SendMessageOptions.DontRequireReceiver);
			}
		}
	}

	// Token: 0x0600558F RID: 21903 RVA: 0x001B8C58 File Offset: 0x001B6E58
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this._hasBeenDragged = true;
			this.draggablePanel.Drag();
		}
	}

	// Token: 0x06005590 RID: 21904 RVA: 0x001B8CA4 File Offset: 0x001B6EA4
	private void OnScroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Scroll(delta);
		}
	}

	// Token: 0x04005A7C RID: 23164
	public UIScrollView draggablePanel;

	// Token: 0x04005A7D RID: 23165
	public string onSelectedMessage;

	// Token: 0x04005A7E RID: 23166
	public GameObject messageTarget;

	// Token: 0x04005A7F RID: 23167
	[SerializeField]
	[HideInInspector]
	private UIPanel panel;

	// Token: 0x04005A80 RID: 23168
	private bool _hasBeenDragged;
}
