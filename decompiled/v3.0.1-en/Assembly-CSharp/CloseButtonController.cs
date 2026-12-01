using System;
using UnityEngine;

// Token: 0x0200094A RID: 2378
public class CloseButtonController : MonoBehaviour
{
	// Token: 0x140000BE RID: 190
	// (add) Token: 0x060047CC RID: 18380 RVA: 0x001722CC File Offset: 0x001704CC
	// (remove) Token: 0x060047CD RID: 18381 RVA: 0x001722E8 File Offset: 0x001704E8
	public event Action BackButtonClicked;

	// Token: 0x140000BF RID: 191
	// (add) Token: 0x060047CE RID: 18382 RVA: 0x00172304 File Offset: 0x00170504
	// (remove) Token: 0x060047CF RID: 18383 RVA: 0x00172320 File Offset: 0x00170520
	public event Action ExitButtonClicked;

	// Token: 0x060047D0 RID: 18384 RVA: 0x0017233C File Offset: 0x0017053C
	public void OnBackButtonClick()
	{
		if (this.BackButtonClicked != null)
		{
			this.BackButtonClicked();
		}
		IWindowable windowable = base.GetComponentInParent(typeof(IWindowable)) as IWindowable;
		if (windowable != null)
		{
			windowable.Window.Close();
		}
	}

	// Token: 0x060047D1 RID: 18385 RVA: 0x00172388 File Offset: 0x00170588
	public void OnExitButtonClick()
	{
		if (this.ExitButtonClicked != null)
		{
			this.ExitButtonClicked();
		}
		IWindowable windowable = base.GetComponentInParent(typeof(IWindowable)) as IWindowable;
		if (windowable != null)
		{
			windowable.Window.Close();
		}
		if (this.exitStackOnClick)
		{
			UIWindowingSystem.Instance.CloseAllWindows(false);
		}
	}

	// Token: 0x04004D16 RID: 19734
	public bool exitStackOnClick;
}
