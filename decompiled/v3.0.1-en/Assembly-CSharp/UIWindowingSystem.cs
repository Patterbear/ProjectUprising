using System;
using System.Collections;
using System.Collections.Generic;
using EB.Rendering;
using UnityEngine;

// Token: 0x02000B2C RID: 2860
public class UIWindowingSystem : MonoBehaviour
{
	// Token: 0x140000FC RID: 252
	// (add) Token: 0x06005792 RID: 22418 RVA: 0x001C2FBC File Offset: 0x001C11BC
	// (remove) Token: 0x06005793 RID: 22419 RVA: 0x001C2FD8 File Offset: 0x001C11D8
	public event Action<Window> onWindowOpens;

	// Token: 0x140000FD RID: 253
	// (add) Token: 0x06005794 RID: 22420 RVA: 0x001C2FF4 File Offset: 0x001C11F4
	// (remove) Token: 0x06005795 RID: 22421 RVA: 0x001C3010 File Offset: 0x001C1210
	public event Action<Window> onWindowCloses;

	// Token: 0x17000DE7 RID: 3559
	// (get) Token: 0x06005796 RID: 22422 RVA: 0x001C302C File Offset: 0x001C122C
	// (set) Token: 0x06005797 RID: 22423 RVA: 0x001C3034 File Offset: 0x001C1234
	public static UIWindowingSystem Instance { get; private set; }

	// Token: 0x17000DE8 RID: 3560
	// (get) Token: 0x06005798 RID: 22424 RVA: 0x001C303C File Offset: 0x001C123C
	public bool IsBackButtonDown
	{
		get
		{
			return Input.GetKeyDown(KeyCode.Escape);
		}
	}

	// Token: 0x17000DE9 RID: 3561
	// (get) Token: 0x06005799 RID: 22425 RVA: 0x001C3048 File Offset: 0x001C1248
	public bool IsUIBlockingScreen
	{
		get
		{
			return this._latestFullScreen != null || UIUtils.IsLoadingScreenUp || this._isInputBlockerVisible;
		}
	}

	// Token: 0x17000DEA RID: 3562
	// (get) Token: 0x0600579A RID: 22426 RVA: 0x001C3068 File Offset: 0x001C1268
	public bool IsFullScreenUp
	{
		get
		{
			return this._latestFullScreen != null;
		}
	}

	// Token: 0x17000DEB RID: 3563
	// (get) Token: 0x0600579B RID: 22427 RVA: 0x001C3078 File Offset: 0x001C1278
	// (set) Token: 0x0600579C RID: 22428 RVA: 0x001C3080 File Offset: 0x001C1280
	public bool IsLocked { get; set; }

	// Token: 0x17000DEC RID: 3564
	// (get) Token: 0x0600579D RID: 22429 RVA: 0x001C308C File Offset: 0x001C128C
	// (set) Token: 0x0600579E RID: 22430 RVA: 0x001C3094 File Offset: 0x001C1294
	public bool ToastBlocked { get; set; }

	// Token: 0x17000DED RID: 3565
	// (get) Token: 0x0600579F RID: 22431 RVA: 0x001C30A0 File Offset: 0x001C12A0
	public bool WindowOpening
	{
		get
		{
			return this._windowsOpening.Count > 0;
		}
	}

	// Token: 0x17000DEE RID: 3566
	// (get) Token: 0x060057A0 RID: 22432 RVA: 0x001C30B0 File Offset: 0x001C12B0
	public bool CanShowToast
	{
		get
		{
			return GameStateManager.Instance.State == eGameState.Overworld || GameStateManager.Instance.State == eGameState.SpiritRealm || (GameStateManager.Instance.State == eGameState.Town && !this.ToastBlocked);
		}
	}

	// Token: 0x17000DEF RID: 3567
	// (get) Token: 0x060057A1 RID: 22433 RVA: 0x001C3100 File Offset: 0x001C1300
	public Window Topmost
	{
		get
		{
			return (this._windows.Count <= 0) ? null : this._windows[this._windows.Count - 1];
		}
	}

	// Token: 0x060057A2 RID: 22434 RVA: 0x001C3134 File Offset: 0x001C1334
	public Window GetWindow(int depth)
	{
		if (depth >= 0 && depth < this._windows.Count)
		{
			return this._windows[depth];
		}
		if (depth < 0 && depth >= -this._windows.Count)
		{
			return this._windows[this._windows.Count + depth];
		}
		return null;
	}

