using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200055B RID: 1371
	public class LoginRewardsBoard
	{
		// Token: 0x060024A7 RID: 9383 RVA: 0x0009714C File Offset: 0x0009534C
		public LoginRewardsBoard(Hashtable data = null)
		{
			this.MaxRows = 0;
			this.MaxColumns = 0;
			this.Tiles = new List<LoginRewardsTile>();
			if (data != null)
			{
				this.MaxRows = Dot.Integer("rows", data, 0);
				this.MaxColumns = Dot.Integer("columns", data, 0);
				Hashtable hashtable = Dot.Object("items", data, null);
				if (hashtable != null)
				{
					for (int i = 0; i < this.MaxRows; i++)
					{
						Hashtable hashtable2 = Dot.Object(i.ToString(), hashtable, null);
						if (hashtable2 != null)
						{
							for (int j = 0; j < this.MaxColumns; j++)
							{
								Hashtable hashtable3 = Dot.Object(j.ToString(), hashtable2, null);
								if (hashtable3 != null)
								{
									LoginRewardsTile loginRewardsTile = new LoginRewardsTile(i, j, hashtable3);
									if (loginRewardsTile.IsValid)
									{
										this.Tiles.Add(loginRewardsTile);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060024A8 RID: 9384 RVA: 0x00097234 File Offset: 0x00095434
		// (set) Token: 0x060024A9 RID: 9385 RVA: 0x0009723C File Offset: 0x0009543C
		public int MaxRows { get; private set; }

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060024AA RID: 9386 RVA: 0x00097248 File Offset: 0x00095448
		// (set) Token: 0x060024AB RID: 9387 RVA: 0x00097250 File Offset: 0x00095450
		public int MaxColumns { get; private set; }

		// Token: 0x040016E7 RID: 5863
		public List<LoginRewardsTile> Tiles;
	}
}
