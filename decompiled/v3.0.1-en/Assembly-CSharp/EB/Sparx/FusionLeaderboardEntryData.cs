using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000815 RID: 2069
	public class FusionLeaderboardEntryData
	{
		// Token: 0x06003BD5 RID: 15317 RVA: 0x0014C164 File Offset: 0x0014A364
		public FusionLeaderboardEntryData(Hashtable data)
		{
			this.Score = Dot.Integer("score", data, 0);
			this.Rank = Dot.Integer("rank", data, -1);
			this.Data = Dot.Object("data", data, null);
			this.Uid = new Id(Dot.Find("uid", this.Data));
			if (this.Data == null)
			{
				this.Data = new Hashtable();
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06003BD6 RID: 15318 RVA: 0x0014C1E0 File Offset: 0x0014A3E0
		// (set) Token: 0x06003BD7 RID: 15319 RVA: 0x0014C1E8 File Offset: 0x0014A3E8
		public Id Uid { get; set; }

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06003BD8 RID: 15320 RVA: 0x0014C1F4 File Offset: 0x0014A3F4
		// (set) Token: 0x06003BD9 RID: 15321 RVA: 0x0014C1FC File Offset: 0x0014A3FC
		public int Score { get; set; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06003BDA RID: 15322 RVA: 0x0014C208 File Offset: 0x0014A408
		// (set) Token: 0x06003BDB RID: 15323 RVA: 0x0014C210 File Offset: 0x0014A410
		public int Rank { get; set; }

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06003BDC RID: 15324 RVA: 0x0014C21C File Offset: 0x0014A41C
		// (set) Token: 0x06003BDD RID: 15325 RVA: 0x0014C224 File Offset: 0x0014A424
		public Hashtable Data { get; set; }
	}
}