	// Token: 0x17000DF0 RID: 3568
	// (get) Token: 0x060057A3 RID: 22435 RVA: 0x001C319C File Offset: 0x001C139C
	public int HighestDepth
	{
		get
		{
			return this._highestDepth;
		}
	}

	// Token: 0x060057A4 RID: 22436 RVA: 0x001C31A4 File Offset: 0x001C13A4
	public bool HudOnTop()
	{
		if (this.Topmost == null)
		{
			return false;
		}
		IWindowable windowable = this.Topmost.windowable;
		return windowable.GetType() == typeof(UIWindowingSystem.HudWindowable);
	}

	// Token: 0x060057A5 RID: 22437 RVA: 0x001C31E4 File Offset: 0x001C13E4
	public bool IsOpen(Window wind)
	{
		return this._windows != null && this._windows.Contains(wind);
	}

	// Token: 0x060057A6 RID: 22438 RVA: 0x001C3200 File Offset: 0x001C1400
	public Coroutine OpenWindow(Window window, Window addAfter = null)
	{
		if (GameEngine.IsShuttingDown)
		{
			return null;
		}
		if (this._windows.Contains(window))
		{
			return null;
		}
		if (!window.Queued || this.CanDisplayNextOnQueue())
		{
			int index = this._windows.Count;
			if (addAfter != null)
			{
				int num = this._windows.IndexOf(addAfter);
				if (num >= 0)
				{
					index = num + 1;
					this._framesBeforeUpdate = 2;
				}
			}
			this.InsertWindowInternal(window, index);
			return base.StartCoroutine(this.OpenWindowCoroutine(window));
		}
		if (window.windowObject != null)
		{
			window.windowObject.SetActive(false);
		}
		this._toOpenWhenPossible.Enqueue(window);
		return null;
	}

	// Token: 0x060057A7 RID: 22439 RVA: 0x001C32B4 File Offset: 0x001C14B4
	public Coroutine CloseWindow(Window window, bool waitForCloseEnd = true)
	{
		if (window == null)
		{
			return null;
		}
		if (window == this._currentQueuedWindowDisplayed)
		{
			this._currentQueuedWindowDisplayed = null;
		}
		int num = this._windows.IndexOf(window);
		if (num <= 0)
		{
			return null;
		}
		this.RemoveWindowInternal(num, false);
		if (GameEngine.IsShuttingDown)
		{
			return null;
		}
		return base.StartCoroutine(this.CloseWindowCoroutine(window, num, false, true));
	}

