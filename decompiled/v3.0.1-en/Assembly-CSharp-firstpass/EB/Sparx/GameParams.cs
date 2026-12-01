using System;

namespace EB.Sparx
{
	// Token: 0x020005DB RID: 1499
	public class GameParams
	{
		// Token: 0x06002990 RID: 10640 RVA: 0x000A948C File Offset: 0x000A768C
		public GameParams(object obj)
		{
			this.ConnId = (uint)Dot.Long("connId", obj, 0L);
			this.GameId = Dot.Long("gameId", obj, 0L);
			this.Url = Dot.String("url", obj, string.Empty);
		}

		// Token: 0x0400195D RID: 6493
		public uint ConnId;

		// Token: 0x0400195E RID: 6494
		public long GameId;

		// Token: 0x0400195F RID: 6495
		public string Url;

		// Token: 0x04001960 RID: 6496
		public GameListener Listener;
	}
}
