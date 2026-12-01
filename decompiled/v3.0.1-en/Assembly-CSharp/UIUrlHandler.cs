using System;
using UnityEngine;

// Token: 0x02000B24 RID: 2852
public class UIUrlHandler : MonoBehaviour
{
	// Token: 0x06005739 RID: 22329 RVA: 0x001C14B4 File Offset: 0x001BF6B4
	private void Awake()
	{
		if (this.label == null)
		{
			this.label = base.GetComponent<UILabel>();
		}
	}

	// Token: 0x0600573A RID: 22330 RVA: 0x001C14D4 File Offset: 0x001BF6D4
	private void OnClick()
	{
		if (this.label != null)
		{
			string urlAtPosition = this.label.GetUrlAtPosition(UICamera.lastWorldPosition);
			if (!string.IsNullOrEmpty(urlAtPosition))
			{
				Application.OpenURL(urlAtPosition);
			}
		}
	}

	// Token: 0x04005BD6 RID: 23510
	public UILabel label;
}
