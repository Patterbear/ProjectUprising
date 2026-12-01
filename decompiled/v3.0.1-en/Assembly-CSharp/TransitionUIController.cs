using System;
using System.Collections;
using UnityEngine;

// Token: 0x020007D5 RID: 2005
public abstract class TransitionUIController : FusionScreenUI
{
	// Token: 0x140000AF RID: 175
	// (add) Token: 0x060039F5 RID: 14837 RVA: 0x00146378 File Offset: 0x00144578
	// (remove) Token: 0x060039F6 RID: 14838 RVA: 0x00146394 File Offset: 0x00144594
	public event Action onComplete;

	// Token: 0x140000B0 RID: 176
	// (add) Token: 0x060039F7 RID: 14839 RVA: 0x001463B0 File Offset: 0x001445B0
	// (remove) Token: 0x060039F8 RID: 14840 RVA: 0x001463CC File Offset: 0x001445CC
	public event Action onReady;

	// Token: 0x170007BC RID: 1980
	// (get) Token: 0x060039F9 RID: 14841 RVA: 0x001463E8 File Offset: 0x001445E8
	// (set) Token: 0x060039FA RID: 14842 RVA: 0x001463F0 File Offset: 0x001445F0
	public GameObject NewUI { get; private set; }

	// Token: 0x170007BD RID: 1981
	// (get) Token: 0x060039FB RID: 14843 RVA: 0x001463FC File Offset: 0x001445FC
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007BE RID: 1982
	// (get) Token: 0x060039FC RID: 14844 RVA: 0x00146400 File Offset: 0x00144600
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007BF RID: 1983
	// (get) Token: 0x060039FD RID: 14845 RVA: 0x00146404 File Offset: 0x00144604
	public override bool RenderWorldWhileFullscreen
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060039FE RID: 14846 RVA: 0x00146408 File Offset: 0x00144608
	public static TransitionUIController ShowTransition(TransitionModel model)
	{
		GameObject topmostAtStart = null;
		if (UIWindowingSystem.Instance.Topmost != null && UIWindowingSystem.Instance.Topmost.windowObject)
		{
			topmostAtStart = UIWindowingSystem.Instance.Topmost.windowObject;
		}
		GameObject gameObject = null;
		if (!string.IsNullOrEmpty(model.uiToLoad))
		{
			gameObject = GameUtils.LoadChild(null, model.uiToLoad);
			gameObject.gameObject.SetActive(false);
		}
		if (model.uiToBringToFront != null)
		{
			gameObject = model.uiToBringToFront;
		}
		TransitionUIController component = UIHierarchyHelper.Instance.LoadAndPlace(model.TransitionPrefab, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), true).GetComponent<TransitionUIController>();
		component._topmostAtStart = topmostAtStart;
		component.NewUI = gameObject;
		component._model = model;
		component.StartCoroutine(component.TransitionCoroutine(!string.IsNullOrEmpty(model.uiToLoad)));
		return component;
	}

	// Token: 0x060039FF RID: 14847 RVA: 0x001464E4 File Offset: 0x001446E4
	protected virtual IEnumerator StartTransition(bool shouldPlace)
	{
		if (this.NewUI != null)
		{
			FusionScreenUI screenUI = this.NewUI.GetComponent<FusionScreenUI>();
			screenUI.KeepHidden = true;
			yield return null;
			TransitionUIController.BringUIToFront(this.NewUI, shouldPlace);
			screenUI.KeepHidden = false;
		}
		UIWindowingSystem.Instance.MoveWindowToFront(this.Window);
		yield break;
	}

	// Token: 0x06003A00 RID: 14848 RVA: 0x00146510 File Offset: 0x00144710
	protected virtual void UpdateTransition(float progress)
	{
	}

	// Token: 0x06003A01 RID: 14849 RVA: 0x00146514 File Offset: 0x00144714
	protected override void OnDestroy()
	{
		base.OnDestroy();
	}

	// Token: 0x06003A02 RID: 14850 RVA: 0x0014651C File Offset: 0x0014471C
	protected virtual void CloseTransition()
	{
		this.Window.Close();
		this.Finish();
	}

	// Token: 0x06003A03 RID: 14851 RVA: 0x00146530 File Offset: 0x00144730
	protected void Finish()
	{
		if (this.onComplete != null)
		{
			this.onComplete();
		}
	}

	// Token: 0x06003A04 RID: 14852 RVA: 0x00146548 File Offset: 0x00144748
	private IEnumerator TransitionCoroutine(bool shouldPlace)
	{
		yield return base.StartCoroutine(this.StartTransition(shouldPlace));
		if (this.onReady != null)
		{
			this.onReady();
		}
		float time = 0f;
		while (!this.IsComplete(time))
		{
			time += ((!this.useFixedTime) ? Time.deltaTime : Time.fixedDeltaTime);
			this.UpdateTransition(time / this.duration);
			yield return null;
		}
		this.CloseTransition();
		yield break;
	}

	// Token: 0x06003A05 RID: 14853 RVA: 0x00146574 File Offset: 0x00144774
	public override bool TakeBackButtonAction()
	{
		return true;
	}

	// Token: 0x06003A06 RID: 14854 RVA: 0x00146578 File Offset: 0x00144778
	public static void BringUIToFront(GameObject ui, bool shouldPlace = true)
	{
		ui.gameObject.SetActive(true);
		FusionScreenUI component = ui.GetComponent<FusionScreenUI>();
		if (shouldPlace || component.Window == null)
		{
			UIHierarchyHelper.Instance.Place(ui, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center));
		}
		else if (!component.Window.IsOpen())
		{
			component.Window.Open();
		}
		else
		{
			UIWindowingSystem.Instance.MoveWindowToFront(component.Window);
		}
		if (component != null)
		{
			component.Show(true, 0f);
		}
	}

	// Token: 0x06003A07 RID: 14855 RVA: 0x0014660C File Offset: 0x0014480C
	protected virtual bool IsComplete(float time)
	{
		return time >= this.duration;
	}

	// Token: 0x0400430D RID: 17165
	public float duration = 0.5f;

	// Token: 0x0400430E RID: 17166
	public bool useFixedTime;

	// Token: 0x0400430F RID: 17167
	protected GameObject _topmostAtStart;

	// Token: 0x04004310 RID: 17168
	protected TransitionModel _model;
}
