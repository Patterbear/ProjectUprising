using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000816 RID: 2070
	public class SparxFusionLoginRewardBoardData
	{
		// Token: 0x06003BDE RID: 15326 RVA: 0x0014C230 File Offset: 0x0014A430
		public SparxFusionLoginRewardBoardData(int progress = 0, List<RedeemerItem> prizesGiven = null, Hashtable data = null)
		{
			this.name = Dot.String("name", data, string.Empty);
			this.prizesAwarded = prizesGiven;
			this.HasPrizes = (this.prizesAwarded != null && this.prizesAwarded.Count > 0);
			this.progress = progress;
			this.rows = 0;
			this.columns = 0;
			this.type = Dot.String("stepper", data, string.Empty);
			this.tiles = new List<SparxFusionLoginRewardTileData>();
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
									SparxFusionLoginRewardTileData item = new SparxFusionLoginRewardTileData(j, i, hashtable3);
									this.tiles.Add(item);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06003BDF RID: 15327 RVA: 0x0014C384 File Offset: 0x0014A584
		// (set) Token: 0x06003BE0 RID: 15328 RVA: 0x0014C38C File Offset: 0x0014A58C
		public bool HasPrizes { get; set; }

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06003BE1 RID: 15329 RVA: 0x0014C398 File Offset: 0x0014A598
		public int Progress
		{
			get
			{
				return (!this.IsMonthly) ? this.progress : (this.progress - 1);
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06003BE2 RID: 15330 RVA: 0x0014C3B8 File Offset: 0x0014A5B8
		public int TotalDays
		{
			get
			{
				return this.rows * this.columns;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x0014C3C8 File Offset: 0x0014A5C8
		public bool IsMonthly
		{
			get
			{
				return this.type == "stamp";
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06003BE4 RID: 15332 RVA: 0x0014C3DC File Offset: 0x0014A5DC
		public bool IsWeekly
		{
			get
			{
				return this.type == "consecutive" || this.type == "newuserconsecutive";
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x0014C414 File Offset: 0x0014A614
		// (set) Token: 0x06003BE6 RID: 15334 RVA: 0x0014C41C File Offset: 0x0014A61C
		public int rows { get; private set; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06003BE7 RID: 15335 RVA: 0x0014C428 File Offset: 0x0014A628
		// (set) Token: 0x06003BE8 RID: 15336 RVA: 0x0014C430 File Offset: 0x0014A630
		public int columns { get; private set; }

		// Token: 0x04004542 RID: 17730
		public List<SparxFusionLoginRewardTileData> tiles;

		// Token: 0x04004543 RID: 17731
		public List<RedeemerItem> prizesAwarded = new List<RedeemerItem>();

		// Token: 0x04004544 RID: 17732
		public int progress;

		// Token: 0x04004545 RID: 17733
		public string type;

		// Token: 0x04004546 RID: 17734
		public string name;

		// Token: 0x04004547 RID: 17735
		public int endTimestamp;
	}
}
