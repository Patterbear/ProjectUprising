using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000601 RID: 1537
	public class WebViewCallbacks : MonoBehaviour
	{
		// Token: 0x06002AF6 RID: 10998 RVA: 0x000ACF4C File Offset: 0x000AB14C
		private void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000ACF5C File Offset: 0x000AB15C
		private void WebViewDidShow()
		{
			if (Camera.main != null)
			{
				Camera.main.SendMessage("DisableInput");
				Camera.main.SendMessage("DisableRender");
			}
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000ACF98 File Offset: 0x000AB198
		private void WebViewWillHide()
		{
			if (Camera.main != null)
			{
				Camera.main.SendMessage("EnableRender");
				Camera.main.SendMessage("EnableInput");
			}
		}

		// Token: 0x06002AF9 RID: 11001 RVA: 0x000ACFD4 File Offset: 0x000AB1D4
		private void OnPopupUrl(string url)
		{
		}
	}
}
