using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004A6 RID: 1190
	public class LoginRewards2BoardData
	{
		// Token: 0x06001DC4 RID: 7620 RVA: 0x0007DE08 File Offset: 0x0007C008
		public LoginRewards2BoardData(int progress = 0, List<RedeemerItem> prizesGiven = null, Hashtable data = null)
		{
			this.name = Dot.String("name", data, string.Empty);
			this.prizesAwarded = prizesGiven;
			this.HasPrizes = (this.prizesAwarded != null && this.prizesAwarded.Count > 0);
			this.progress = progress;
			this.rows = 0;
			this.columns = 0;
			this.type = Dot.String("stepper", data, string.Empty);
			this.tiles = new List<LoginRewards2TileData>();
			this.endTimestamp = Dot.Integer("endTimestamp", data, -1);
			if (data != null)
			{
				this.rows = Dot.Integer("rows", data, 0);
				this.columns = Dot.Integer("columns", data, 0);
				Hashtable hashtable = Dot.Object("items", data, null);
				if (hashtable != null)
				{
					for (int i = 0; i < this.rows; i++)
					{
						Hashtable hashtable2 = Dot.Object(i.ToString(), hashtable, null);
						if (hashtable2 != null)
						{
							for (int j = 0; j < this.columns; j++)
							{
								Hashtable hashtable3 = Dot.Object(j.ToString(), hashtable2, null);
								if (hashtable3 != null)
								{
									LoginRewards2TileData item = new LoginRewards2TileData(j, i, hashtable3);
									this.tiles.Add(item);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x0007DF5C File Offset: 0x0007C15C
		// (set) Token: 0x06001DC6 RID: 7622 RVA: 0x0007DF64 File Offset: 0x0007C164
		public bool HasPrizes { get; set; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001DC7 RID: 7623 RVA: 0x0007DF70 File Offset: 0x0007C170
		public int Progress
		{
			get
			{
				return (!this.IsMonthly) ? this.progress : (this.progress - 1);
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x0007DF90 File Offset: 0x0007C190
		public int TotalDays
		{
			get
			{
				return this.rows * this.columns;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x0007DFA0 File Offset: 0x0007C1A0
		public bool IsMonthly
		{
			get
			{
				return this.type == "stamp";
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x0007DFB4 File Offset: 0x0007C1B4
		public bool IsWeekly
		{
			get
			{
				return this.type == "consecutive" || this.type == "newuserconsecutive";
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001DCB RID: 7627 RVA: 0x0007DFEC File Offset: 0x0007C1EC
		// (set) Token: 0x06001DCC RID: 7628 RVA: 0x0007DFF4 File Offset: 0x0007C1F4
		public int rows { get; private set; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06001DCD RID: 7629 RVA: 0x0007E000 File Offset: 0x0007C200
		// (set) Token: 0x06001DCE RID: 7630 RVA: 0x0007E008 File Offset: 0x0007C208
		public int columns { get; private set; }

		// Token: 0x040013AA RID: 5034
		public List<LoginRewards2TileData> tiles;

		// Token: 0x040013AB RID: 5035
		public List<RedeemerItem> prizesAwarded = new List<RedeemerItem>();

		// Token: 0x040013AC RID: 5036
		public int progress;

		// Token: 0x040013AD RID: 5037
		public string type;

		// Token: 0x040013AE RID: 5038
		public string name;

		// Token: 0x040013AF RID: 5039
		public int endTimestamp;
	}
}
