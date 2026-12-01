using System;
using UnityEngine;

// Token: 0x02000A60 RID: 2656
public class SmartScroll : MonoBehaviour
{
	// Token: 0x140000DF RID: 223
	// (add) Token: 0x06005169 RID: 20841 RVA: 0x001A25F8 File Offset: 0x001A07F8
	// (remove) Token: 0x0600516A RID: 20842 RVA: 0x001A2614 File Offset: 0x001A0814
	public event Action<bool> OnSetVisible;

	// Token: 0x0600516B RID: 20843 RVA: 0x001A2630 File Offset: 0x001A0830
	public void SetVisible(bool isVisible)
	{
		if (isVisible != this._isVisible)
		{
			this._isVisible = isVisible;
			base.gameObject.SetActive(isVisible);
			if (this.OnSetVisible != null)
			{
				this.OnSetVisible(isVisible);
			}
		}
	}

	// Token: 0x040055F1 RID: 22001
	private bool _isVisible = true;
}
