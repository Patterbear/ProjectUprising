using System;
using UnityEngine;

// Token: 0x0200096D RID: 2413
public class DialogueHUDTweenLogic
{
	// Token: 0x060048D0 RID: 18640 RVA: 0x001775E4 File Offset: 0x001757E4
	public DialogueHUDTweenLogic(GameObject HUDObj)
	{
		this._HUDObject = HUDObj;
	}

	// Token: 0x17000C0B RID: 3083
	// (get) Token: 0x060048D1 RID: 18641 RVA: 0x001775F4 File Offset: 0x001757F4
	private UITweenActivator Tweener
	{
		get
		{
			if (this._tweener == null)
			{
				this._tweener = new UITweenActivator(this._HUDObject, 0, false);
			}
			return this._tweener;
		}
	}

	// Token: 0x060048D2 RID: 18642 RVA: 0x00177628 File Offset: 0x00175828
	public void DeactivateImediate()
	{
		if (this._tweener != null)
		{
			this._tweener.onFinished -= this.OnCloseTweenFinished;
			this._tweener.ResetToBeginning();
		}
		NGUITools.SetActive(this._HUDObject, false);
	}

	// Token: 0x060048D3 RID: 18643 RVA: 0x00177664 File Offset: 0x00175864
	public void Activate(bool doActivate)
	{
		if (doActivate)
		{
			bool flag = false;
			if (this._HUDObject.activeSelf)
			{
				if (this.IsClosing())
				{
					this.Tweener.onFinished -= this.OnCloseTweenFinished;
					this.Tweener.ForceToEnd();
					flag = true;
				}
			}
			else
			{
				NGUITools.SetActive(this._HUDObject, true);
				flag = true;
			}
			if (flag)
			{
				if (this.AreTweenersActiveInHierarchy())
				{
					this.Tweener.PlayForward();
					if (!this.Tweener.IsRunning)
					{
						this.Tweener.ForceToEnd();
					}
				}
				else
				{
					this.Tweener.ForceToEnd();
				}
			}
		}
		else if (this._HUDObject.activeSelf && !this.IsClosing())
		{
			this.Tweener.onFinished += this.OnCloseTweenFinished;
			this.Tweener.PlayReverse();
		}
	}

	// Token: 0x060048D4 RID: 18644 RVA: 0x00177754 File Offset: 0x00175954
	private void OnCloseTweenFinished()
	{
		this.Tweener.onFinished -= this.OnCloseTweenFinished;
		NGUITools.SetActive(this._HUDObject, false);
	}

	// Token: 0x060048D5 RID: 18645 RVA: 0x0017777C File Offset: 0x0017597C
	private bool AreTweenersActiveInHierarchy()
	{
		if (this.Tweener.Tweeners == null || this.Tweener.Tweeners.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < this.Tweener.Tweeners.Length; i++)
		{
			if (!this.Tweener.Tweeners[i].gameObject.activeInHierarchy)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060048D6 RID: 18646 RVA: 0x001777EC File Offset: 0x001759EC
	private bool IsOpening()
	{
		return this._tweener != null && this.Tweener.IsRunning && this.Tweener.PlayingForward;
	}

	// Token: 0x060048D7 RID: 18647 RVA: 0x00177824 File Offset: 0x00175A24
	private bool IsClosing()
	{
		return this._tweener != null && this.Tweener.IsRunning && !this.Tweener.PlayingForward;
	}

	// Token: 0x04004DFA RID: 19962
	private UITweenActivator _tweener;

	// Token: 0x04004DFB RID: 19963
	private GameObject _HUDObject;
}
