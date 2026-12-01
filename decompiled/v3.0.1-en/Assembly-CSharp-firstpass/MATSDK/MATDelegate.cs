using System;
using System.Text;
using UnityEngine;

namespace MATSDK
{
	// Token: 0x020006DC RID: 1756
	public class MATDelegate : MonoBehaviour
	{
		// Token: 0x060031C6 RID: 12742 RVA: 0x000D48AC File Offset: 0x000D2AAC
		public void trackerDidSucceed(string data)
		{
			MonoBehaviour.print("MATDelegate trackerDidSucceed: " + data);
		}

		// Token: 0x060031C7 RID: 12743 RVA: 0x000D48C0 File Offset: 0x000D2AC0
		public void trackerDidFail(string error)
		{
			MonoBehaviour.print("MATDelegate trackerDidFail: " + error);
		}

		// Token: 0x060031C8 RID: 12744 RVA: 0x000D48D4 File Offset: 0x000D2AD4
		public void trackerDidEnqueueRequest(string refId)
		{
			MonoBehaviour.print("MATDelegate trackerDidEnqueueRequest: " + refId);
		}

		// Token: 0x060031C9 RID: 12745 RVA: 0x000D48E8 File Offset: 0x000D2AE8
		public void trackerDidReceiveDeepLink(string url)
		{
			MonoBehaviour.print("MATDelegate trackerDidReceiveDeepLink: " + url);
		}

		// Token: 0x060031CA RID: 12746 RVA: 0x000D48FC File Offset: 0x000D2AFC
		public static string DecodeFrom64(string encodedString)
		{
			MonoBehaviour.print("MATDelegate.DecodeFrom64(string)");
			return Encoding.UTF8.GetString(Convert.FromBase64String(encodedString));
		}
	}
}
