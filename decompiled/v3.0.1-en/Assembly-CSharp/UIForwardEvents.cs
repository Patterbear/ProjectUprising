using System;
using UnityEngine;

// Token: 0x02000109 RID: 265
[AddComponentMenu("NGUI/Interaction/Forward Events (Legacy)")]
public class UIForwardEvents : MonoBehaviour
{
	// Token: 0x06000940 RID: 2368 RVA: 0x00053D98 File Offset: 0x00051F98
	private void OnHover(bool isOver)
	{
		if (this.onHover && this.target != null)
		{
			this.target.SendMessage("OnHover", isOver, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x00053DD0 File Offset: 0x00051FD0
	private void OnPress(bool pressed)
	{
		if (this.onPress && this.target != null)
		{
			this.target.SendMessage("OnPress", pressed, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000942 RID: 2370 RVA: 0x00053E08 File Offset: 0x00052008
	private void OnClick()
	{
		if (this.onClick && this.target != null)
		{
			this.target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x00053E38 File Offset: 0x00052038
	private void OnDoubleClick()
	{
		if (this.onDoubleClick && this.target != null)
		{
			this.target.SendMessage("OnDoubleClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000944 RID: 2372 RVA: 0x00053E68 File Offset: 0x00052068
	private void OnSelect(bool selected)
	{
		if (this.onSelect && this.target != null)
		{
			this.target.SendMessage("OnSelect", selected, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000945 RID: 2373 RVA: 0x00053EA0 File Offset: 0x000520A0
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag && this.target != null)
		{
			this.target.SendMessage("OnDrag", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000946 RID: 2374 RVA: 0x00053ED8 File Offset: 0x000520D8
	private void OnDrop(GameObject go)
	{
		if (this.onDrop && this.target != null)
		{
			this.target.SendMessage("OnDrop", go, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000947 RID: 2375 RVA: 0x00053F14 File Offset: 0x00052114
	private void OnSubmit()
	{
		if (this.onSubmit && this.target != null)
		{
			this.target.SendMessage("OnSubmit", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x00053F44 File Offset: 0x00052144
	private void OnScroll(float delta)
	{
		if (this.onScroll && this.target != null)
		{
			this.target.SendMessage("OnScroll", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000751 RID: 1873
	public GameObject target;

	// Token: 0x04000752 RID: 1874
	public bool onHover;

	// Token: 0x04000753 RID: 1875
	public bool onPress;

	// Token: 0x04000754 RID: 1876
	public bool onClick;

	// Token: 0x04000755 RID: 1877
	public bool onDoubleClick;

	// Token: 0x04000756 RID: 1878
	public bool onSelect;

	// Token: 0x04000757 RID: 1879
	public bool onDrag;

	// Token: 0x04000758 RID: 1880
	public bool onDrop;

	// Token: 0x04000759 RID: 1881
	public bool onSubmit;

	// Token: 0x0400075A RID: 1882
	public bool onScroll;
}
