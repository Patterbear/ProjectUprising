using System;

namespace EB.FileSystem
{
	// Token: 0x0200035D RID: 861
	public interface Driver
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001523 RID: 5411
		string Name { get; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06001524 RID: 5412
		bool Remote { get; }

		// Token: 0x06001525 RID: 5413
		bool Exists(string filename, out string url, FindOptions options);
	}
}
