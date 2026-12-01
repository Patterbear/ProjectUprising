using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005D6 RID: 1494
	public class WebViewManager : Manager
	{
		// Token: 0x06002957 RID: 10583 RVA: 0x000A8200 File Offset: 0x000A6400
		public void OpenWebPopup(string url, float x = 0f, float y = 0f, float width = 1f, float height = 1f)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass != null)
			{
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				if (@static != null)
				{
					bool flag = @static.Call<bool>("WebViewPopup", new object[]
					{
						url,
						1024,
						x,
						y,
						width,
						height
					});
					if (flag)
					{
						Debug.Log("!*!*!*WebViewPopup: Success", new object[0]);
					}
					else
					{
						Debug.LogError("!*!*!*WebViewPopup Failed - WebViewPopup returned false. Check FacebookIAP stream for more info", new object[0]);
					}
				}
				else
				{
					Debug.LogError("!*!*!*WebViewPopup Init: Failed - Could not get the currentActivity", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*WebViewPopup Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
			}
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x000A82D0 File Offset: 0x000A64D0
		public void CloseWebPopup()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass != null)
			{
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				if (@static != null)
				{
					bool flag = @static.Call<bool>("WebViewPopupClose", new object[0]);
					if (flag)
					{
						Debug.Log("!*!*!*WebViewClose: Success", new object[0]);
					}
					else
					{
						Debug.LogError("!*!*!*WebViewClose Failed - WebViewClose returned false. Check FacebookIAP stream for more info", new object[0]);
					}
				}
				else
				{
					Debug.LogError("!*!*!*WebViewClose Init: Failed - Could not get the currentActivity", new object[0]);
				}
			}
			else
			{
				Debug.LogError("!*!*!*WebViewClose Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
			}
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x000A8368 File Offset: 0x000A6568
		public override void Initialize(Config config)
		{
			GameObject target = new GameObject("WebViewCallbacks", new Type[]
			{
				typeof(WebViewCallbacks)
			});
			UnityEngine.Object.DontDestroyOnLoad(target);
		}
	}
}
