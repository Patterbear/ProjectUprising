using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000533 RID: 1331
	public abstract class IGameStoreItemFactory
	{
		// Token: 0x06002316 RID: 8982
		public abstract GameStoreItem CreateInstance(string cdn, List<GameStoreTag> tags, Hashtable data, string versionId, string category);
	}
}
