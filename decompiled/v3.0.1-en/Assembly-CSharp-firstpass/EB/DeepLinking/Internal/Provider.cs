using System;

namespace EB.DeepLinking.Internal
{
	// Token: 0x020003B2 RID: 946
	public interface Provider
	{
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600177A RID: 6010
		string Name { get; }

		// Token: 0x0600177B RID: 6011
		void FetchDeferredDeepLinks(string fakelink);
	}
}
