using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000534 RID: 1332
	public class DefaultGameStoreItemFactory : IGameStoreItemFactory
	{
		// Token: 0x06002318 RID: 8984 RVA: 0x0008FD10 File Offset: 0x0008DF10
		public override GameStoreItem CreateInstance(string cdn, List<GameStoreTag> tags, Hashtable data, string versionId, string category)
		{
			return new GameStoreItem(cdn, tags, data, versionId, category);
		}
	}
}
