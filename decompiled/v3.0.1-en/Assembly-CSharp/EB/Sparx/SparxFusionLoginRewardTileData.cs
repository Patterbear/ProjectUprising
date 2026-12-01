using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000817 RID: 2071
	public class SparxFusionLoginRewardTileData
	{
		// Token: 0x06003BE9 RID: 15337 RVA: 0x0014C43C File Offset: 0x0014A63C
		public SparxFusionLoginRewardTileData(int x, int y, Hashtable data = null)
		{
			this.x = x;
			this.y = y;
			this.type = SparxFusionLoginRewardTileData.TileType.Empty;
			this.data = string.Empty;
			this.prizes = new List<RedeemerItem>();
			if (data != null)
			{
				this.type = Dot.Enum<SparxFusionLoginRewardTileData.TileType>("type", data, SparxFusionLoginRewardTileData.TileType.Empty);
				this.data = Dot.String("data", data, string.Empty);
				ArrayList arrayList = Dot.Array("prizes", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = obj as Hashtable;
						if (hashtable != null)
						{
							this.prizes.Add(new RedeemerItem(hashtable));
						}
					}
				}
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06003BEA RID: 15338 RVA: 0x0014C530 File Offset: 0x0014A730
		// (set) Token: 0x06003BEB RID: 15339 RVA: 0x0014C538 File Offset: 0x0014A738
		public int x { get; private set; }

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06003BEC RID: 15340 RVA: 0x0014C544 File Offset: 0x0014A744
		// (set) Token: 0x06003BED RID: 15341 RVA: 0x0014C54C File Offset: 0x0014A74C
		public int y { get; private set; }

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06003BEE RID: 15342 RVA: 0x0014C558 File Offset: 0x0014A758
		// (set) Token: 0x06003BEF RID: 15343 RVA: 0x0014C560 File Offset: 0x0014A760
		public SparxFusionLoginRewardTileData.TileType type { get; private set; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06003BF0 RID: 15344 RVA: 0x0014C56C File Offset: 0x0014A76C
		// (set) Token: 0x06003BF1 RID: 15345 RVA: 0x0014C574 File Offset: 0x0014A774
		public string data { get; private set; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06003BF2 RID: 15346 RVA: 0x0014C580 File Offset: 0x0014A780
		// (set) Token: 0x06003BF3 RID: 15347 RVA: 0x0014C588 File Offset: 0x0014A788
		public List<RedeemerItem> prizes { get; private set; }

		// Token: 0x02000818 RID: 2072
		public enum TileType
		{
			// Token: 0x04004551 RID: 17745
			Empty,
			// Token: 0x04004552 RID: 17746
			Prize,
			// Token: 0x04004553 RID: 17747
			Mystery
		}
	}
}
