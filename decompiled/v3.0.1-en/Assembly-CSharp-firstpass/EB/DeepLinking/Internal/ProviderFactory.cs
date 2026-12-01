using System;

namespace EB.DeepLinking.Internal
{
	// Token: 0x020003B3 RID: 947
	internal class ProviderFactory
	{
		// Token: 0x0600177D RID: 6013 RVA: 0x00063424 File Offset: 0x00061624
		public static Provider Create(Config config)
		{
			return AndroidProvider.Create(config);
		}
	}
}
