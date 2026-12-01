using System;
using UnityEngine;

// Token: 0x0200014E RID: 334
[AddComponentMenu("NGUI/Internal/Event Listener")]
public class UIEventListener : MonoBehaviour
{
	// Token: 0x06000BE4 RID: 3044 RVA: 0x0006A5D0 File Offset: 0x000687D0
	private void OnSubmit()
	{
		if (this.onSubmit != null)
		{
			this.onSubmit(base.gameObject);
		}
	}

	// Token: 0x06000BE5 RID: 3045 RVA: 0x0006A5F0 File Offset: 0x000687F0
	private void OnClick()
	{
		if (this.onClick != null)
		{
			this.onClick(base.gameObject);
		}
	}

	// Token: 0x06000BE6 RID: 3046 RVA: 0x0006A610 File Offset: 0x00068810
	private void OnDoubleClick()
	{
		if (this.onDoubleClick != null)
		{
			this.onDoubleClick(base.gameObject);
		}
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x0006A630 File Offset: 0x00068830
	private void OnHover(bool isOver)
	{
		if (this.onHover != null)
		{
			this.onHover(base.gameObject, isOver);
		}
	}

	// Token: 0x06000BE8 RID: 3048 RVA: 0x0006A650 File Offset: 0x00068850
	private void OnPress(bool isPressed)
	{
		if (this.onPress != null)
		{
			this.onPress(base.gameObject, isPressed);
		}
	}

	// Token: 0x06000BE9 RID: 3049 RVA: 0x0006A670 File Offset: 0x00068870
	private void OnSelect(bool selected)
	{
		if (this.onSelect != null)
		{
			this.onSelect(base.gameObject, selected);
		}
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x0006A690 File Offset: 0x00068890
	private void OnScroll(float delta)
	{
		if (this.onScroll != null)
		{
			this.onScroll(base.gameObject, delta);
		}
	}

	// Token: 0x06000BEB RID: 3051 RVA: 0x0006A6B0 File Offset: 0x000688B0
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag != null)
		{
			this.onDrag(base.gameObject, delta);
		}
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x0006A6D0 File Offset: 0x000688D0
	private void OnDragOver()
	{
		if (this.onDragOver != null)
		{
			this.onDragOver(base.gameObject);
		}
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x0006A6F0 File Offset: 0x000688F0
	private void OnDragOut()
	{
		if (this.onDragOut != null)
		{
			this.onDragOut(base.gameObject);
		}
	}

	// Token: 0x06000BEE RID: 3054 RVA: 0x0006A710 File Offset: 0x00068910
	private void OnDrop(GameObject go)
	{
		if (this.onDrop != null)
		{
			this.onDrop(base.gameObject, go);
		}
	}

	// Token: 0x06000BEF RID: 3055 RVA: 0x0006A730 File Offset: 0x00068930
	private void OnKey(KeyCode key)
	{
		if (this.onKey != null)
		{
			this.onKey(base.gameObject, key);
		}
	}

	// Token: 0x06000BF0 RID: 3056 RVA: 0x0006A750 File Offset: 0x00068950
	public static UIEventListener Get(GameObject go)
	{
		UIEventListener uieventListener = go.GetComponent<UIEventListener>();
		if (uieventListener == null)
		{
			uieventListener = go.AddComponent<UIEventListener>();
		}
		return uieventListener;
	}

	// Token: 0x0400097C RID: 2428
	public object parameter;

	// Token: 0x0400097D RID: 2429
	public UIEventListener.VoidDelegate onSubmit;

	// Token: 0x0400097E RID: 2430
	public UIEventListener.VoidDelegate onClick;

	// Token: 0x0400097F RID: 2431
	public UIEventListener.VoidDelegate onDoubleClick;

	// Token: 0x04000980 RID: 2432
	public UIEventListener.BoolDelegate onHover;

	// Token: 0x04000981 RID: 2433
	public UIEventListener.BoolDelegate onPress;

	// Token: 0x04000982 RID: 2434
	public UIEventListener.BoolDelegate onSelect;

	// Token: 0x04000983 RID: 2435
	public UIEventListener.FloatDelegate onScroll;

	// Token: 0x04000984 RID: 2436
	public UIEventListener.VectorDelegate onDrag;

	// Token: 0x04000985 RID: 2437
	public UIEventListener.VoidDelegate onDragOver;

	// Token: 0x04000986 RID: 2438
	public UIEventListener.VoidDelegate onDragOut;

	// Token: 0x04000987 RID: 2439
	public UIEventListener.ObjectDelegate onDrop;

	// Token: 0x04000988 RID: 2440
	public UIEventListener.KeyCodeDelegate onKey;

	// Token: 0x02000B40 RID: 2880
	// (Invoke) Token: 0x0600583C RID: 22588
	public delegate void VoidDelegate(GameObject go);

	// Token: 0x02000B41 RID: 2881
	// (Invoke) Token: 0x06005840 RID: 22592
	public delegate void BoolDelegate(GameObject go, bool state);

	// Token: 0x02000B42 RID: 2882
	// (Invoke) Token: 0x06005844 RID: 22596
	public delegate void FloatDelegate(GameObject go, float delta);

	// Token: 0x02000B43 RID: 2883
	// (Invoke) Token: 0x06005848 RID: 22600
	public delegate void VectorDelegate(GameObject go, Vector2 delta);

	// Token: 0x02000B44 RID: 2884
	// (Invoke) Token: 0x0600584C RID: 22604
	public delegate void ObjectDelegate(GameObject go, GameObject draggedObject);

	// Token: 0x02000B45 RID: 2885
	// (Invoke) Token: 0x06005850 RID: 22608
	public delegate void KeyCodeDelegate(GameObject go, KeyCode key);
}
