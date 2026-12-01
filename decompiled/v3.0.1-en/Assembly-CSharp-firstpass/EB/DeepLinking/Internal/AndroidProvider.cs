using System;
using UnityEngine;

namespace EB.DeepLinking.Internal
{
	// Token: 0x020003AF RID: 943
	internal class AndroidProvider : MonoBehaviour, Provider
	{
		// Token: 0x06001771 RID: 6001 RVA: 0x00063120 File Offset: 0x00061320
		public static AndroidProvider Create(Config config)
		{
			AndroidProvider._config = config;
			GameObject gameObject = new GameObject("deeplinking_plugin_android");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<DeepLinkingAndroidProvider>();
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0006314C File Offset: 0x0006134C
		private void Awake()
		{
			try
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
				if (!AndroidProvider._init)
				{
					Manager.DeepLinkingLog("AndroidProvider - Initializing DeepLinking", new object[0]);
					this._deepLinkingManagerClass = new AndroidJavaClass("com.explodingbarrel.deeplinking.DeepLinkingManager");
					this._deepLinkingManagerClass.CallStatic("Init", new object[0]);
					AndroidProvider._init = true;
				}
			}
			catch (Exception arg)
			{
				Debug.LogError("AndroidProvider.Awake: exception: " + arg, new object[0]);
			}
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x000631E8 File Offset: 0x000613E8
		private void Update()
		{
			try
			{
				if (AndroidProvider._init && AndroidProvider._deferredLinkState == AndroidProvider.DeferredLinksState.Ready)
				{
					AndroidProvider._deferredLinkState = AndroidProvider.DeferredLinksState.Fetching;
					Manager.DeepLinkingLog("AndroidProvider - DeferredLinksState.Fetching", new object[0]);
					this._deepLinkingManagerClass = new AndroidJavaClass("com.explodingbarrel.deeplinking.DeepLinkingManager");
					this._deepLinkingManagerClass.CallStatic("FetchDeferredDeepLink", new object[]
					{
						AndroidProvider._fakeDeferredLink
					});
				}
			}
			catch (Exception arg)
			{
				Debug.LogError("AndroidProvider.Update: exception: " + arg, new object[0]);
			}
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x0006328C File Offset: 0x0006148C
		public void FetchDeferredDeepLinks(string fakelink)
		{
			if (AndroidProvider._deferredLinkState == AndroidProvider.DeferredLinksState.Waiting)
			{
				Manager.DeepLinkingLog("AndroidProvider - DeferredLinksState.Ready", new object[0]);
				AndroidProvider._deferredLinkState = AndroidProvider.DeferredLinksState.Ready;
				AndroidProvider._fakeDeferredLink = fakelink;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06001775 RID: 6005 RVA: 0x000632C0 File Offset: 0x000614C0
		public string Name
		{
			get
			{
				return "android";
			}
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x000632C8 File Offset: 0x000614C8
		private void OnAppLink(string appLink)
		{
			Manager.DeepLinkingLog("AndroidProvider - OnAppLink {0}", new object[]
			{
				appLink
			});
			if (AndroidProvider._config == null)
			{
				Debug.LogError("_config is null", new object[0]);
				return;
			}
			if (!string.IsNullOrEmpty(appLink) && AndroidProvider._config.OnDeepLink != null)
			{
				AndroidProvider._config.OnDeepLink(appLink, false);
			}
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x00063330 File Offset: 0x00061530
		private void OnDeferredDeepLink(string deferredDeepLink)
		{
			Manager.DeepLinkingLog("AndroidProvider - OnDeferredDeepLink {0}", new object[]
			{
				deferredDeepLink
			});
			if (AndroidProvider._config == null)
			{
				Debug.LogError("_config is null", new object[0]);
				return;
			}
			if (!string.IsNullOrEmpty(deferredDeepLink) && AndroidProvider._config.OnDeepLink != null)
			{
				AndroidProvider._config.OnDeepLink(deferredDeepLink, true);
			}
			if (AndroidProvider._config.OnSetupComplete != null)
			{
				AndroidProvider._config.OnSetupComplete(true);
			}
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x000633B8 File Offset: 0x000615B8
		private void OnDeferredDeepLinkFailed(string err)
		{
			Manager.DeepLinkingLog("AndroidProvider - OnDeferredDeepLinkFailed {0}", new object[]
			{
				err
			});
			if (AndroidProvider._config == null)
			{
				Debug.LogError("_config is null", new object[0]);
				return;
			}
			if (AndroidProvider._config.OnSetupComplete != null)
			{
				AndroidProvider._config.OnSetupComplete(false);
			}
		}

		// Token: 0x04000EF9 RID: 3833
		private static Config _config;

		// Token: 0x04000EFA RID: 3834
		private static bool _init = false;

		// Token: 0x04000EFB RID: 3835
		private static AndroidProvider.DeferredLinksState _deferredLinkState = AndroidProvider.DeferredLinksState.Waiting;

		// Token: 0x04000EFC RID: 3836
		private static string _fakeDeferredLink = string.Empty;

		// Token: 0x04000EFD RID: 3837
		private AndroidJavaClass _deepLinkingManagerClass;

		// Token: 0x020003B0 RID: 944
		private enum DeferredLinksState
		{
			// Token: 0x04000EFF RID: 3839
			Waiting,
			// Token: 0x04000F00 RID: 3840
			Ready,
			// Token: 0x04000F01 RID: 3841
			Fetching
		}
	}
}
