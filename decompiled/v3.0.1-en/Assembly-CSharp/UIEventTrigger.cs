using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000108 RID: 264
[AddComponentMenu("NGUI/Interaction/Event Trigger")]
public class UIEventTrigger : MonoBehaviour
{
	// Token: 0x06000938 RID: 2360 RVA: 0x00053BCC File Offset: 0x00051DCC
	private void OnHover(bool isOver)
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		if (isOver)
		{
			EventDelegate.Execute(this.onHoverOver);
		}
		else
		{
			EventDelegate.Execute(this.onHoverOut);
		}
		UIEventTrigger.current = null;
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x00053C18 File Offset: 0x00051E18
	private void OnPress(bool pressed)
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		if (pressed)
		{
			EventDelegate.Execute(this.onPress);
		}
		else
		{
			EventDelegate.Execute(this.onRelease);
		}
		UIEventTrigger.current = null;
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x00053C64 File Offset: 0x00051E64
	private void OnSelect(bool selected)
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		if (selected)
		{
			EventDelegate.Execute(this.onSelect);
		}
		else
		{
			EventDelegate.Execute(this.onDeselect);
		}
		UIEventTrigger.current = null;
	}

	// Token: 0x0600093B RID: 2363 RVA: 0x00053CB0 File Offset: 0x00051EB0
	private void OnClick()
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onClick);
		UIEventTrigger.current = null;
	}

	// Token: 0x0600093C RID: 2364 RVA: 0x00053CE8 File Offset: 0x00051EE8
	private void OnDoubleClick()
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDoubleClick);
		UIEventTrigger.current = null;
	}

	// Token: 0x0600093D RID: 2365 RVA: 0x00053D20 File Offset: 0x00051F20
	private void OnDragOver(GameObject go)
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragOver);
		UIEventTrigger.current = null;
	}

	// Token: 0x0600093E RID: 2366 RVA: 0x00053D58 File Offset: 0x00051F58
	private void OnDragOut(GameObject go)
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragOut);
		UIEventTrigger.current = null;
	}

	// Token: 0x04000746 RID: 1862
	public static UIEventTrigger current;

	// Token: 0x04000747 RID: 1863
	public List<EventDelegate> onHoverOver = new List<EventDelegate>();

	// Token: 0x04000748 RID: 1864
	public List<EventDelegate> onHoverOut = new List<EventDelegate>();

	// Token: 0x04000749 RID: 1865
	public List<EventDelegate> onPress = new List<EventDelegate>();

	// Token: 0x0400074A RID: 1866
	public List<EventDelegate> onRelease = new List<EventDelegate>();

	// Token: 0x0400074B RID: 1867
	public List<EventDelegate> onSelect = new List<EventDelegate>();

	// Token: 0x0400074C RID: 1868
	public List<EventDelegate> onDeselect = new List<EventDelegate>();

	// Token: 0x0400074D RID: 1869
	public List<EventDelegate> onClick = new List<EventDelegate>();

	// Token: 0x0400074E RID: 1870
	public List<EventDelegate> onDoubleClick = new List<EventDelegate>();

	// Token: 0x0400074F RID: 1871
	public List<EventDelegate> onDragOver = new List<EventDelegate>();

	// Token: 0x04000750 RID: 1872
	public List<EventDelegate> onDragOut = new List<EventDelegate>();
}
