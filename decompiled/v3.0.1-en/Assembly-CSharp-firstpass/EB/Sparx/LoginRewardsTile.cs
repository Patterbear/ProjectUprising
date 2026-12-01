using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000558 RID: 1368
	public class LoginRewardsTile
	{
		// Token: 0x06002490 RID: 9360 RVA: 0x00096DAC File Offset: 0x00094FAC
		public LoginRewardsTile(int x, int y, Hashtable data = null)
		{
			this.X = x;
			this.Y = y;
			this.Type = LoginRewardsTile.TileType.Empty;
			this.Data = string.Empty;
			this.Prizes = new List<RedeemerItem>();
			if (data != null)
			{
				this.Type = Dot.Enum<LoginRewardsTile.TileType>("type", data, LoginRewardsTile.TileType.Empty);
				this.Data = Dot.String("data", data, string.Empty);
				ArrayList arrayList = Dot.Array("prizes", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = obj as Hashtable;
						if (hashtable != null)
						{
							this.Prizes.Add(new RedeemerItem(hashtable));
						}
					}
				}
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06002491 RID: 9361 RVA: 0x00096EA0 File Offset: 0x000950A0
		public bool IsValid
		{
			get
			{
				return this.Type != LoginRewardsTile.TileType.Empty;
			}
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x00096EB0 File Offset: 0x000950B0
		public override string ToString()
		{
			string format = "({0},{1}) : {2} -> {3}";
			object[] array = new object[4];
			array[0] = this.X;
			array[1] = this.Y;
			array[2] = this.Type;
			int num = 3;
			object obj;
			if (this.Prizes.Count > 0)
			{
				obj = string.Join(",", this.Prizes.ConvertAll<string>((RedeemerItem p) => p.ToString()).ToArray());
			}
			else
			{
				obj = this.Data;
			}
			array[num] = obj;
			return string.Format(format, array);
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06002493 RID: 9363 RVA: 0x00096F50 File Offset: 0x00095150
		// (set) Token: 0x06002494 RID: 9364 RVA: 0x00096F58 File Offset: 0x00095158
		public int X { get; private set; }

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06002495 RID: 9365 RVA: 0x00096F64 File Offset: 0x00095164
		// (set) Token: 0x06002496 RID: 9366 RVA: 0x00096F6C File Offset: 0x0009516C
		public int Y { get; private set; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x00096F78 File Offset: 0x00095178
		// (set) Token: 0x06002498 RID: 9368 RVA: 0x00096F80 File Offset: 0x00095180
		public LoginRewardsTile.TileType Type { get; private set; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06002499 RID: 9369 RVA: 0x00096F8C File Offset: 0x0009518C
		// (set) Token: 0x0600249A RID: 9370 RVA: 0x00096F94 File Offset: 0x00095194
		public string Data { get; private set; }

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x0600249B RID: 9371 RVA: 0x00096FA0 File Offset: 0x000951A0
		// (set) Token: 0x0600249C RID: 9372 RVA: 0x00096FA8 File Offset: 0x000951A8
		public List<RedeemerItem> Prizes { get; private set; }

		// Token: 0x02000559 RID: 1369
		public enum TileType
		{
			// Token: 0x040016E0 RID: 5856
			Empty,
			// Token: 0x040016E1 RID: 5857
			Prize,
			// Token: 0x040016E2 RID: 5858
			Mystery,
			// Token: 0x040016E3 RID: 5859
			Advance
		}
	}
}