	// Token: 0x060057A8 RID: 22440 RVA: 0x001C3318 File Offset: 0x001C1518
	public bool IsWindowOfTypeOpen(params Type[] types)
	{
		for (int i = this._windows.Count - 1; i > 0; i--)
		{
			if (this._windows[i].windowable != null)
			{
				for (int j = 0; j < types.Length; j++)
				{
					Type type = this._windows[i].windowable.GetType();
					if (type == types[j] || type.IsSubclassOf(types[j]))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060057A9 RID: 22441 RVA: 0x001C33A4 File Offset: 0x001C15A4
	public void CloseWindowsOfType(params Type[] types)
	{
		for (int i = this._windows.Count - 1; i > 0; i--)
		{
			if (this._windows[i].windowable == null)
			{
				this.RemoveWindowInternal(i, false);
			}
			else
			{
				for (int j = 0; j < types.Length; j++)
				{
					Type type = this._windows[i].windowable.GetType();
					if ((type == types[j] || type.IsSubclassOf(types[j])) && this._windows[i].AutoCloseWindow)
					{
						this.CloseWindow(this._windows[i], false);
						break;
					}
				}
			}
		}
		if (this._windows.Count > 0)
		{
			this._windows[this._windows.Count - 1].windowable.WillShow();
		}
	}

	// Token: 0x060057AA RID: 22442 RVA: 0x001C3498 File Offset: 0x001C1698
	public void CloseWindowsExcept(Type[] dontClose, bool forceClose = false)
	{
		this._interruptCloseAll = false;
		for (int i = this._windows.Count - 1; i > 0; i--)
		{
			if (this._interruptCloseAll)
			{
				break;
			}
			if (this._windows[i].windowable == null)
			{
				this.RemoveWindowInternal(i, false);
			}
			else
			{
				int j;
				for (j = 0; j < dontClose.Length; j++)
				{
					if (this._windows[i].windowable.GetType().IsSubclassOf(dontClose[j]))
					{
						break;
					}
				}
				if (j >= dontClose.Length)
				{
					if (forceClose || this._windows[i].AutoCloseWindow)
					{
						this.CloseWindow(this._windows[i], false);
					}
				}
			}
		}
		this._interruptCloseAll = false;
		if (this._windows.Count > 0)
		{
			this._windows[this._windows.Count - 1].windowable.WillShow();
		}
	}

	// Token: 0x060057AB RID: 22443 RVA: 0x001C35B8 File Offset: 0x001C17B8
	public void CloseAllWindows(bool forceClose = false)
	{
		this._interruptCloseAll = false;
		for (int i = this._windows.Count - 1; i > 0; i--)
		{
			if (this._interruptCloseAll)
			{
				break;
			}
			if (this._windows[i].windowable == null)
			{
				this.RemoveWindowInternal(i, false);
			}
			else if (!(this._windows[i].windowable is LoadingLogic) && !(this._windows[i].windowable is TransitionUIController) && (forceClose || this._windows[i].AutoCloseWindow))
			{
				this.CloseWindow(this._windows[i], false);
			}
		}
		this._interruptCloseAll = false;
		if (this._windows.Count > 0)
		{
			this._windows[this._windows.Count - 1].windowable.WillShow();
		}
	}

	// Token: 0x060057AC RID: 22444 RVA: 0x001C36C4 File Offset: 0x001C18C4
	public T FindTopmostWindowable<T>() where T : IWindowable
	{
		for (int i = this._windows.Count - 1; i >= 0; i--)
		{
			if (this._windows[i] != null && this._windows[i].windowable != null && (this._windows[i].windowable.GetType() == typeof(T) || this._windows[i].windowable.GetType().IsSubclassOf(typeof(T))))
			{
				return (T)((object)this._windows[i].windowable);
			}
		}
		return default(T);
	}

	// Token: 0x060057AD RID: 22445 RVA: 0x001C3788 File Offset: 0x001C1988
	public IWindowable FindTopmostWindowableExcludingTypes(params Type[] types)
	{
		int i;
		for (i = this._windows.Count - 1; i >= 0; i--)
		{
			if (this._windows[i] != null && this._windows[i].windowable != null && Array.Find<Type>(types, (Type type) => this._windows[i].windowable.GetType().IsSubclassOf(type) || this._windows[i].windowable.GetType() == type) == null)
			{
				return this._windows[i].windowable;
			}
		}
		return null;
	}

	// Token: 0x060057AE RID: 22446 RVA: 0x001C3834 File Offset: 0x001C1A34
	public void MoveWindowToFront(Window window)
	{
		this.MoveOpenedWindowToIndex(window, this._windows.Count);
	}

	// Token: 0x060057AF RID: 22447 RVA: 0x001C3848 File Offset: 0x001C1A48
	public void MoveWindowToBack(Window window)
	{
		this.MoveOpenedWindowToIndex(window, 0);
	}

	// Token: 0x060057B0 RID: 22448 RVA: 0x001C3854 File Offset: 0x001C1A54
	public void MoveWindowToAfterWindow(Window window, Window before)
	{
		if (window.AlwaysOnTop != before.AlwaysOnTop)
		{
			Debug.LogError("Cannot move an AlwaysOnTop window to the not-AlwaysOnTop window list, or vice versa.");
		}
		else
		{
			this.MoveOpenedWindowToIndex(window, Mathf.Clamp(this._windows.IndexOf(before) + 1, 1, int.MaxValue));
		}
	}

	// Token: 0x060057B1 RID: 22449 RVA: 0x001C38A4 File Offset: 0x001C1AA4
	private void MoveOpenedWindowToIndex(Window window, int index)
	{
		int num = this._windows.IndexOf(window);
		if (num < 0)
		{
			DebugSystem.LogError("Cannot bring to front a window that has not been opened.");
			return;
		}
		if (num == index)
		{
			return;
		}
		if (num < index)
		{
			index--;
		}
		this.RemoveWindowInternal(window, true);
		this.InsertWindowInternal(window, index);
		bool flag = this._latestFullScreen != null && index < this._windows.IndexOf(this._latestFullScreen);
		if (flag)
		{
			window.Show(false, 0f);
		}
		else
		{
			window.Show(true, 0f);
			this.HideBelow(window);
		}
		this.ForceRefresh(0);
	}

	// Token: 0x060057B2 RID: 22450 RVA: 0x001C3948 File Offset: 0x001C1B48
	private void InsertWindowInternal(Window window, int index)
	{
		if (window.AlwaysOnTop)
		{
			index = Mathf.Clamp(index, this._alwaysOnTopStartIndex, this._windows.Count);
		}
		else
		{
			if (window.windowable is UIWindowingSystem.HudWindowable)
			{
				index = 0;
			}
			else
			{
				index = Mathf.Clamp(index, 1, this._alwaysOnTopStartIndex);
			}
			this._alwaysOnTopStartIndex++;
		}
		this._windows.Insert(index, window);
		if (index == this._windows.Count - 1)
		{
			if (index >= 1)
			{
				this.SetWindowFocus(this._windows[index - 1], false);
			}
			this.SetWindowFocus(window, true);
		}
		this.SortWindows();
	}

	// Token: 0x060057B3 RID: 22451 RVA: 0x001C3A00 File Offset: 0x001C1C00
	private void RemoveWindowInternal(Window window, bool temporary = false)
	{
		int num = this._windows.IndexOf(window);
		if (num >= 0)
		{
			this.RemoveWindowInternal(num, temporary);
		}
	}

	// Token: 0x060057B4 RID: 22452 RVA: 0x001C3A2C File Offset: 0x001C1C2C
	private void RemoveWindowInternal(int index, bool temporary = false)
	{
		if (index >= this._windows.Count)
		{
			return;
		}
		if (index < this._alwaysOnTopStartIndex)
		{
			this._alwaysOnTopStartIndex--;
		}
		this._windows.RemoveAt(index);
		if (!temporary)
		{
			if (index == this._windows.Count && index > 0)
			{
				this.SetWindowFocus(this._windows[index - 1], true);
			}
			this.SortWindows();
		}
	}

	// Token: 0x060057B5 RID: 22453 RVA: 0x001C3AAC File Offset: 0x001C1CAC
	private void SetWindowFocus(Window window, bool focus)
	{
		if (window.windowObject != null)
		{
			window.windowObject.BroadcastMessage("OnFocus", focus, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x060057B6 RID: 22454 RVA: 0x001C3AE4 File Offset: 0x001C1CE4
	public void InterruptExitStack()
	{
		this._interruptCloseAll = true;
	}

	// Token: 0x060057B7 RID: 22455 RVA: 0x001C3AF0 File Offset: 0x001C1CF0
	public void ShowRegularHUD(bool show, float alphaFadeTime = 1f)
	{
		this._windows[0].Show(show, alphaFadeTime);
	}

	// Token: 0x060057B8 RID: 22456 RVA: 0x001C3B08 File Offset: 0x001C1D08
	public void ForceRefresh(int framesToWaitFor = 0)
	{
		if (framesToWaitFor <= 0)
		{
			this.SortWindows();
		}
		else
		{
			this._framesBeforeUpdate = framesToWaitFor;
		}
	}

	// Token: 0x060057B9 RID: 22457 RVA: 0x001C3B24 File Offset: 0x001C1D24
	public void ClearEnstackQueue()
	{
		foreach (Window window in this._toOpenWhenPossible)
		{
			if (window.windowObject != null)
			{
				window.windowable.Window = null;
				UnityEngine.Object.Destroy(window.windowObject);
			}
		}
		this._toOpenWhenPossible.Clear();
	}

	// Token: 0x060057BA RID: 22458 RVA: 0x001C3BB8 File Offset: 0x001C1DB8
	private void Awake()
	{
		if (UIWindowingSystem.Instance == null)
		{
			UIWindowingSystem.Instance = this;
		}
		IWindowable windowable = new UIWindowingSystem.HudWindowable();
		this.OpenWindow(new Window(windowable), null);
		UIUtils.onLoadingScreenHidden += this.OnFinishedCloseAll;
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnUnhandledBackButton), 0);
		UICamera component = UICamera.mainCamera.GetComponent<UICamera>();
		if (component != null)
		{
			component.mouseClickThreshold = float.MaxValue;
			component.touchClickThreshold = float.MaxValue;
		}
	}

	// Token: 0x060057BB RID: 22459 RVA: 0x001C3C44 File Offset: 0x001C1E44
	private void Update()
	{
		if (this.IsBackButtonDown && !this.WindowOpening)
		{
			if (this.IsLocked || FTETutorialManager.Instance.IsTutorialOngoing)
			{
				this.ShowNoBackButtonToast();
			}
			else if (this.Topmost.windowable == null || !this.Topmost.windowable.TakeBackButtonAction())
			{
				if ((GameStateManager.Instance.StateIsReady && (this._windows.Count <= 1 || (!this.Topmost.IsFullscreen && !this.Topmost.HasUIBlocker))) || !this.Topmost.AutoCloseWindow)
				{
					EventManager.instance.Raise(new UnhandledBackButtonEvent());
				}
				else
				{
					this.Topmost.Close();
				}
			}
		}
	}

	// Token: 0x060057BC RID: 22460 RVA: 0x001C3D24 File Offset: 0x001C1F24
	private void LateUpdate()
	{
		if (this._framesBeforeUpdate >= 0)
		{
			if (this._framesBeforeUpdate == 0)
			{
				this.SortWindows();
			}
			this._framesBeforeUpdate--;
		}
		int i = 0;
		while (i < this._windowsOpening.Count)
		{
			if (this._windowsOpening[i] == null || this._windowsOpening[i].windowable == null || (this._windowsOpening[i].windowable is MonoBehaviour && ((MonoBehaviour)this._windowsOpening[i].windowable).gameObject == null))
			{
				this._windowsOpening.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x060057BD RID: 22461 RVA: 0x001C3DF4 File Offset: 0x001C1FF4
	private IEnumerator OpenWindowCoroutine(Window window)
	{
		if (window == null || window.windowable == null)
		{
			yield break;
		}
		this._windowsOpening.Add(window);
		if (window.Queued)
		{
			this._currentQueuedWindowDisplayed = window;
		}
		if (window.HasUIBlocker)
		{
			this._isInputBlockerVisible = true;
			window.inputBlocker = NGUITools.AddChild(base.gameObject, this.inputBlockerPrefab.Value as GameObject);
			window.inputBlocker.name = "InputBlockerFor" + window.windowable.ToString();
			UISprite dimmedBG = window.inputBlocker.GetComponentInChildren<UISprite>();
			if (window.HasUIBlockerDim)
			{
				dimmedBG.alpha = 0.05f;
				TweenAlpha ta = window.inputBlocker.GetComponentInChildren<TweenAlpha>();
				ta.tweenFactor = 0f;
				ta.PlayForward();
			}
			else
			{
				dimmedBG.gameObject.SetActive(false);
			}
		}
		if (this.onWindowOpens != null)
		{
			this.onWindowOpens(window);
		}
		this.HideBelow(window);
		this.SortWindows();
		if (window.IsFullscreen)
		{
			this._latestFullScreen = window;
		}
		yield return window.windowable.PlayOnOpened();
		if (window.IsOpen())
		{
			if (window.windowable != null && window.IsFullscreen)
			{
				if (this._isInputBlockerVisible && window.inputBlocker == null)
				{
					this._isInputBlockerVisible = false;
				}
				UIHierarchyHelper.Instance.ShowContainers(UIHierarchyHelper.eContainers.HUD_Static | UIHierarchyHelper.eContainers.HUD_Dynamic | UIHierarchyHelper.eContainers.Dynamic, false, window.windowable.BackgroundUIFadeTime);
			}
			if (window.IsFullscreen && !window.RenderWhileFullscreen && GameVars.MainCamera != null)
			{
				GameVars.MainCamera.GetComponent<Camera>().enabled = false;
			}
		}
		this._windowsOpening.Remove(window);
		yield break;
	}

	// Token: 0x060057BE RID: 22462 RVA: 0x001C3E20 File Offset: 0x001C2020
	private void HideBelow(Window window)
	{
		bool flag = window.IsFullscreen && !window.RenderWhileFullscreen;
		if (this._windows.Count > 1)
		{
			for (int i = 0; i < this._windows.Count; i++)
			{
				if (this._windows[i] == window)
				{
					break;
				}
				if (flag)
				{
					this._windows[i].Show(false, window.windowable.BackgroundUIFadeTime);
				}
				if (this._windows[i].inputBlocker != null && (window.inputBlocker != null || flag))
				{
					if (flag && window.inputBlocker == null)
					{
						this._isInputBlockerVisible = false;
					}
					this._windows[i].inputBlocker.GetComponent<UIPanel>().alpha = 0f;
				}
			}
		}
	}

	// Token: 0x060057BF RID: 22463 RVA: 0x001C3F20 File Offset: 0x001C2120
	private IEnumerator CloseWindowCoroutine(Window window, int indexOfWindow, bool isPartOfCloseAll, bool waitForCloseEnd)
	{
		bool wasOnTop = false;
		if (this._windows.Count > 0)
		{
			wasOnTop = (indexOfWindow == this._windows.Count - 1);
		}
		if (this.onWindowCloses != null)
		{
			this.onWindowCloses(window);
		}
		if (window.inputBlocker != null)
		{
			this._isInputBlockerVisible = false;
			TweenAlpha ta = window.inputBlocker.GetComponentInChildren<TweenAlpha>();
			if (ta != null)
			{
				ta.tweenFactor = 1f;
				EventDelegate.Add(ta.onFinished, delegate()
				{
					UnityEngine.Object.Destroy(window.inputBlocker);
				});
				ta.PlayReverse();
			}
			else
			{
				UnityEngine.Object.Destroy(window.inputBlocker);
			}
		}
		if (!this._isInputBlockerVisible && indexOfWindow > 0)
		{
			for (int i = this._windows.Count - 1; i > 0; i--)
			{
				if (this._windows[i].inputBlocker != null)
				{
					if (i > indexOfWindow)
					{
						break;
					}
					if (i < indexOfWindow)
					{
						this._isInputBlockerVisible = true;
						this._windows[i].inputBlocker.GetComponent<UIPanel>().alpha = 1f;
						break;
					}
				}
				if (this._windows[i].IsFullscreen)
				{
					break;
				}
			}
		}
		if (window.IsFullscreen && this._latestFullScreen == window)
		{
			this._latestFullScreen = null;
			if (indexOfWindow > 0)
			{
				for (int j = indexOfWindow - 1; j >= 0; j--)
				{
					if (window.IsFullscreen)
					{
						this._windows[j].Show(true, (window.windowable != null) ? window.windowable.BackgroundUIFadeTime : 0f);
					}
					if (this._windows[j].IsFullscreen)
					{
						this._latestFullScreen = this._windows[j];
						break;
					}
				}
			}
		}
		if ((this._latestFullScreen == null || this._latestFullScreen.RenderWhileFullscreen) && GameVars.MainCamera != null)
		{
			GameVars.MainCamera.GetComponent<Camera>().enabled = true;
			if (PerformanceManager.PostFXQuality != PerformanceInfo.ePOSTFX_QUALITY.Off)
			{
				EBPostFXManager.Instance.ResetTargetBuffers(GameVars.MainCamera.GetComponent<Camera>());
			}
		}
		this.OnFinishedCloseAll();
		if (!wasOnTop)
		{
			this.SortWindows();
		}
		if (waitForCloseEnd && window.windowable != null)
		{
			yield return window.windowable.PlayOnClosed();
		}
		yield break;
	}

	// Token: 0x060057C0 RID: 22464 RVA: 0x001C3F68 File Offset: 0x001C2168
	private void SortWindows()
	{
		int highestDepth = 10;
		int i = 0;
		while (i < this._windows.Count)
		{
			if (this._windows[i].windowable == null)
			{
				this.RemoveWindowInternal(i, false);
			}
			else
			{
				this._windows[i].SetDepth(ref highestDepth);
				i++;
			}
		}
		this._highestDepth = highestDepth;
	}

	// Token: 0x060057C1 RID: 22465 RVA: 0x001C3FD4 File Offset: 0x001C21D4
	private bool CanDisplayNextOnQueue()
	{
		return this._currentQueuedWindowDisplayed == null && !UIUtils.IsLoadingScreenUp && !this.IsLocked && !GameEngine.IsShuttingDown && !Dialogue.IsConversationActive();
	}

	// Token: 0x060057C2 RID: 22466 RVA: 0x001C400C File Offset: 0x001C220C
	private void OnFinishedCloseAll()
	{
		if (this._toOpenWhenPossible.Count > 0 && this.CanDisplayNextOnQueue())
		{
			Window window = this._toOpenWhenPossible.Dequeue();
			while (window.windowable == null && this._toOpenWhenPossible.Count > 0)
			{
				window = this._toOpenWhenPossible.Dequeue();
			}
			if (window.windowable == null)
			{
				return;
			}
			if (window.windowObject != null)
			{
				window.windowObject.SetActive(true);
			}
			this.OpenWindow(window, null);
			this._currentQueuedWindowDisplayed = window;
		}
	}

	// Token: 0x060057C3 RID: 22467 RVA: 0x001C40A8 File Offset: 0x001C22A8
	private void OnUnhandledBackButton(UnhandledBackButtonEvent evt)
	{
		this.ShowNoBackButtonToast();
	}

	// Token: 0x060057C4 RID: 22468 RVA: 0x001C40B0 File Offset: 0x001C22B0
	private void ShowNoBackButtonToast()
	{
		UIUtils.ShowSystemToast(GlobalStringData.GetLocalizedString("ID_UI_NOBACKBUTTON", true));
	}

	// Token: 0x060057C5 RID: 22469 RVA: 0x001C40C4 File Offset: 0x001C22C4
	public bool TakeBackButtonAction()
	{
		return false;
	}

	// Token: 0x04005C07 RID: 23559
	public const int PANEL_DEPTH_OFFSET = 10;

	// Token: 0x04005C08 RID: 23560
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference inputBlockerPrefab;

	// Token: 0x04005C09 RID: 23561
	public string loadingScreenPrefabPath;

	// Token: 0x04005C0A RID: 23562
	private List<Window> _windows = new List<Window>();

	// Token: 0x04005C0B RID: 23563
	private Queue<Window> _toOpenWhenPossible = new Queue<Window>();

	// Token: 0x04005C0C RID: 23564
	private Window _currentQueuedWindowDisplayed;

	// Token: 0x04005C0D RID: 23565
	private int _alwaysOnTopStartIndex;

	// Token: 0x04005C0E RID: 23566
	private int _framesBeforeUpdate = -1;

	// Token: 0x04005C0F RID: 23567
	private int _highestDepth = 10;

	// Token: 0x04005C10 RID: 23568
	private Window _latestFullScreen;

	// Token: 0x04005C11 RID: 23569
	private bool _isInputBlockerVisible;

	// Token: 0x04005C12 RID: 23570
	private bool _interruptCloseAll;

	// Token: 0x04005C13 RID: 23571
	private List<Window> _windowsOpening = new List<Window>();

	// Token: 0x02000B2D RID: 2861
	public class HudWindowable : IWindowable
	{
		// Token: 0x140000FE RID: 254
		// (add) Token: 0x060057C7 RID: 22471 RVA: 0x001C40D0 File Offset: 0x001C22D0
		// (remove) Token: 0x060057C8 RID: 22472 RVA: 0x001C40EC File Offset: 0x001C22EC
		public event Action onDestroyed;

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060057C9 RID: 22473 RVA: 0x001C4108 File Offset: 0x001C2308
		public bool Enstack
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060057CA RID: 22474 RVA: 0x001C410C File Offset: 0x001C230C
		public bool CanAutoBackstack
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x060057CB RID: 22475 RVA: 0x001C4110 File Offset: 0x001C2310
		// (set) Token: 0x060057CC RID: 22476 RVA: 0x001C4118 File Offset: 0x001C2318
		public Window Window { get; set; }

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x060057CD RID: 22477 RVA: 0x001C4124 File Offset: 0x001C2324
		public float BackgroundUIFadeTime
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x060057CE RID: 22478 RVA: 0x001C412C File Offset: 0x001C232C
		public bool AlwaysOnTop
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x060057CF RID: 22479 RVA: 0x001C4130 File Offset: 0x001C2330
		public bool Queued
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x060057D0 RID: 22480 RVA: 0x001C4134 File Offset: 0x001C2334
		public bool HasUIBlocker
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x060057D1 RID: 22481 RVA: 0x001C4138 File Offset: 0x001C2338
		public bool HasUIBlockerDim
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x060057D2 RID: 22482 RVA: 0x001C413C File Offset: 0x001C233C
		public bool IsFullscreen
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x060057D3 RID: 22483 RVA: 0x001C4140 File Offset: 0x001C2340
		public bool IsFullscreenPopOver
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x060057D4 RID: 22484 RVA: 0x001C4144 File Offset: 0x001C2344
		public bool RenderWorldWhileFullscreen
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x060057D5 RID: 22485 RVA: 0x001C4148 File Offset: 0x001C2348
		public bool AutoEnstack
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x060057D6 RID: 22486 RVA: 0x001C414C File Offset: 0x001C234C
		public bool AutoOpenWindow
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x060057D7 RID: 22487 RVA: 0x001C4150 File Offset: 0x001C2350
		public bool AutoCloseWindow
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x060057D8 RID: 22488 RVA: 0x001C4154 File Offset: 0x001C2354
		public List<UIPanel> Panels
		{
			get
			{
				if (this._hudPanels == null)
				{
					this._hudPanels = new List<UIPanel>();
					this._hudPanels.Add(UIHierarchyHelper.Instance.hudStaticContainer.GetComponent<UIPanel>());
					this._hudPanels.Add(UIHierarchyHelper.Instance.hudDynamicContainer.GetComponent<UIPanel>());
					this._hudPanels.Add(UIHierarchyHelper.Instance.dynamicContainer.GetComponent<UIPanel>());
				}
				return this._hudPanels;
			}
		}

		// Token: 0x060057D9 RID: 22489 RVA: 0x001C41CC File Offset: 0x001C23CC
		public Coroutine PlayOnOpened()
		{
			return null;
		}

		// Token: 0x060057DA RID: 22490 RVA: 0x001C41D0 File Offset: 0x001C23D0
		public Coroutine PlayOnClosed()
		{
			return null;
		}

		// Token: 0x060057DB RID: 22491 RVA: 0x001C41D4 File Offset: 0x001C23D4
		public void Show(bool isShowing, float uiFadeTime)
		{
			if (isShowing)
			{
				this.RevertContainers(uiFadeTime);
			}
			else
			{
				UIHierarchyHelper.Instance.ShowContainers(UIHierarchyHelper.eContainers.HUD_Static | UIHierarchyHelper.eContainers.HUD_Dynamic | UIHierarchyHelper.eContainers.Dynamic, false, uiFadeTime);
			}
		}

		// Token: 0x060057DC RID: 22492 RVA: 0x001C41F8 File Offset: 0x001C23F8
		public void WillShow()
		{
			this.RevertContainers(0f);
		}

		// Token: 0x060057DD RID: 22493 RVA: 0x001C4208 File Offset: 0x001C2408
		private void RevertContainers(float fadeTime)
		{
			UIHierarchyHelper.eContainers eContainers = (UIHierarchyHelper.eContainers)0;
			if (UIHierarchyHelper.Instance.WasShown(UIHierarchyHelper.eContainers.HUD_Dynamic))
			{
				eContainers |= UIHierarchyHelper.eContainers.HUD_Dynamic;
			}
			if (UIHierarchyHelper.Instance.WasShown(UIHierarchyHelper.eContainers.HUD_Static))
			{
				eContainers |= UIHierarchyHelper.eContainers.HUD_Static;
			}
			if (UIHierarchyHelper.Instance.WasShown(UIHierarchyHelper.eContainers.Dynamic))
			{
				eContainers |= UIHierarchyHelper.eContainers.Dynamic;
			}
			if (eContainers != (UIHierarchyHelper.eContainers)0)
			{
				UIHierarchyHelper.Instance.ShowContainers(eContainers, true, fadeTime);
			}
		}

		// Token: 0x060057DE RID: 22494 RVA: 0x001C4268 File Offset: 0x001C2468
		public bool TakeBackButtonAction()
		{
			return false;
		}

		// Token: 0x04005C19 RID: 23577
		private List<UIPanel> _hudPanels;
	}
}
