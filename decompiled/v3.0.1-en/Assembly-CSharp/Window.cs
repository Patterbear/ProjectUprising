using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B2E RID: 2862
public class Window
{
	// Token: 0x060057DF RID: 22495 RVA: 0x001C426C File Offset: 0x001C246C
	public Window(IWindowable windowable)
	{
		if (windowable == null)
		{
			throw new NullReferenceException("Cannot create a window with a null IWindowable.");
		}
		if (windowable != null && windowable.Window != null && windowable.Window.IsOpen())
		{
			throw new InvalidOperationException("Cannot create two windows with the same IWindowable.");
		}
		this.windowable = windowable;
		windowable.onDestroyed += this.OnWindowableDestroyed;
		if (windowable is Component)
		{
			this.windowObject = ((Component)windowable).gameObject;
		}
		this.windowable.Window = this;
		if (this.AutoOpenWindow)
		{
			UIWindowingSystem.Instance.OpenWindow(this, null);
		}
	}

	// Token: 0x17000E00 RID: 3584
	// (get) Token: 0x060057E0 RID: 22496 RVA: 0x001C4318 File Offset: 0x001C2518
	public bool AlwaysOnTop
	{
		get
		{
			if (this.windowable != null)
			{
				this._lastAlwaysOnTop = this.windowable.AlwaysOnTop;
			}
			return this._lastAlwaysOnTop;
		}
	}

	// Token: 0x17000E01 RID: 3585
	// (get) Token: 0x060057E1 RID: 22497 RVA: 0x001C4348 File Offset: 0x001C2548
	public bool IsFullscreen
	{
		get
		{
			if (this.windowable != null)
			{
				this._lastIsFullscreen = this.windowable.IsFullscreen;
			}
			return this._lastIsFullscreen;
		}
	}

	// Token: 0x17000E02 RID: 3586
	// (get) Token: 0x060057E2 RID: 22498 RVA: 0x001C4378 File Offset: 0x001C2578
	public bool IsFullscreenPopOver
	{
		get
		{
			if (this.windowable != null)
			{
				this._lastIsFullscreenPopOver = this.windowable.IsFullscreenPopOver;
			}
			return this._lastIsFullscreenPopOver;
		}
	}

	// Token: 0x17000E03 RID: 3587
	// (get) Token: 0x060057E3 RID: 22499 RVA: 0x001C43A8 File Offset: 0x001C25A8
	public bool Queued
	{
		get
		{
			if (this.windowable != null)
			{
				this._lastIsQueued = this.windowable.Queued;
			}
			return this._lastIsQueued;
		}
	}

	// Token: 0x17000E04 RID: 3588
	// (get) Token: 0x060057E4 RID: 22500 RVA: 0x001C43D8 File Offset: 0x001C25D8
	public bool HasUIBlocker
	{
		get
		{
			if (this.windowable != null)
			{
				this._lastHasUIBlocker = this.windowable.HasUIBlocker;
			}
			return this._lastHasUIBlocker;
		}
	}

	// Token: 0x17000E05 RID: 3589
	// (get) Token: 0x060057E5 RID: 22501 RVA: 0x001C4408 File Offset: 0x001C2608
	public bool HasUIBlockerDim
	{
		get
		{
			if (this.windowable != null)
			{
				this._lastHasUIBlockerDim = this.windowable.HasUIBlockerDim;
			}
			return this._lastHasUIBlockerDim;
		}
	}

	// Token: 0x17000E06 RID: 3590
	// (get) Token: 0x060057E6 RID: 22502 RVA: 0x001C4438 File Offset: 0x001C2638
	public bool RenderWhileFullscreen
	{
		get
		{
			if (this.windowable != null)
			{
				this._lastRenderWhileFullscreen = this.windowable.RenderWorldWhileFullscreen;
			}
			return this._lastRenderWhileFullscreen;
		}
	}

	// Token: 0x17000E07 RID: 3591
	// (get) Token: 0x060057E7 RID: 22503 RVA: 0x001C4468 File Offset: 0x001C2668
	public bool AutoOpenWindow
	{
		get
		{
			if (this.windowable != null)
			{
				this._lastAutoOpenWindow = this.windowable.AutoOpenWindow;
			}
			return this._lastAutoOpenWindow;
		}
	}

	// Token: 0x17000E08 RID: 3592
	// (get) Token: 0x060057E8 RID: 22504 RVA: 0x001C4498 File Offset: 0x001C2698
	public bool AutoCloseWindow
	{
		get
		{
			if (this.windowable != null)
			{
				this._lastAutoCloseWindow = this.windowable.AutoCloseWindow;
			}
			return this._lastAutoCloseWindow;
		}
	}

	// Token: 0x17000E09 RID: 3593
	// (get) Token: 0x060057E9 RID: 22505 RVA: 0x001C44C8 File Offset: 0x001C26C8
	public bool HasFocus_full
	{
		get
		{
			return UIWindowingSystem.Instance.Topmost == this;
		}
	}

