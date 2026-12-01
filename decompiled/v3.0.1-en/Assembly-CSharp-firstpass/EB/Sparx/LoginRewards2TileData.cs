using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004A7 RID: 1191
	public class LoginRewards2TileData
	{
		// Token: 0x06001DCF RID: 7631 RVA: 0x0007E014 File Offset: 0x0007C214
		public LoginRewards2TileData(int x, int y, Hashtable data = null)
		{
			this.x = x;
			this.y = y;
			this.type = LoginRewards2TileData.TileType.Empty;
			this.data = string.Empty;
			this.prizes = new List<RedeemerItem>();
			if (data != null)
			{
				this.type = Dot.Enum<LoginRewards2TileData.TileType>("type", data, LoginRewards2TileData.TileType.Empty);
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

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x0007E108 File Offset: 0x0007C308
		// (set) Token: 0x06001DD1 RID: 7633 RVA: 0x0007E110 File Offset: 0x0007C310
		public int x { get; private set; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x0007E11C File Offset: 0x0007C31C
		// (set) Token: 0x06001DD3 RID: 7635 RVA: 0x0007E124 File Offset: 0x0007C324
		public int y { get; private set; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x0007E130 File Offset: 0x0007C330
		// (set) Token: 0x06001DD5 RID: 7637 RVA: 0x0007E138 File Offset: 0x0007C338
		public LoginRewards2TileData.TileType type { get; private set; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06001DD6 RID: 7638 RVA: 0x0007E144 File Offset: 0x0007C344
		// (set) Token: 0x06001DD7 RID: 7639 RVA: 0x0007E14C File Offset: 0x0007C34C
		public string data { get; private set; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06001DD8 RID: 7640 RVA: 0x0007E158 File Offset: 0x0007C358
		// (set) Token: 0x06001DD9 RID: 7641 RVA: 0x0007E160 File Offset: 0x0007C360
		public List<RedeemerItem> prizes { get; private set; }

		// Token: 0x020004A8 RID: 1192
		public enum TileType
		{
			// Token: 0x040013B9 RID: 5049
			Empty,
			// Token: 0x040013BA RID: 5050
			Prize,
			// Token: 0x040013BB RID: 5051
			Mystery
		}
	}
}
