using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000ADF RID: 2783
public class TutorialControlSet : IWindowable
{
	// Token: 0x06005529 RID: 21801 RVA: 0x001B7290 File Offset: 0x001B5490
	public TutorialControlSet(GameObject inputBlocker, bool hasInstructions, float fadeInTime = 1f, bool alwaysOnTop = false)
	{
		this._inputBlocker = inputBlocker;
		this._hasInstructions = hasInstructions;
		this._alwaysOnTop = alwaysOnTop;
	}

	// Token: 0x140000F2 RID: 242
	// (add) Token: 0x0600552A RID: 21802 RVA: 0x001B72BC File Offset: 0x001B54BC
	// (remove) Token: 0x0600552B RID: 21803 RVA: 0x001B72D8 File Offset: 0x001B54D8
	public event System.Action onDestroyed;

	// Token: 0x17000D97 RID: 3479
	// (get) Token: 0x0600552C RID: 21804 RVA: 0x001B72F4 File Offset: 0x001B54F4
	public bool AutoOpenWindow
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000D98 RID: 3480
	// (get) Token: 0x0600552D RID: 21805 RVA: 0x001B72F8 File Offset: 0x001B54F8
	public bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D99 RID: 3481
	// (get) Token: 0x0600552E RID: 21806 RVA: 0x001B72FC File Offset: 0x001B54FC
	public bool IsFullscreenPopOver
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D9A RID: 3482
	// (get) Token: 0x0600552F RID: 21807 RVA: 0x001B7300 File Offset: 0x001B5500
	public bool RenderWorldWhileFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D9B RID: 3483
	// (get) Token: 0x06005530 RID: 21808 RVA: 0x001B7304 File Offset: 0x001B5504
	public bool HasUIBlocker
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D9C RID: 3484
	// (get) Token: 0x06005531 RID: 21809 RVA: 0x001B7308 File Offset: 0x001B5508
	public bool HasUIBlockerDim
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D9D RID: 3485
	// (get) Token: 0x06005532 RID: 21810 RVA: 0x001B730C File Offset: 0x001B550C
	public bool AlwaysOnTop
	{
		get
		{
			return this._alwaysOnTop;
		}
	}

	// Token: 0x17000D9E RID: 3486
	// (get) Token: 0x06005533 RID: 21811 RVA: 0x001B7314 File Offset: 0x001B5514
	public bool Queued
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D9F RID: 3487
	// (get) Token: 0x06005534 RID: 21812 RVA: 0x001B7318 File Offset: 0x001B5518
	public float BackgroundUIFadeTime
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000DA0 RID: 3488
	// (get) Token: 0x06005535 RID: 21813 RVA: 0x001B7320 File Offset: 0x001B5520
	public bool AutoCloseWindow
	{
		get
		{
			return !UIWindowingSystem.Instance.IsBackButtonDown;
		}
	}

	// Token: 0x17000DA1 RID: 3489
	// (get) Token: 0x06005536 RID: 21814 RVA: 0x001B7334 File Offset: 0x001B5534
	// (set) Token: 0x06005537 RID: 21815 RVA: 0x001B733C File Offset: 0x001B553C
	public Window Window { get; set; }

	// Token: 0x17000DA2 RID: 3490
	// (get) Token: 0x06005538 RID: 21816 RVA: 0x001B7348 File Offset: 0x001B5548
	public List<UIPanel> Panels
	{
		get
		{
			return this._tempPanel.GetPanels();
		}
	}

	// Token: 0x06005539 RID: 21817 RVA: 0x001B7358 File Offset: 0x001B5558
	public void AddControls(GameObject[] objs)
	{
		for (int i = 0; i < objs.Length; i++)
		{
			if (objs[i] != null)
			{
				this._controls.Add(objs[i]);
			}
		}
	}

	// Token: 0x0600553A RID: 21818 RVA: 0x001B7398 File Offset: 0x001B5598
	public void Display()
	{
		this._tempPanel = UITemporaryPanel.CreateTemporaryPanel();
		if (this._inputBlocker != null)
		{
			this._tempPanel.AddChild(this._inputBlocker);
		}
		for (int i = 0; i < this._controls.Count; i++)
		{
			this._tempPanel.AddChild(this._controls[i]);
		}
		this.Window = new Window(this);
	}

	// Token: 0x0600553B RID: 21819 RVA: 0x001B7414 File Offset: 0x001B5614
	public virtual void Show(bool isShowing, float uiFadeTime)
	{
	}

	// Token: 0x0600553C RID: 21820 RVA: 0x001B7418 File Offset: 0x001B5618
	public virtual void WillShow()
	{
	}

	// Token: 0x0600553D RID: 21821 RVA: 0x001B741C File Offset: 0x001B561C
	public Coroutine PlayOnOpened()
	{
		return Coroutines.Run(this.OnOpened());
	}

	// Token: 0x0600553E RID: 21822 RVA: 0x001B742C File Offset: 0x001B562C
	public IEnumerator OnOpened()
	{
		yield return new WaitForSeconds(0.2f);
		this._tempPanel.InvalidateAll();
		yield break;
	}

	// Token: 0x0600553F RID: 21823 RVA: 0x001B7448 File Offset: 0x001B5648
	public Coroutine PlayOnClosed()
	{
		return Coroutines.Run(this.OnClosed());
	}

	// Token: 0x06005540 RID: 21824 RVA: 0x001B7458 File Offset: 0x001B5658
	public IEnumerator OnClosed()
	{
		this._tempPanel.Dispose();
		yield break;
	}

	// Token: 0x06005541 RID: 21825 RVA: 0x001B7474 File Offset: 0x001B5674
	public bool TakeBackButtonAction()
	{
		if (this._inputBlocker != null && !this._hasInstructions)
		{
			Window window = UIWindowingSystem.Instance.GetWindow(-2);
			if (window != null && window != this.Window && window.windowable != null && !window.windowable.TakeBackButtonAction())
			{
				window.Close();
				return true;
			}
		}
		return false;
	}

	// Token: 0x04005A25 RID: 23077
	private bool _alwaysOnTop;

	// Token: 0x04005A26 RID: 23078
	private List<GameObject> _controls = new List<GameObject>();

	// Token: 0x04005A27 RID: 23079
	private GameObject _inputBlocker;

	// Token: 0x04005A28 RID: 23080
	private UITemporaryPanel _tempPanel;

	// Token: 0x04005A29 RID: 23081
	private bool _hasInstructions;
}