	// Token: 0x060057EA RID: 22506 RVA: 0x001C44D8 File Offset: 0x001C26D8
	public bool IsOpen()
	{
		return UIWindowingSystem.Instance.IsOpen(this);
	}

	// Token: 0x060057EB RID: 22507 RVA: 0x001C44E8 File Offset: 0x001C26E8
	public Coroutine Open()
	{
		return UIWindowingSystem.Instance.OpenWindow(this, null);
	}

	// Token: 0x060057EC RID: 22508 RVA: 0x001C44F8 File Offset: 0x001C26F8
	public Coroutine Close()
	{
		if (UIWindowingSystem.Instance != null)
		{
			return UIWindowingSystem.Instance.CloseWindow(this, true);
		}
		return null;
	}

	// Token: 0x060057ED RID: 22509 RVA: 0x001C4518 File Offset: 0x001C2718
	public void MoveToFront()
	{
		UIWindowingSystem.Instance.MoveWindowToFront(this);
	}

	// Token: 0x060057EE RID: 22510 RVA: 0x001C4528 File Offset: 0x001C2728
	public void MoveToBack()
	{
		UIWindowingSystem.Instance.MoveWindowToBack(this);
	}

	// Token: 0x060057EF RID: 22511 RVA: 0x001C4538 File Offset: 0x001C2738
	public void MoveAfterWindow(Window window)
	{
		UIWindowingSystem.Instance.MoveWindowToAfterWindow(this, window);
	}

	// Token: 0x060057F0 RID: 22512 RVA: 0x001C4548 File Offset: 0x001C2748
	public void SetExtraPanels(List<UIPanel> panels, bool refresh = true)
	{
		this._extraPanels = panels;
		if (refresh)
		{
			UIWindowingSystem.Instance.ForceRefresh(0);
		}
	}

	// Token: 0x060057F1 RID: 22513 RVA: 0x001C4564 File Offset: 0x001C2764
	public void SetDepth(ref int depth)
	{
		if (this.windowable == null)
		{
			return;
		}
		List<UIPanel> list = new List<UIPanel>(this.windowable.Panels);
		list.Sort((UIPanel p1, UIPanel p2) => p1.depth.CompareTo(p2.depth));
		if (this.inputBlocker != null)
		{
			UIPanel component = this.inputBlocker.GetComponent<UIPanel>();
			component.depth = -1;
			list.Insert(0, component);
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i].depth = depth;
			depth++;
			list[i].RebuildAllDrawCalls();
		}
		if (this._extraPanels != null)
		{
			this._extraPanels.Sort((UIPanel p1, UIPanel p2) => p1.depth.CompareTo(p2.depth));
			for (int j = 0; j < this._extraPanels.Count; j++)
			{
				this._extraPanels[j].depth = depth;
				depth++;
				this._extraPanels[j].RebuildAllDrawCalls();
			}
		}
	}

	// Token: 0x060057F2 RID: 22514 RVA: 0x001C4690 File Offset: 0x001C2890
	public override string ToString()
	{
		return (this.windowable != null) ? (this.windowable.GetType().Name + " (" + ((!(this.windowObject == null)) ? this.windowObject.name : string.Empty) + ")") : "Bad window :(";
	}

	// Token: 0x060057F3 RID: 22515 RVA: 0x001C46F8 File Offset: 0x001C28F8
	public void Show(bool isShowing, float uiFadeTime)
	{
		if (this.windowable != null)
		{
			this.windowable.Show(isShowing, uiFadeTime);
		}
		else
		{
			this.Close();
		}
	}

	// Token: 0x060057F4 RID: 22516 RVA: 0x001C472C File Offset: 0x001C292C
	private void OnWindowableDestroyed()
	{
		this.windowable.onDestroyed -= this.OnWindowableDestroyed;
		this.windowable = null;
		if (UIWindowingSystem.Instance != null && UIWindowingSystem.Instance.IsOpen(this))
		{
			UIWindowingSystem.Instance.CloseWindow(this, false);
		}
	}

	// Token: 0x04005C1C RID: 23580
	public IWindowable windowable;

	// Token: 0x04005C1D RID: 23581
	private bool _lastAlwaysOnTop;

	// Token: 0x04005C1E RID: 23582
	private bool _lastIsFullscreen;

	// Token: 0x04005C1F RID: 23583
	private bool _lastIsFullscreenPopOver;

	// Token: 0x04005C20 RID: 23584
	private bool _lastIsQueued;

	// Token: 0x04005C21 RID: 23585
	private bool _lastHasUIBlocker;

	// Token: 0x04005C22 RID: 23586
	private bool _lastHasUIBlockerDim;

	// Token: 0x04005C23 RID: 23587
	private bool _lastRenderWhileFullscreen;

	// Token: 0x04005C24 RID: 23588
	private bool _lastAutoOpenWindow;

	// Token: 0x04005C25 RID: 23589
	private bool _lastAutoCloseWindow;

	// Token: 0x04005C26 RID: 23590
	public GameObject inputBlocker;

	// Token: 0x04005C27 RID: 23591
	public GameObject windowObject;

	// Token: 0x04005C28 RID: 23592
	private List<UIPanel> _extraPanels;
}
