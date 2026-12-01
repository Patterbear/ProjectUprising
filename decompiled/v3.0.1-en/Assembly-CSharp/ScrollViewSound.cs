using System;
using UnityEngine;

// Token: 0x02000225 RID: 549
public class ScrollViewSound : MonoBehaviour
{
	// Token: 0x060012A2 RID: 4770 RVA: 0x0008D24C File Offset: 0x0008B44C
	private void Start()
	{
		this._lastScrollViewPosition = base.transform.position;
		this.mScrollView = NGUITools.FindInParents<UIScrollView>(base.gameObject);
		if (this.mScrollView == null)
		{
			Debug.LogWarning(string.Concat(new object[]
			{
				base.GetType(),
				" requires ",
				typeof(UIScrollView),
				" on a parent object in order to work"
			}), this);
			base.enabled = false;
			return;
		}
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x0008D2CC File Offset: 0x0008B4CC
	private void Update()
	{
		if (base.transform.position != this._lastScrollViewPosition)
		{
			this._lastScrollViewPosition = base.transform.position;
			if (!this._isAudioPlaying)
			{
				this._isAudioPlaying = true;
			}
		}
		else if (this._isAudioPlaying)
		{
			this._isAudioPlaying = false;
		}
	}

	// Token: 0x04000E93 RID: 3731
	private bool _isAudioPlaying;

	// Token: 0x04000E94 RID: 3732
	private Vector3 _lastScrollViewPosition;

	// Token: 0x04000E95 RID: 3733
	private UIScrollView mScrollView;
}
