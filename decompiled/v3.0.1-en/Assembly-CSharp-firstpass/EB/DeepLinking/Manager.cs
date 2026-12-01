using System;
using EB.DeepLinking.Internal;

namespace EB.DeepLinking
{
	// Token: 0x020003AE RID: 942
	public class Manager
	{
		// Token: 0x0600176B RID: 5995 RVA: 0x000630B8 File Offset: 0x000612B8
		public Manager(Config config)
		{
			this._provider = ProviderFactory.Create(config);
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x000630CC File Offset: 0x000612CC
		public static void DeepLinkingLog(object message, params object[] args)
		{
			Debug.Log("EB.DeepLinking: " + message, args);
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600176D RID: 5997 RVA: 0x000630E0 File Offset: 0x000612E0
		public string ProviderName
		{
			get
			{
				return this._provider.Name;
			}
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x000630F0 File Offset: 0x000612F0
		public void FetchDeferredDeepLinks(string fakelink)
		{
			this._provider.FetchDeferredDeepLinks(fakelink);
		}

		// Token: 0x04000EF8 RID: 3832
		private Provider _provider;
	}
}
