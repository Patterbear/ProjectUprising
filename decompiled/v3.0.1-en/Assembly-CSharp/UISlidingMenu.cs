using System;
using UnityEngine;

// Token: 0x02000B01 RID: 2817
public class UISlidingMenu : MonoBehaviour
{
	// Token: 0x0600565B RID: 22107 RVA: 0x001BD564 File Offset: 0x001BB764
	public void ToggleSlide()
	{
		if (this._isOpen)
		{
			this.Close();
		}
		else
		{
			this.Open();
		}
	}

	// Token: 0x0600565C RID: 22108 RVA: 0x001BD584 File Offset: 0x001BB784
	public void Close()
	{
		this._isOpen = false;
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 0, true);
		uitweenActivator.onFinished += delegate()
		{
			this.menuObject.SetActive(false);
		};
		uitweenActivator.PlayReverse();
	}

	// Token: 0x0600565D RID: 22109 RVA: 0x001BD5C0 File Offset: 0x001BB7C0
	public void Open()
	{
		this._isOpen = true;
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 0, true);
		this.menuObject.SetActive(true);
		uitweenActivator.PlayForward();
	}

	// Token: 0x04005B1B RID: 23323
	public GameObject menuObject;

	// Token: 0x04005B1C RID: 23324
	private bool _isOpen;
}
